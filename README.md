# AgriConnect – ASP.NET Core MVC and SQL Server Express

## About the Project

AgriConnect is a web-based application developed for our Service Oriented Computing (SOC) assignment. The main purpose of this system is to connect farmers, suppliers, agriculture officers and administrators through a single platform.

The solution contains six projects, including an MVC web application, four separate Web APIs and a shared library. Each Web API has its own database, which is managed using Entity Framework Core Code First. The MVC application communicates with the databases through the Web APIs instead of connecting to SQL Server directly.

The project structure is based on the KMC Events sample project and has been adapted to meet the requirements of the AgriConnect assignment.

## 1. Software Requirements

The following software is required to run the project:

- Windows operating system
- Visual Studio 2022 (version 17.8 or above)
- ASP.NET and web development workload
- .NET 8 SDK
- SQL Server Express
- SQL Server Management Studio (optional)
- Internet connection for restoring NuGet packages during the first build

Make sure the SQL Server instance `.\SQLEXPRESS` is running and Windows Authentication is available. The Windows user must have permission to create and access databases.

Ports 5100 to 5104 must also be available before starting the application.

## 2. How to Run the Project

### Method 1 – Using the Start File

1. Extract the ZIP file into a folder on the computer.
2. Open the extracted project folder.
3. Double-click `Start-AgriConnect.cmd`.
4. The launcher will build the projects, start the five web applications, check the services and open the website.
5. Keep the command prompt and service windows open while using the application.
6. If the website does not open automatically, enter the following address in the browser:

http://localhost:5100

The home page will appear first. Users can sign in or create a new account from this page.

After using the application, press Enter in the launcher to stop the services.

### Method 2 – Using Visual Studio 2022

1. Open the `AgriConnect.sln` file in Visual Studio 2022.
2. Right-click the solution and restore the NuGet packages.
3. Select Build > Build Solution.
4. Right-click the solution and open Properties or Configure Startup Projects.
5. Select Multiple startup projects.
6. Set the following projects to Start:

   - AgriConnect.Mvc
   - AgriConnect.Farmer.Api
   - AgriConnect.Supplier.Api
   - AgriConnect.Officer.Api
   - AgriConnect.Admin.Api

7. Set AgriConnect.Shared to None.
8. Select the Project launch profiles instead of IIS Express.
9. Press F5 or Ctrl+F5 to run the solution.
10. Open http://localhost:5100 once the APIs have started.

The databases may take a few seconds to be created when running the application for the first time.

Open SQL Server Management Studio and refresh the Databases section to view the created databases and tables.

## 3. Database Configuration

Each Web API has its own database connection string inside the `appsettings.json` file.

The following is an example of the Farmer API database connection:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=AgriConnect_FarmerDb_Migrations;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

If the SQL Server instance name is different on another computer, the connection strings in all four API projects need to be updated.

The double backslash is required when writing the SQL Server instance name in a JSON file.

### Project and Database Details

| Project | Port | Database |
|---|---|---|
| MVC | 5100 | No direct database |
| Farmer API | 5101 | AgriConnect_FarmerDb_Migrations |
| Supplier API | 5102 | AgriConnect_SupplierDb_Migrations |
| Officer API | 5103 | AgriConnect_OfficerDb_Migrations |
| Admin API | 5104 | AgriConnect_AdminDb_Migrations |

### Main Database Tables

| Database | Main Tables |
|---|---|
| Farmer | Requests, Crops, Payments |
| Supplier | Inventory, Quotes, Reservations |
| Officer | Decisions, Recommendations |
| Admin | Accounts |

The initial migration files are already included in the project. When an API starts, the `DbSeeder.SeedAsync()` method uses `Database.MigrateAsync()` to apply the required migrations.

Database names ending with `_Migrations` are used to avoid conflicts with databases created in older versions using EnsureCreated.

The old databases and their records are not removed or imported automatically. Existing databases containing important records should not be deleted.

The `TrustServerCertificate=True` setting is used for this local demonstration.

## 4. Demo Login Accounts

Four sample accounts are provided to demonstrate the different user roles.

| User Role | Email | Password |
|---|---|---|
| Farmer | farmer@agriconnect.local | Demo@1234 |
| Supplier | supplier@agriconnect.local | Demo@1234 |
| Officer | officer@agriconnect.local | Demo@1234 |
| Admin | admin@agriconnect.local | Demo@1234 |

New farmers and suppliers can also register through the website. Missing demo accounts are created automatically when the application starts.

The administrator can activate or deactivate user accounts.

These login details and the internal API key are only intended for local testing and assignment demonstration. They should not be used in a publicly deployed system.

## 5. System Workflow

The following steps can be used to demonstrate how the complete system works.

### Step 1 – Farmer

Sign in using the farmer account and create a new agricultural request.

Example:

- Item: Fertilizer
- Quantity: 10 units
- Delivery location: Enter a suitable location
- Delivery date: Select a future date

The farmer can also publish a crop listing in the marketplace.

### Step 2 – Supplier

Sign out from the farmer account and sign in as a supplier.

Add the following item to the inventory:

- Item name: Fertilizer
- Available stock: 50 units
- Unit price: LKR 250

Open the pending request and submit a quotation using the available stock, price and a suitable delivery date.

### Step 3 – Agriculture Officer

Sign in using the agriculture officer account.

Review the farmer's request and the supplier's quotation. Enter the necessary compliance notes and approve the request.

The officer can also reject requests and publish agricultural recommendations.

### Step 4 – Order Confirmation

Sign in again as the farmer and select the approved quotation.

The total order amount is calculated as:

10 × LKR 250 = LKR 2,500

After confirming the order, 10 units are reserved from the supplier's inventory. The remaining stock becomes 40 units.

### Step 5 – Payment and Delivery

The farmer can select Cash on Delivery or Online Payment (Demo) from the checkout page.

The supplier can then update the order status to Dispatched and Delivered.

If Cash on Delivery is selected, the supplier can confirm the collection of the demo payment after delivery.

The farmer can view the delivery status and payment details from the dashboard.

### Step 6 – Administrator

Sign in using the administrator account to view:

- Registered users
- System statistics
- Payment records
- Agricultural requests
- Compliance decisions
- Service errors
- Account status

Account management can also be demonstrated by deactivating a test account and attempting to sign in using that account.

## 6. Project Structure

### AgriConnect.Mvc

This project contains the main website and user interfaces.

The `AccountController.cs` file handles user login and registration. The HomeController displays the public home page and the dashboard for signed-in users.

Separate controllers are used for Farmer, Supplier, Officer and Admin functions.

The `ServiceClient` is used to communicate with the Web APIs. The dashboard model collects the necessary information from the services and displays it through Razor views.

Anti-forgery tokens are used in forms that make changes to the system. The Admin API is also used to check the account associated with the user's authentication cookie.

### Web API Projects

Each Web API contains its own controllers, database context, database configuration and migration files.

The main files include:

- Controllers
- Data/AppDbContext.cs
- Data/AppDbContextFactory.cs
- Data/DbSeeder.cs
- Migrations
- Program.cs
- appsettings.json

The `Program.cs` file contains the configuration for Entity Framework Core, controllers, Swagger and other services required by the API.

### AgriConnect.Shared

The shared project contains common models, DTOs and service-related classes used by the other projects.

This helps reduce repeated code and makes it easier to exchange information between services.

### Communication and Security

The MVC application communicates with the Web APIs using HTTP requests. The API requests include an internal key and information about the current user and role. These headers are supplied by the MVC server rather than the user's browser.

User role and ownership checks are performed inside the API endpoints. Passwords are hashed using ASP.NET Core PasswordHasher.

All APIs are configured to run on localhost.

## 7. Troubleshooting

### SQL Server Connection Error

If SQL error 26 or 40 appears, check whether the SQL Server Express service is running.

Make sure SQL Server Management Studio can connect using Windows Authentication and verify the instance name in each API's `appsettings.json` file.

### Login Failed or Service Unavailable

Make sure all four Web APIs are running.

Check the console windows for errors. The `/health` endpoint on ports 5101 to 5104 can also be used to check the services.

### Database Creation Permission Error

Check whether the Windows user has permission to create databases.

If necessary, ask the SQL Server administrator to create the databases and provide the required permissions.

### .NET SDK Not Found

Install the .NET 8 SDK and make sure the ASP.NET and web development workload is installed in Visual Studio.

### Port Already in Use

Close previously running instances of the application.

If the port numbers need to be changed, update both the launch profiles and the service URL configurations.

## 8. Updating the Databases Manually

The databases can also be updated using the Package Manager Console in Visual Studio.

Go to:

Tools > NuGet Package Manager > Package Manager Console

Run the following commands separately:

```powershell
Update-Database -Project AgriConnect.Farmer.Api -StartupProject AgriConnect.Farmer.Api -Context AppDbContext

Update-Database -Project AgriConnect.Supplier.Api -StartupProject AgriConnect.Supplier.Api -Context AppDbContext

Update-Database -Project AgriConnect.Officer.Api -StartupProject AgriConnect.Officer.Api -Context AppDbContext

Update-Database -Project AgriConnect.Admin.Api -StartupProject AgriConnect.Admin.Api -Context AppDbContext
```

The initial migrations are already included, so there is no need to create another InitialCreate migration.

If a database model is changed in the future, use `Add-Migration DescriptiveName` with the relevant project, startup project and context options, followed by `Update-Database`.

The MVC project does not require a database migration.

The initial migrations and model snapshots were written based on the existing models. They still need to be checked using Entity Framework tools and SQL Server on Windows.

## 9. Swagger API Testing

Swagger is available for each Web API.

| API | Swagger URL |
|---|---|
| Farmer | http://localhost:5101/swagger |
| Supplier | http://localhost:5102/swagger |
| Officer | http://localhost:5103/swagger |
| Admin | http://localhost:5104/swagger |

Swagger can be used to test individual API endpoints.

When using the Authorize option, enter the internal key from the configuration file along with the demo user's email and role.

This authentication method is only used for the local prototype.

A multiple startup profile is included for Visual Studio 2022 version 17.11 and above. Older versions can use the manual startup configuration explained earlier.

## 10. Build Checking

The supplier reservation controller has been corrected, and all four database connections are configured to use SQL Server Express.

The existing database names and migration IDs have been kept unchanged.

Before running the project, open `Build-Check.cmd`. This creates a file called `Build-Log.txt`, which contains the build results.

If the build fails, check the first compiler or NuGet error before attempting to update the databases.

The previously reported Farmer API build error still needs to be checked on a computer with the .NET SDK and SQL Server installed.

## 11. User Interface

The home page is available to all visitors without requiring an account. It contains an introduction to AgriConnect, information about the different user roles and an explanation of how the system works.

The following routes are used:

- `/` – Public home page
- `/Home/Index` – Public home page
- `/Home/Dashboard` – User dashboard
- `/Home/Marketplace` – Public crop marketplace

Users are redirected to their dashboard after signing in. When they sign out, they return to the public home page.

Farmers and suppliers can create new accounts, while agriculture officers and administrators use their existing accounts.

The public home page does not display private information or live dashboard statistics.

The website uses local CSS and illustrations, so external font or image services are not required.

The C# files, Razor views, models and CSS files have also been reorganized to make the source code easier to read and maintain.

These changes do not reset the existing database records.

## 12. District-Based Request Management

*Updated on 28 November 2026.*

District-based request management was added to help farmers, suppliers and agriculture officers manage requests according to their locations.

During registration, farmers and suppliers can select their district. Farmers can also select a separate delivery district when creating a request.

When a new request is submitted, the system selects the first available active agriculture officer in the relevant district, based on account ID.

If no suitable officer is available, the request remains unassigned until an eligible officer claims it or an administrator assigns it.

The administrator can update user districts and reassign pending requests when necessary.

Suppliers can view pending requests from their own district. Their inbox also displays the number of requests that have not yet received a quotation when the page is refreshed.

Confirmed orders remain available to the selected supplier even if the supplier's district changes later.

Existing records use Ampara as the default district after the migration. These records should be reviewed and corrected before the demonstration.

The new migration adds the Region field to Accounts and the Region and AssignedOfficer fields to Requests.

The existing four-database structure remains unchanged.

Other changes include:

- Database connectivity checks through health endpoints.
- Loading the initial dashboard information concurrently.
- A 15-second timeout for service requests.
- Allowing farmers to remove their own crop listings.
- CSV export of confirmed orders for administrators.
- A public crop marketplace.

These changes still need to be tested locally.

The team leader is responsible for frontend development, service integration, testing, documentation and coordinating the demonstration. A separate fifth stakeholder API is not required.

Since the assignment brief mentions groups of three to four members, the five-member team arrangement should be confirmed with the lecturer.

## 13. Payment Management

The payment feature was added to demonstrate how payment information can be managed and stored in the database.

After confirming an approved quotation, the farmer is redirected to the checkout page.

Two payment options are available.

### Cash on Delivery

When the farmer selects Cash on Delivery, a payment record is created with the status Pending.

After the order has been delivered, the selected supplier can confirm the collection of the payment. The payment status is then changed to Paid.

### Online Payment (Demo)

This option demonstrates a successful online payment without connecting to an actual payment gateway.

The payment information is stored in the database after the demo payment is completed.

No real card details, bank information or money transfers are involved.

### Payment Database

Payment records are stored in the Payments table of the Farmer database.

The table is connected to the Requests table using a foreign key. Each payment has a unique RequestId and TransactionId.

The payment amount is taken from the confirmed order total on the server instead of allowing the user to enter a different amount.

The Admin API checks whether the user accessing the payment endpoint has an active account.

Payment information is available to the relevant farmer, selected supplier and administrator. Agriculture officers do not have access to payment records.

If the farmer selects the same payment method again, the existing payment record is returned instead of creating another one.

A duplicate request submitted at the same time may return a 409 response and can be retried.

The selected payment method cannot be replaced with another method once the payment record has been created.

For new orders, the supplier must wait until a payment method has been selected before dispatching the order.

Older orders that were already dispatched or delivered without a payment record are not automatically given new payment records. They can continue through their existing delivery process.

If the farmer leaves the checkout page, the reserved stock remains unchanged. The farmer can return to the dashboard and continue the checkout process later.

### Payment Migration

The payment migration is named:

`20261211000100_AddPayments`

This migration creates the Payments table when the Farmer API starts without removing the existing database records.

It is recommended to back up the database before applying the migration.

More information about payment endpoints and testing is available in `Documentation/Payments.md`.

The `Smoke-Test.ps1` file includes checks for both payment methods and payment access permissions.

## 14. System Limitations

AgriConnect is developed as a coursework prototype. Some features are simplified because the main purpose of the project is to demonstrate Service Oriented Computing concepts.

The current limitations include:

- The online payment feature is a simulation.
- Email, SMS and push notifications are not available.
- Buyers can browse crops and contact farmers using the provided contact details, but there is no separate buyer account.
- An internal messaging feature is not available.
- Crop contact details are publicly available, but the owner's account email is excluded from the guest API response.
- The system uses a simple internal API authentication method.
- Historical event analytics are not available.

Some operations involve more than one database. For example, supplier stock reservation and farmer order confirmation are handled by separate services.

If the final confirmation fails, the same quotation should be retried. Automatic compensation is not currently available.

Officer review and audit records also involve separate databases. If the audit record cannot be saved, the same review should be retried.

The administrator dashboard provides district counts, delivery statistics, review statistics and confirmed-order CSV exports.

Before using this system in a real environment, improvements would be required in service authentication, HTTPS configuration, secrets management, logging, database migration verification and handling failures between services.

## 15. Testing and Verification

The application was built and tested on Windows 11 using Visual Studio 2022, .NET 8 and SQL Server Express on 13 December 2026.

### Build Results

- Projects succeeded: 6
- Projects failed: 0
- Projects skipped: 0
- Build time: 6.868 seconds

### Automated Integration Testing

The Smoke-Test.ps1 script successfully passed all three test groups, covering:

- Authentication and supply request management
- Inventory, quotations and officer approval
- Order confirmation and stock reservation
- Delivery management and administrative access
- Regional routing and officer assignment
- Public crop marketplace and guest privacy
- Online Demo Payment and Cash on Delivery
- Payment amount validation and duplicate prevention
- Role-based access and ownership validation
- Payment history and COD retry validation

### Running the Smoke Test

Start all five web applications and open PowerShell in the project folder.

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\Smoke-Test.ps1
```

The smoke test creates demonstration records in the configured databases. Use the script only with a test database and active demo accounts.

Further testing is required for database restart persistence, repeated order confirmation, concurrent requests, performance and responsive layouts.

## 16. Conclusion

AgriConnect brings farmers, suppliers, agriculture officers and administrators together through a single web application.

By using separate Web APIs and databases, the project demonstrates how different services can communicate and work together within a Service Oriented Architecture.

The system includes agricultural requests, supplier quotations, officer approval, inventory management, crop listings, demo payments and administrative functions.

This project provides a practical example of applying the concepts learned in the Service Oriented Computing module to an agricultural management system.
