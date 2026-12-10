using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrintTrack.Data;

public class Order
{
    public int Id { get; set; }

    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Required]
    public string UserId { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, 100000)]
    public int Quantity { get; set; } = 1;

    // Snapshot the product price when the order is created.
    // Later catalog price changes must not affect existing totals.
    [Range(typeof(decimal), "0.01", "999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal UnitPrice { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Today;

    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

    [StringLength(1000)]
    public string Notes { get; set; } = "";

    [NotMapped]
    public decimal Total => Quantity * UnitPrice;
}

