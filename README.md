# ECommerce ASP.NET Core MVC

## Project Overview

This project is a simple E-Commerce web application built using ASP.NET Core MVC and Entity Framework Core.

The project focuses on implementing the basic structure of an e-commerce application, including database management, entity configurations, and CRUD operations.

Currently, the Customer and Product management modules have been implemented. The project is still under development, and additional features may be added in the future.

## Technologies Used

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- LINQ
- HTML
- CSS

## Project Structure

The project follows a structured approach to organize its components:

- **Models:** Contains the application entities.
- **Context:** Contains the database context (`EComerceDbContext`).
- **Configurations:** Contains entity configuration classes.
- **Controllers:** Handles incoming HTTP requests and application logic.
- **Views:** Contains the user interface for interacting with the application.

## Implemented Features

### 1. Customer Management

Implemented CRUD operations for managing customers.

Features:
- Display all customers.
- Add a new customer.
- Edit existing customer information.
- Delete customers.
- Retrieve customer records using Entity Framework Core.

### 2. Product Management

Implemented CRUD operations for managing products.

Features:
- Display all products.
- Add a new product.
- Edit existing product information.
- Delete products.

## Database

- **Database Management System:** SQL Server
- **ORM:** Entity Framework Core
- **DbContext:** `EComerceDbContext`
- **Database Name:** `ECommerceMVCDB`

Entity configurations are organized into separate configuration classes to keep the database mapping organized and maintainable.

## Screenshots

### Customer Management

**Customer List**

![Customer List](Screenshots/Customer-List.png)

**Create Customer**

![Create Customer](Screenshots/Create-Customer.png)

**Edit Customer**

![Edit Customer](Screenshots/Edit-Customer.png)

**Delete Customer**

![Delete Customer](Screenshots/Delete-Customer.png)

### Product Management

**Product List**

![Product List](Screenshots/Product-List.png)

**Create Product**

![Create Product](Screenshots/Create-Product.png)

**Edit Product**

![Edit Product](Screenshots/Edit-Product.png)

**Delete Product**

![Delete Product](Screenshots/Delete-Product.png)

**Details Product**

![Product Details](Screenshots/Detailes-Product.png)


## Project Status

**In Progress**

The Customer and Product CRUD operations have been implemented. Other e-commerce features are not yet completed.

## Learning Objectives

Through this project, I am practicing and improving my understanding of:

- ASP.NET Core MVC architecture.
- Entity Framework Core.
- Database relationships and entity configurations.
- CRUD operations.
- Separation of concerns.
- Working with Controllers, Models, and Views.
- SQL Server database integration.

---

*This project is part of my practical learning journey in ASP.NET Core MVC and backend development.*