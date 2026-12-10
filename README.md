# PrintTrack

A Blazor application for small 3D printing businesses to manage products,
customer orders, delivery deadlines, and production status.

## Project links
- GitHub: https://github.com/Wilfredo-Marapacuto/CSE325-Team10-PrintTrack
- Trello: https://trello.com/b/Chwb3R3h/cse325-team-10-printtrack

## Technology
.NET 8, C#, ASP.NET Core Blazor Interactive Server, Identity,
Entity Framework Core, SQLite, and Bootstrap.

## Local setup
Install the .NET 8 SDK and Git.
If needed, install the EF tool:
    dotnet tool install --global dotnet-ef --version 8.0.33

From the repository root, run:
    cd PrintTrack
    dotnet restore
    dotnet ef database update
    dotnet run

Open the address printed in the terminal.
The current development address is http://localhost:5055.
Configure SQLite through ConnectionStrings:DefaultConnection.
Do not commit credentials or production databases.

## Account setup
Select Register, enter your account information, and register.
In local development, follow the confirmation link displayed by the app.
Then select Login. Use Logout when finished.
The current email sender does not send messages.
Production confirmation and password recovery need a real email service.
Development confirmation links must not be exposed publicly.

## Products
Open Products and enter a name, material, color, and price.
Description is optional. Select Save product.
Use Details to view a product and Edit to change it.
Delete requires confirmation; Cancel keeps the product.
Required text fields cannot be blank.
Prices must be between 0.01 and 999999.99 USD.
Products linked to orders cannot be deleted.

## Orders
Create a product before creating an order.
Open Orders, enter a customer name, select a product, and enter quantity,
order date, due date, and optional notes. Select Save order.
Quantity must be a whole number between 1 and 100000.
The due date cannot precede the order date.
Use Details to review an order or Edit to update it.
Delete requires confirmation; Cancel keeps the order.

Totals equal quantity multiplied by the saved unit price.
Catalog price changes do not change existing order totals.
Editing keeps the saved price unless a different product is selected.
Selecting another product uses that product's current price.

## Production tracking
New orders start as Pending.
Change the status in the order list to Pending, In Production, or Delivered.
Status saves automatically and also appears in order details.

## Search and filters
Search by all or part of a customer name, ignoring letter case.
Filter by Pending, In Production, or Delivered.
Search and status filters can be combined.
Clear resets both filters.
A helpful message appears when no orders match.

## Ownership and errors
Each account manages its own products and orders.
Queries and modifications check the signed-in user's ID.
Unavailable details display a not-found/access-denied message.
Validation and operation feedback appear on the page.
After an operation error, refresh and check whether the change was saved
before repeating it. Technical details are recorded in server logs.

## Verification
Run dotnet build to check compilation.
Manual checks during development covered product and order operations,
details, saved prices, totals, deletion confirmation and cancellation,
linked-product protection, status persistence, search, filters,
empty results, and navigation.
Before release, repeat two-account access checks and complete mobile,
keyboard, Lighthouse, and accessibility audits.
A successful build does not establish accessibility compliance.

## Deployment
Cloud deployment is required and is not yet complete.
The host must support ASP.NET Core and Blazor Server connections.
Configure persistent SQLite storage, persistent Data Protection keys,
HTTPS, email delivery, and database migrations.
Keep the database outside publicly served directories.

## Code organization
Components/Pages contains the application pages.
Components/Layout contains navigation and layout.
Data contains models, database context, and migrations.
Services/OrderService.cs handles order operations and ownership checks.

## Author
Wilfredo Jose Marapacuto Verastegui
CSE325 - .NET Software Development
