# Technical Assessment - UserTaskAPI

## 1. Project Overview
This project is a **.NET 8 Web API** for managing **Users** and **Tasks**.  

Features include:
- CRUD operations for Users and Tasks  
- **Role-Based Access Control (RBAC)** (Admin/User roles)  
- Dependency Injection with Services & Repositories  
- In-Memory Database for testing  
- Exception handling middleware  
- Unit tests for critical components  
- Swagger/OpenAPI documentation  

---

## 2. Technologies
- .NET 8  
- ASP.NET Core Web API  
- Entity Framework Core (In-Memory Database)  
- xUnit (Unit testing)  
- Swagger/OpenAPI  

---

## 3. Project Structure
TechnicalAssessment/
├── TechnicalAssessment.sln
├── TechnicalAssessment.API/ → Controllers, Middlewares + Program.cs
├── TechnicalAssessment.Application/ → Services (Interfaces)
├── TechnicalAssessment.Domain/ → Entities + Enums
├── TechnicalAssessment.Infrastructure/ → AppDbContext, Repositories(Interfaces), AppDbInititae
├── Tests/ → Unit tests for Tasks
└── README.md → This file


## 4. Setup Instructions

1. **Clone the repository**
```bash
git clone <https://github.com/mohd-sim/GenovationAITechnicalAssessmentRepo.git>
cd TechnicalAssessment

2. **Build the solution**
dotnet build

3. **Run the API**
cd TechnicalAssessment.API
dotnet run

4. **Access Swagger**
https://localhost:5001/swagger

5. **Running Unit Tests**
cd Tests
dotnet test

6. **NOTES**
- API uses in-memory database, no need for SQL Server.
- Exception handling middleware included.
- Authentication is faked for testing purposes using claims in FakeAuthHandler.
- RBAC enforced in TaskController.