# TechHive Solutions: User Management API

## Project Overview

The User Management API was developed for TechHive Solutions to support internal HR and IT operations.

The API provides CRUD functionality for managing user records using ASP.NET Core Web API and C#.

## API Functionality

The API supports the following operations:

- GET `/api/users`: Retrieve all users.
- GET `/api/users/{id}`: Retrieve a user by ID.
- POST `/api/users`: Create a new user.
- PUT `/api/users/{id}`: Update an existing user.
- DELETE `/api/users/{id}`: Delete a user.

## How Microsoft Copilot Assisted

### 1. Project Scaffolding

Copilot provided guidance on creating an ASP.NET Core Web API project and configuring `Program.cs`.

This included controller registration, Swagger integration, and application middleware.

### 2. Code Generation

Copilot generated the initial User model and UsersController implementation.

This reduced the amount of boilerplate code that needed to be written manually.

### 3. Input Validation

Copilot assisted with implementing model validation using data annotations such as `[Required]` and `[EmailAddress]`.

These attributes help prevent invalid user information from being submitted.

### 4. Error Handling

Copilot helped implement appropriate HTTP responses, including:

- 200 OK
- 201 Created
- 204 No Content
- 400 Bad Request
- 404 Not Found

### 5. API Testing

Copilot provided example Postman requests and expected responses for testing CRUD operations.

These examples support verification of successful operations and error scenarios.

### 6. Code Improvements

Copilot suggested several improvements, including:

- Automatically generating user IDs.
- Recording creation timestamps.
- Preventing updates to system-managed fields.
- Using thread synchronization for shared in-memory data.
- Organizing endpoints using REST conventions.

## Technologies Used

- C#
- ASP.NET Core Web API
- Swagger / OpenAPI
- Postman
- Microsoft Copilot

## Limitations

The current implementation uses in-memory storage.

User data is not persisted when the application restarts.

Future improvements could include database integration, authentication, authorization, and automated testing.

## Conclusion

Microsoft Copilot assisted with project setup, code generation, validation, error handling, and preparation of API tests.

The implementation provides the five required CRUD endpoints. Successful execution of the Postman tests is needed to confirm that the API functions as expected.

# Part 2: Debugging and Optimizing the User Management API

## Overview

The second development activity focused on debugging and improving the TechHive Solutions User Management API.

Microsoft Copilot was used to review the existing implementation, identify potential issues, suggest improvements, and generate additional test cases.

## 1. Issues Identified

Code review identified several areas requiring improvement:

1. Insufficient validation of whitespace-only input.
2. No prevention of duplicate email addresses.
3. Missing explicit validation for negative or zero user IDs.
4. No centralized handling of unexpected exceptions.
5. Limited constraints on input field lengths.
6. Inconsistent error response formatting.

## 2. Improvements Implemented

### Input Validation

Added additional validation attributes to the User model.

These enforce minimum and maximum field lengths and validate email addresses.

A separate validation helper was introduced to reject whitespace-only values.

### Duplicate Email Prevention

Added case-insensitive email comparisons to prevent users from registering duplicate email addresses.

Duplicate email requests now return HTTP 409 Conflict.

### Error Handling

Implemented centralized exception handling in Program.cs.

Unexpected request exceptions are logged, and clients receive a generic HTTP 500 response without sensitive exception details.

### Improved HTTP Responses

Added explicit validation of user IDs and standardized controller error responses.

The API returns appropriate HTTP status codes for invalid requests and nonexistent records.

### Code Optimization

Reviewed the GET endpoint and changed its response to use an array snapshot.

The existing synchronization mechanism was retained to protect shared in-memory data.

## 3. How Microsoft Copilot Assisted

Copilot assisted with:

- Reviewing existing C# controller code.
- Identifying validation gaps.
- Suggesting additional data annotations.
- Generating duplicate email checks.
- Improving error-handling logic.
- Recommending centralized exception handling.
- Generating HTTP requests for edge-case testing.
- Preparing technical documentation.

Copilot reduced the amount of repetitive code required and helped identify issues that could otherwise have been overlooked.

## 4. Testing

The following scenarios were prepared for validation:

- Valid user creation.
- Empty or whitespace-only names.
- Invalid email addresses.
- Duplicate email addresses.
- Nonexistent user IDs.
- Negative user IDs.
- Updating nonexistent users.
- Deleting nonexistent users.
- Retrieving all users.

The tests can be executed using Visual Studio Code's REST Client extension.

Actual results should be recorded after execution.

## 5. Remaining Limitations

The API continues to use in-memory storage.

Future enhancements should include:

- Persistent database storage.
- Authentication and role-based authorization.
- Automated unit and integration tests.
- Database-level email uniqueness constraints.
- Pagination for large user collections.

## Conclusion

Microsoft Copilot assisted with identifying potential bugs and generating targeted fixes for validation, error handling, and data integrity.

The updated API is designed to provide more reliable CRUD functionality and clearer error responses.

Successful execution of the test cases is required to confirm that the fixes work as intended.

---

# Part 3: Implementing Middleware with Microsoft Copilot

## Project Overview

The final phase of the TechHive Solutions User Management API project focused on implementing middleware for request logging, centralized exception handling, and token-based authentication.

Microsoft Copilot assisted with generating middleware components, configuring the middleware pipeline, and preparing test cases.

## 1. Logging Middleware

Implemented RequestLoggingMiddleware to record:

- HTTP request methods.
- Request paths.
- HTTP response status codes.
- Request processing durations.

The middleware uses ASP.NET Core's built-in ILogger interface.

Logging was configured to capture both general API traffic and unauthorized requests.

## 2. Error-Handling Middleware

Implemented ErrorHandlingMiddleware to catch unhandled exceptions during request processing.

The middleware:

- Logs unexpected exceptions.
- Returns HTTP 500 responses.
- Produces consistent JSON error messages.
- Avoids exposing internal exception details to clients.

## 3. Authentication Middleware

Implemented TokenAuthenticationMiddleware to validate bearer tokens supplied in HTTP Authorization headers.

The middleware rejects missing or invalid tokens with HTTP 401 Unauthorized responses.

A development token is configured using .NET User Secrets.

The implementation demonstrates token-based access control using a shared API token.

## 4. Middleware Pipeline

Configured middleware in Program.cs.

The pipeline includes:

1. Outer request logging.
2. Centralized exception handling.
3. HTTPS redirection.
4. Token authentication.
5. CORS handling.
6. Authenticated request logging.
7. Swagger middleware.
8. Authorization middleware.
9. Controller routing.

This configuration allows the application to log requests, handle exceptions, and restrict access to protected endpoints.

## 5. How Microsoft Copilot Assisted

Microsoft Copilot helped:

- Generate reusable middleware classes.
- Implement request and response logging.
- Introduce request-duration measurements.
- Centralize exception handling.
- Generate bearer-token validation logic.
- Improve token comparison using FixedTimeEquals.
- Configure middleware execution order.
- Generate HTTP requests for authentication testing.
- Identify security considerations and implementation limitations.

## 6. Testing

The following test scenarios were prepared:

- Health check without authentication.
- API access with a valid token.
- API access with an invalid token.
- API access without a token.
- Creating, retrieving, updating, and deleting users.
- Handling invalid user input.
- Handling nonexistent user records.
- Handling simulated server exceptions.
- Verifying request and response logs.

Test results should be recorded after executing the requests.

## 7. Security Considerations

The current implementation uses a shared bearer token for demonstration purposes.

Production improvements should include:

- Microsoft Entra ID authentication.
- JWT bearer-token validation.
- Role-based authorization for HR and IT users.
- HTTPS enforcement.
- Secure credential management.
- Centralized audit-log storage.
- Restricted CORS origins.

## Conclusion

Microsoft Copilot assisted with implementing logging, error-handling, and authentication middleware for the TechHive Solutions User Management API.

The resulting code demonstrates middleware development and integration in ASP.NET Core.

Successful execution of the test cases is required to verify that all middleware components function correctly.