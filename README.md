Orphanage Home Management System

A full-stack orphanage home management application built with ASP.NET Core Web API, Blazor, and SQL Server. The project is designed to support the management of children and visitor bookings, with an SSRS report for visit information. The user can log in and be identified as either an admin or a visitor. The admin can add children records to the system, view children records, view visits requests, approve and decline visit requests, view SSRS report for the visitors. The visitor can log in, view children records, book visits, get email notifications regarding the status change of the visit bookings, view their visits. Other functionalities like donations, adoptions, Power BI dashboards are currently being implemented.


Features
- Blazor web application
- ASP.NET Core REST API
- User authentication using JWT
- Children management
- Visit request and booking functionality
- SQL Server database access using Entity Framework Core
- SSRS visit report (SSRS/Visits_Report.rdl)


Technology Stack
- C#
- ASP.NET Core Web API
- Blazor
- SQL Server
- Entity Framework Core
- JWT authentication
- SQL Server Reporting Services (SSRS)

Prerequisites
Install the following before running the project:
- .NET SDK matching the project target framework (net10.0)
- SQL Server
- SQL Server Management Studio (SSMS), recommended
- Visual Studio or Visual Studio Code

Configuration
Before running the application, configure the API's database connection and authentication settings.
1. Open the API project folder: OrphanageHome/.
2. Configure the OrphanageHome connection string for your local SQL Server instance.
3. Set the JWT signing key, issuer, and audience.
4. Configure email settings if email functionality is enabled.

The Blazor project uses an API base URL in its configuration. Update it to match the URL where your API is running.

Running the Application

1. Start the API
Open a terminal in the API project directory:
cd OrphanageHome
dotnet restore
dotnet run

Use the API URL printed in the terminal.


2. Start the Blazor application
Open a second terminal at the repository root:
cd OrphanageHome.Web
dotnet restore
dotnet run

Open the local URL printed by the Blazor application.
If the API or web project uses a different launch profile or port on your machine, update the API base URL in the web project's configuration accordingly.

Database
The application uses SQL Server. Configure the connection string before running the API.

Migrations:
On PowerShell run:
Add-Migration createTables
Add-Migration

SSRS Report
The SSRS report definition is located at:

SSRS/Visits_Report.rdl

To use the report, deploy or open it in your SQL Server Reporting Services environment and configure its data source for your own database. The report server URL and credentials are environment specific and should not be hard-coded into public documentation.


Screenshots
![Login](Screenshots/Login.png)

![Home](Screenshots/Home.png)

![Children](Screenshots/Children.png)

![Bookings](Screenshots/Bookings.png)

![Visits](Screenshots/Visits.png)

![Visits_Requests](Screenshots/Visits_Requests.png)

![Report](Screenshots/Report.png)
