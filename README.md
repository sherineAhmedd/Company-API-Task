# Company API – Technical Assessment

## 📌 Overview

This project is an *ASP.NET Core Web API* developed as part of a technical assessment.
It demonstrates solid database design, RESTful API development, and a clean *N-Tier architecture* with proper separation of concerns.

The solution applies *DTO-based validation* and uses *Entity Framework Core* for data access and query handling.

---

## 🏗️ Architecture (N-Tier)

The solution follows a classic *N-Tier Architecture*:


CompanyAPI
│── Controllers
│
Application
│── DTOs
│── Interfaces
│── Exceptions
│
Infrastructure
│── DbContext
│── Service Implementations
│
Domain
│── Entities


### Layer Responsibilities

| Layer          | Responsibility                                   |
| -------------- | ------------------------------------------------ |
| API            | Handles HTTP requests, responses, and middleware |
| Application    | DTOs, interfaces, and application contracts      |
| Infrastructure | Business logic implementation & data access      |
| Domain         | Core entities and domain models                  |

---

## 🗄️ Database

### Database Name


Company


### Tables

* Employees
* Departments
* Customers
* Orders
* Products

All SQL scripts used for:

* Database creation
* Table creation
* Initial data insertion

are included in the repository under:


/DatabaseScripts


---

## 🔌 Connection String

Update appsettings.json in *CompanyAPI*:

json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=Company;Trusted_Connection=True;TrustServerCertificate=True"
}


---

## 📦 Technologies Used

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* LINQ
* Swagger (OpenAPI)
* Data Annotations (DTO Validation)

---

## ✅ Validation Strategy

### Implemented

* DTO validation using *Data Annotations*
* Automatic request validation via [ApiController]

---

## 🌐 API Endpoints
## 📄 Notes

* I added post methods for employees, customers, orders to test and apply validation (extra step)
### 1️⃣ Get All Employees

*GET* /api/employees

Returns all employees along with their department names.

---

### 2️⃣ Get All Customers with Orders

*GET* /api/customers

Returns:

* Customers
* Orders (if any)
* Product names
* Total cost per order

---

### 3️⃣ Get All Orders with Product Names

*GET* /api/orders

* Orders sorted by Order ID (descending)
* Includes related product names

---

### 4️⃣ Get Salary Sum by Department

*GET* /api/salary-sum

Returns the total salary per department, including departments with no employees.

---

### 5️⃣ Create Employee

*POST* /api/employees

json
{
  "name": "New Employee",
  "salary": 5000,
  "department_Id": 1
}


---

### 6️⃣ Create Customer

*POST* /api/customers

json
{
  "id": "CI-006",
  "name": "Customer 6",
  "address": "Cairo"
}


---

### 7️⃣ Create Order

*POST* /api/orders

json
{
  "id": "D-05",
  "customer_Id": "CI-002",
  "product_Id": 100,
  "amount": 3
}


---

## ▶️ Running the Project

1. Restore packages:

bash
dotnet restore


2. Run the API:

bash
dotnet run --project CompanyAPI


3. Open Swagger UI:


https://localhost:{port}/swagger


---

## 📄 Notes

* The project focuses on clarity, maintainability, and clean architectural boundaries.
* Swagger is enabled for easy API exploration and testing.
