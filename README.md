Employee Database Management System

A web-based Employee Database Management System built using ASP.NET MVC 5 and Entity Framework 6.
This application provides a complete CRUD (Create, Read, Update, Delete) solution for managing employee records efficiently, including personal and department details.

📌 Overview

This project demonstrates a real-world implementation of an ASP.NET MVC 5 application using the Entity Framework Code First approach. It follows MVC best practices, uses strongly typed views, and provides a responsive user interface with Bootstrap.

🚀 Features

Full CRUD Operations

Create new employee records

View employee details

Update existing employee information

Delete employee records

Entity Framework Code First

Automatic database generation from models

Easy schema updates using migrations

Strongly Typed Views

Ensures better data binding and compile-time error checking

Responsive UI

Built with Bootstrap for mobile-friendly design

Clean MVC Architecture

Proper separation of Models, Views, and Controllers

🛠️ Tech Stack
Technology	Description
Framework	ASP.NET MVC 5 (.NET Framework 4.7.2)
ORM	Entity Framework 6 (Code First)
Database	Microsoft SQL Server Express
Frontend	Razor (CSHTML), HTML5, CSS3, JavaScript
UI Framework	Bootstrap
📂 Project Structure
EmployeeDatabaseManagementSystem/
│
├── Models/
│   └── Employee.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Controllers/
│   └── EmployeesController.cs
│
├── Views/
│   └── Employees/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Details.cshtml
│       └── Delete.cshtml
│
├── Web.config
└── README.md

🧩 Key Components
🔹 Employee Model

Models/Employee.cs
Defines employee properties such as:

Name

Department

Email

Phone Number

🔹 ApplicationDbContext

Data/ApplicationDbContext.cs
Manages:

Database connection

DbSet<Employee> for employee records

🔹 EmployeesController

Controllers/EmployeesController.cs
Handles:

HTTP requests

CRUD logic

Interaction between Views and Database

⚙️ Configuration & Setup
1️⃣ Prerequisites

Visual Studio (2019 or later recommended)

.NET Framework 4.7.2

SQL Server Express

2️⃣ Database Configuration

Open Web.config and update the connection string:

<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=.;Initial Catalog=EmployeeDB;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>


Make sure SQL Server is running on your system.

3️⃣ Run the Application

Open the solution in Visual Studio

Restore NuGet packages

Run the project using IIS Express

The database will be created automatically (Code First)

🧪 Usage

Navigate to the Employees tab from the navigation bar

Click Create New to add an employee

Use Edit, Details, or Delete actions to manage records

📸 Screenshots (Optional)

<img width="1593" height="493" alt="employee MVC output 01" src="https://github.com/user-attachments/assets/d890f584-1e87-4caf-9b0b-6f78affc0125" />


👤 Author

Manish Chauhan
ASP.NET MVC Developer

⭐ Contributing

Contributions are welcome!
If you find a bug or want to enhance the project, feel free to fork the repository and submit a pull request.

📄 License

This project is open-source and available under the MIT License.
