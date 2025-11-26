# Brandweer-API

A simple educational project built as part of my programming studies.

## About the Project

This project is a practice implementation of a REST API for managing fire brigade vehicles and employees.
It is based on a typical assignment from my coursework and focuses on learning:

ASP.NET Core Web API structure

Entity Framework Core (InMemory database)

Many-to-many relationships

CRUD operations

DTOs and Service Layer architecture

Assigning employees to vehicles

Working with Swagger / OpenAPI

Creating a basic C# SDK client

The goal of this project is educational, not production-grade.

## Features

Vehicles: list, detail, create, update, delete

Employees: list, detail, create, update, delete

Assign / remove employees to/from vehicles

Capacity control per vehicle

Dashboard-style data: current assigned employees vs. capacity

Clean, layered structure (Models, Data, Services, Controllers)

InMemory seed data (3 vehicles, 10 employees)

Basic SDK using HttpClient

## Project Structure

    BrandweerPractice.Api/
     ├── Models/
     ├── Data/
     ├── Dtos/
     ├── Services/
     │    ├── Interfaces/
     │    └── Implementations/
     ├── Controllers/
     ├── Program.cs
     └── README.md


    Optional:

    BrandweerPractice.Sdk/
     └── BrandweerClient.cs

## Technologies

.NET

ASP.NET Core Web API

Entity Framework Core (InMemory)

Swagger / OpenAPI

C# HttpClient SDK

## How to Run

Clone the repository

Open the solution in Visual Studio or VS Code

Run the API project

Open Swagger UI at:

https://localhost:{port}/swagger

## License

This project is created for educational purposes only.
