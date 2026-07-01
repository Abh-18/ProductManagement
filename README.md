# Product Management API

An enterprise-grade ASP.NET Core 8 Web API demonstrating Clean Architecture, Identity, JWT Authentication, API Versioning, and Docker containerization.

## Features

*   **Clean Architecture:** Separation of concerns (Domain, Application, Infrastructure, API).
*   **Repository Pattern:** Abstraction of data access.
*   **Authentication & Authorization:** ASP.NET Core Identity with JWT and Refresh Token flows.
*   **API Versioning:** URL-segment API versioning (e.g., `/api/v1/...`) with Swagger Explorer integration.
*   **Pagination:** Built-in paginated responses for efficient data retrieval.
*   **Testing:** xUnit and Moq for unit testing. WebApplicationFactory for API testing.
*   **Dockerized:** Ready to run using `docker-compose`.

## Getting Started

### Prerequisites

*   .NET 8 SDK
*   SQL Server (or Docker for running the DB container)
*   Docker (Optional, for containerized deployment)

### Running Locally (Without Docker)

1.  Update the `DefaultConnection` string in `ProductManagement.API/appsettings.json` to point to your SQL Server instance.
2.  Open a terminal in the root directory and navigate to the API project:
    ```bash
    cd ProductManagement.API
    ```
3.  Apply Entity Framework Core migrations to create the database:
    ```bash
    dotnet ef database update --startup-project ProductManagement.API --project ProductManagement.Infrastructure
    ```
4.  Run the application:
    ```bash
    dotnet run
    ```
5.  Access the Swagger UI at `http://localhost:5000/swagger`.

### Running with Docker

1.  Open a terminal in the root directory.
2.  Run Docker Compose:
    ```bash
    docker-compose up -d
    ```
3.  The API will be available at `http://localhost:8080/swagger`. Note that Entity Framework migrations will need to be applied to the Dockerized database, or you can configure EF Core to apply them automatically on startup in `Program.cs`.

## Testing

Run the tests using the following command from the root directory:

```bash
dotnet test
```

## Technologies Used

*   C# & .NET 8
*   Entity Framework Core
*   ASP.NET Core Identity
*   JWT (JSON Web Tokens)
*   Asp.Versioning.Mvc
*   xUnit & Moq
*   Docker & Docker Compose
