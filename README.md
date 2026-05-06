# TaskManagerAuth.API

ASP.NET Core Web API project with JWT Authentication and authorization.

## Features

* User registration
* User login
* JWT token generation
* Protected endpoints with `[Authorize]`
* Entity Framework Core
* SQL Server
* Swagger/OpenAPI
* BCrypt password hashing

## Technologies

* C#
* ASP.NET Core 8
* Entity Framework Core
* SQL Server
* JWT Bearer Authentication
* Swagger

## Endpoints

### Register

POST /api/Auth/register

### Login

POST /api/Auth/login

### Protected endpoint

GET /api/Tasks

## Authentication

Use JWT token in Swagger Authorize button.

## Author

Natalia Suvorkina
