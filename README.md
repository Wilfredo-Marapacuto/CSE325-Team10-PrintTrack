# PrintTrack

A Blazor application for small 3D printing businesses to manage products,
customer orders, delivery deadlines, and production status.

## Project links
- Sitio publicado: https://printtrack-team10.premiumasp.net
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
Selecciona Register (Registrarse), introduce tu correo y una contraseña.
Abre el correo de PrintTrack y pulsa el enlace para confirmar tu cuenta.
Después selecciona Login (Iniciar sesión).
El envío de confirmaciones y recuperación de contraseñas utiliza Gmail.
Si no llega el mensaje, revisa correo no deseado o solicita el reenvío.
Las cuentas locales y las del sitio publicado son independientes.
Para ejecutar el envío de correo localmente, configura Email:Address y
Email:AppPassword mediante secretos de usuario de .NET.
Nunca guardes contraseñas en el repositorio.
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
Sitio publicado: https://printtrack-team10.premiumasp.net
Proveedor: MonsterASP.NET, plan Premium, servidor Windows de 64 bits.
HTTPS y la redirección automática a HTTPS están activados.
La aplicación se publica en configuración Release para win-x64.
Los archivos publicados se comprimen y extraen en la raíz del sitio.
SQLite se configura mediante ConnectionStrings__DefaultConnection,
con la base de datos en la carpeta privada, fuera de la raíz pública.
ApplyMigrationsOnStartup=true aplica las migraciones al iniciar.
El perfil de usuario de IIS está habilitado para permitir la
persistencia de las claves de protección de datos.
ASPNETCORE_ENVIRONMENT=Production configura el entorno de producción.
Email__Address y Email__AppPassword configuran Gmail en el servidor.
Las credenciales y la base de datos no se incluyen en el repositorio.
Se comprobó el acceso al sitio publicado y el inicio de sesión.
El autor también informó que las pruebas funcionales funcionaron.
## Code organization
Components/Pages contains the application pages.
Components/Layout contains navigation and layout.
Data contains models, database context, and migrations.
Services/OrderService.cs handles order operations and ownership checks.
Services/GmailEmailSender.cs envia confirmaciones y recuperacion por Gmail.

## Author
Wilfredo Jose Marapacuto Verastegui
CSE325 - .NET Software Development
