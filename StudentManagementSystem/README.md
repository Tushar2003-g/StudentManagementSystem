 # Student Management System API

## Features

* CRUD Operations
* JWT Authentication
* Global Exception Handling
* Logging with Serilog
* Layered Architecture
* Swagger API Documentation

## Tech Stack

* ASP.NET Core Web API
* SQL Server
* Entity Framework Core
* JWT Authentication

## Setup Steps

1. Clone repository
2. Open in Visual Studio
3. Update connection string
4. Run:
   Add-Migration InitialCreate
   Update-Database
5. Run project

## Login API

POST /api/auth/login

Username: admin
Password: 1234

Use token in Swagger:
Bearer YOUR_TOKEN

## API Endpoints

* GET /api/students
* POST /api/students
* PUT /api/students/{id}
* DELETE /api/students/{id}

## Logs

Stored in:
logs/log.txt

## Author

Tushar Gawali
