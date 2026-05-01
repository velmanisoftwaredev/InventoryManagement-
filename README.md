# Inventory Management System

A full-stack REST API built with .NET 8 and Clean Architecture.

## Tech Stack
- ASP.NET Core .NET 8
- Clean Architecture (Domain, Application, Infrastructure, API)
- Entity Framework Core
- SQL Server
- JWT Authentication
- SignalR (Real-time low stock alerts)
- xUnit + Moq (Unit Testing)
- Serilog (Structured Logging)
- Swagger UI

## Architecture
Solution follows Clean Architecture principles:
- Domain    — Entities, no dependencies
- Application — Interfaces, Services, DTOs
- Infrastructure — EF Core, Repositories
- API — Controllers, Middleware, DI

## Features
- Product Management (CRUD)
- Category Management
- Stock Tracking with Low Stock Alerts
- JWT Authentication with Role-based Access
- Real-time SignalR notifications
- Structured logging with Serilog
- Full Unit Test coverage

## How to Run
1. Clone the repo
2. Update connection string in appsettings.json
3. Run migrations: Update-Database
4. Run the API project
5. Open Swagger: https://localhost:{port}/swagger
