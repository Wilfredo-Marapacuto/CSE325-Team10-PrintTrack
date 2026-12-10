# PrintTrack

A Blazor application for small 3D printing businesses to manage products,
customer orders, delivery deadlines, and production status.

## Project links
- Live website: https://printtrack-team10.premiumasp.net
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
Select Register and enter your email address and a password.
Open the PrintTrack confirmation email and follow its link.
Then select Login. Use Logout when finished.
Confirmation and password recovery messages are sent through Gmail.
If a message does not arrive, check spam or request another email.
Local accounts and deployed website accounts are independent.
For local email delivery, configure Email:Address and Email:AppPassword
using .NET user secrets. Never commit passwords to the repository.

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
Live website: https://printtrack-team10.premiumasp.net

The application is hosted on MonsterASP.NET Premium using Windows x64.
HTTPS and automatic HTTPS redirection are enabled.
Publish in Release configuration for win-x64, compress the published
files, and extract them into the website root.

Server environment variables:
- ASPNETCORE_ENVIRONMENT: Production
- ApplyMigrationsOnStartup: true
- ConnectionStrings__DefaultConnection: Data Source=..\private\printtrack.db;Cache=Shared
- Email__Address: Gmail sender address
- Email__AppPassword: Google application password

SQLite is stored in the private folder outside the public website root.
Database migrations are applied on startup.
The IIS user profile is enabled to support Data Protection key persistence.
Credentials and the production database are excluded from the repository.

The deployed website and sign-in were checked.
The author reported that functional testing of the deployed app succeeded.
Accessibility, keyboard, and mobile reviews remain pending.

## Code organization
Components/Pages contains the application pages.
Components/Layout contains navigation and layout.
Data contains models, database context, and migrations.
Services/OrderService.cs handles order operations and ownership checks.
Services/GmailEmailSender.cs sends confirmation and password recovery emails through Gmail.

## Author
Wilfredo Jose Marapacuto Verastegui
CSE325 - .NET Software Development
