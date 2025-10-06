# TaskMaster API

TaskMaster API is a RESTful web service for managing tasks, categories, and users. It is built with ASP.NET Core and uses Entity Framework Core for data access. The API supports JWT authentication.

## Features

- User registration and authentication (JWT)
- CRUD operations for tasks and categories
- Task filtering, searching, and pagination
- Dashboard statistics for tasks
- Swagger API documentation

## Technologies Used

- ASP.NET Core 9
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT Authentication
- Swagger (OpenAPI)

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

### Setup

1. **Clone the repository:**
   ```sh
   git clone <your-repo-url>
   cd TaskMaster.API
   ```
2. **Configure the database connection:**

   - Update `appsettings.json` and `appsettings.Development.json` with your SQL Server connection string under `DefaultConnection`.

3. **Apply migrations:**

   ```sh
   dotnet ef database update
   ```

4. **Run the API:**

   ```sh
   dotnet run
   ```

5. **Access Swagger UI:**
   - Navigate to `https://localhost:7190` (or your configured port) to view and test the API endpoints.

## API Endpoints

### Authentication

- `POST /api/users/register` — Register a new user
- `POST /api/users/login` — Login and receive JWT token

### Tasks

- `GET /api/tasks` — Get all tasks (supports filtering, pagination)
- `GET /api/tasks/{id}` — Get task by ID
- `POST /api/tasks` — Create a new task
- `PUT /api/tasks/{id}` — Update a task
- `DELETE /api/tasks/{id}` — Delete a task
- `GET /api/tasks/dashboard` — Get dashboard statistics

### Categories

- `GET /api/categories` — Get all categories
- `POST /api/categories` — Create a new category
- `PUT /api/categories/{id}` — Update a category
- `DELETE /api/categories/{id}` — Delete a category

## Project Structure

```
TaskMaster.API/
├── Controllers/
├── Data/
├── DTOs/
├── Enums/
├── Migrations/
├── Models/
├── Repository/
├── Utilities/
├── appsettings.json
├── Program.cs
├── TaskMaster.API.csproj
```
