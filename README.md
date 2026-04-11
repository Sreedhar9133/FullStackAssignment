# Student Management System

A layered ASP.NET Core Web API application designed to manage student records with secure authentication, structured architecture, and clean API design. This project demonstrates end-to-end backend development, including authentication, database interaction, error handling, and API documentation.

## Project Overview

This application provides a complete backend solution for managing student data. It follows industry best practices such as layered architecture, separation of concerns, and secure API access.

The system enables users to:

* Authenticate using JWT
* Perform CRUD operations on student records
* Access protected endpoints securely
* Handle errors in a consistent format

## Key Features

* JWT-based authentication for secure access
* CRUD operations for student management
* Layered architecture (Controller, Service, Repository)
* Global exception handling using middleware
* Structured logging for monitoring and debugging
* Swagger integration for API documentation and testing
* SQL Server for data persistence
* Input validation and consistent API responses

## Architecture

The application is structured using a clean layered architecture:

* API Layer: Handles HTTP requests and responses
* Application Layer: Contains business logic, DTOs, and interfaces
* Domain Layer: Defines core entities
* Infrastructure Layer: Manages database access and external services

This design improves maintainability, scalability, and testability.

## Database Design

The system uses SQL Server with a Student table containing the following fields:

* Id
* Name
* Email (unique)
* Age
* Course
* CreatedDate

## Authentication and Security

* JWT tokens are generated upon successful login
* All student-related endpoints are protected
* Requests must include a valid token for authorization
* Ensures secure and controlled access to resources

## API Functionalities

The API provides the following operations:

* User authentication and token generation
* Retrieve all students
* Add a new student
* Update existing student details
* Delete a student

All responses follow a consistent JSON structure for both success and error scenarios.

## Error Handling and Logging

* Centralized exception handling using middleware
* Returns structured and meaningful error responses
* Logs important events for debugging and monitoring

## API Documentation

* Integrated Swagger UI for API exploration and testing
* Supports JWT authorization within the interface
* Clearly defines endpoints and request/response formats

## Highlights

* Clean and maintainable codebase
* Follows industry-standard architecture
* Secure API implementation
* Easy to extend and scale

## Conclusion

This project demonstrates a complete backend API development workflow, covering authentication, data management, error handling, and documentation. It reflects practical knowledge in building scalable and secure web APIs.
