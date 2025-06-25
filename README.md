# Layered Architecture - Northwind Project

A .NET 9 layered architecture application demonstrating Entity Framework Core with repository pattern for the Northwind database.

## Project Structure

### Projects

- **Project.Entities** - Entity models (Customer, Employee, Order, Product, Region, Shipper, Supplier, Territory, Category)
- **Project.DataAccess** - Data access layer with EF Core implementations
- **Project.Business** - Business logic layer with manager classes
- **Project.ConsoleUI** - Console application for testing

## Data Access Layer

### DAL Classes

All EF Core Data Access Layer (DAL) classes implement both synchronous and asynchronous CRUD operations:

- `EFCategoryDal` - Category data access
- `EFCustomerDal` - Customer data access
- `EFEmployeeDal` - Employee data access
- `EFOrderDal` - Order data access
- `EFProductDal` - Product data access
- `EFRegionDal` - Region data access
- `EFShipperDal` - Shipper data access
- `EFSupplierDal` - Supplier data access
- `EFTerritoryDal` - Territory data access

### Interface Contracts

- `IEntityRepository<T>` - Synchronous CRUD operations
- `IAsyncEntityRepository<T>` - Asynchronous CRUD operations

## Features

### Synchronous Operations

- `Add(T entity)` - Add new entity
- `Delete(T entity)` - Delete entity
- `Update(T entity)` - Update entity
- `GetAll()` - Retrieve all entities
- `GetById(int id)` - Retrieve entity by ID

### Asynchronous Operations

- `AddAsync(T entity)` - Add new entity asynchronously
- `DeleteAsync(T entity)` - Delete entity asynchronously
- `UpdateAsync(T entity)` - Update entity asynchronously
- `GetAllAsync()` - Retrieve all entities asynchronously
- `GetByIdAsync(int id)` - Retrieve entity by ID asynchronously

## Database Connection

Connection string configured in `NorthwindContext.OnConfiguring()`:
```
Server=(localdb)\MSSQLLocalDB;Database=Northwind;Trusted_Connection=true
```

## Technology Stack

- **.NET 9**
- **C# 13.0**
- **Entity Framework Core**
- **SQL Server (LocalDB)**

## Getting Started

1. Ensure SQL Server LocalDB is installed
2. Create or restore the Northwind database
3. Build the solution
4. Run the console application

## Project Patterns

- **Repository Pattern** - Abstracts data access operations
- **Layered Architecture** - Separation of concerns (Entities → DataAccess → Business → UI)
- **Dependency Injection** - Manager classes accept DAL interfaces through constructor
- **Async/Await** - Support for asynchronous database operations

