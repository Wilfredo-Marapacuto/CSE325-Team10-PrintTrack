using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PrintTrack.Data;

namespace PrintTrack.Services;

public sealed class OrderService(
    IDbContextFactory<ApplicationDbContext> dbFactory)
{
    public async Task<List<Order>> GetOrdersAsync(string userId)
    {
        CheckUser(userId);
        await using var db = await dbFactory.CreateDbContextAsync();

        return await db.Orders.AsNoTracking()
            .Include(order => order.Product)
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.Id)
            .ToListAsync();
    }

    public async Task SaveAsync(string userId, Order input)
    {
        CheckUser(userId);

        input.CustomerName = input.CustomerName.Trim();
        input.Notes = input.Notes.Trim();

        if (string.IsNullOrWhiteSpace(input.CustomerName))
            throw new ValidationException("Enter a customer name.");

        if (input.CustomerName.Length > 100 || input.Notes.Length > 1000)
            throw new ValidationException("Customer name or notes are too long.");

        if (input.Quantity < 1 || input.Quantity > 100000)
            throw new ValidationException("Quantity must be between 1 and 100000.");

        if (input.OrderDate == default || input.DueDate == default)
            throw new ValidationException("Enter the order date and due date.");

        if (input.DueDate.Date < input.OrderDate.Date)
            throw new ValidationException("Due date cannot be before order date.");

        await using var db = await dbFactory.CreateDbContextAsync();

        // Never accept a product belonging to another account.
        var product = await db.Products.AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.Id == input.ProductId && item.UserId == userId)
            ?? throw new ValidationException("Select one of your products.");

        Order order;

        if (input.Id == 0)
        {
            order = new Order
            {
                UserId = userId,
                ProductId = product.Id,
                UnitPrice = product.Price
            };

            db.Orders.Add(order);
        }
        else
        {
            order = await db.Orders.SingleOrDefaultAsync(item =>
                item.Id == input.Id && item.UserId == userId)
                ?? throw new ValidationException("Order not found or access denied.");

            // Preserve the saved price unless a different product is selected.
            if (order.ProductId != product.Id)
            {
                order.ProductId = product.Id;
                order.UnitPrice = product.Price;
            }
        }

        if (order.UnitPrice <= 0 || order.UnitPrice > 999999.99m)
            throw new ValidationException("The selected product has an invalid price.");

        order.CustomerName = input.CustomerName;
        order.Quantity = input.Quantity;
        order.OrderDate = input.OrderDate.Date;
        order.DueDate = input.DueDate.Date;
        order.Notes = input.Notes;

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(string userId, int orderId)
    {
        CheckUser(userId);
        await using var db = await dbFactory.CreateDbContextAsync();

        var order = await db.Orders.SingleOrDefaultAsync(item =>
            item.Id == orderId && item.UserId == userId)
            ?? throw new ValidationException("Order not found or access denied.");

        db.Orders.Remove(order);
        await db.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(
        string userId, int orderId, OrderStatus status)
    {
        CheckUser(userId);

        if (!Enum.IsDefined(typeof(OrderStatus), status))
            throw new ValidationException("Select a valid order status.");

        await using var db = await dbFactory.CreateDbContextAsync();

        // Only the owner may update an order's production status.
        var order = await db.Orders.SingleOrDefaultAsync(item =>
            item.Id == orderId && item.UserId == userId)
            ?? throw new ValidationException("Order not found or access denied.");

        order.Status = status;
        await db.SaveChangesAsync();
    }

    private static void CheckUser(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("Please sign in to manage orders.");
    }
}

