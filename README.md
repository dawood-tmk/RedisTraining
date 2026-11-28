# RedisTraining

A layered ASP.NET Core Web API demonstrating Redis-backed distributed caching with SQL Server persistence.

## Features

- Employee CRUD API
- SQL Server persistence through Entity Framework Core
- Redis distributed caching through `IDistributedCache`
- Cache-aside reads for employee lists and individual employees
- Cache invalidation after create, update, and delete operations
- Swagger UI in the Development environment
- Nullable reference types and cancellation-token support

## Technology Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- Redis 7 or later
- Docker Desktop

## Solution Structure

```text
RedisTraining.API             HTTP API, configuration, and dependency registration
RedisTraining.Application     DTOs, interfaces, and application services
RedisTraining.Domain          Domain entities
RedisTraining.Infrastructure  EF Core persistence, repositories, and Redis cache adapter
```

The API uses the following flow:

```text
HTTP request -> Controller -> EmployeeService -> Repository -> SQL Server
									  |
									  +-> IDistributedCache -> Redis
```

## Prerequisites

Install the following software:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- SQL Server, SQL Server Express, or SQL Server Developer Edition
- The `dotnet-ef` tool for applying migrations

Install the EF Core command-line tool if it is not already available:

```powershell
dotnet tool install --global dotnet-ef
```

## Clone and Restore

```powershell
git clone https://github.com/dawood-tmk/RedisTraining.git
cd RedisTraining
dotnet restore
```

## Start Redis with Docker

The API can use an unauthenticated local Redis instance, but the recommended local setup uses a password:

```powershell
docker run --name redis-server -p 6379:6379 -d redis:7-alpine redis-server --requirepass 123
```

If the container already exists, start it with:

```powershell
docker start redis-server
```

Verify the connection:

```powershell
docker exec redis-server redis-cli -a 123 PING
```

The expected response is `PONG`. The Redis command `SET password 123` stores a normal key; it does not configure Redis authentication. Use `--requirepass` as shown above for password authentication.

## Configure Local Settings

Credentials are intentionally not committed to this repository. Set the connection strings in the current PowerShell session before running the API:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=RedisTraining;User Id=sa;Password=<your-sql-password>;TrustServerCertificate=True;Encrypt=False"
$env:Redis__ConnectionString = "localhost:6379,password=123"
```

For SQL Server Windows authentication, use a connection string appropriate for your machine, for example:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=RedisTraining;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
```

ASP.NET Core maps the double underscore (`__`) in environment variable names to a configuration section separator. These values override `appsettings.json` without placing secrets in Git.

## Create the Database

The repository contains an initial EF Core migration. Apply it using the configured SQL Server connection:

```powershell
dotnet ef database update --project .\RedisTraining.Infrastructure\RedisTraining.Infrastructure.csproj --startup-project .\RedisTraining.API\RedisTraining.API.csproj
```

## Run the API

```powershell
dotnet run --project .\RedisTraining.API\RedisTraining.API.csproj
```

The default launch URLs are:

- HTTP: `http://localhost:5263`
- HTTPS: `https://localhost:7107`
- Swagger: `https://localhost:7107/swagger`

The API needs both SQL Server and Redis to be available at startup and while requests are processed.

## API Endpoints

Base route: `/api/employees`

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/employees` | Return all employees |
| GET | `/api/employees/{id}` | Return one employee |
| POST | `/api/employees` | Create an employee |
| PUT | `/api/employees/{id}` | Update an employee |
| DELETE | `/api/employees/{id}` | Delete an employee |

Example request body for `POST` and `PUT`:

```json
{
  "firstName": "Dawood",
  "lastName": "Ahmed",
  "email": "dawood@example.com",
  "department": "Engineering"
}
```

Example PowerShell request:

```powershell
$employee = @{
	firstName = "Dawood"
	lastName = "Ahmed"
	email = "dawood@example.com"
	department = "Engineering"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5263/api/employees" -Method Post -ContentType "application/json" -Body $employee
Invoke-RestMethod -Uri "http://localhost:5263/api/employees" -Method Get
```

## Caching Behavior

`EmployeeService` uses Redis through the `ICacheService` abstraction:

- All employees use the key `employees:all`.
- Individual employees use the key `employees:{id}`.
- Cached entries expire after 10 minutes by default.
- Create, update, and delete operations invalidate affected cache entries.

## Configuration Reference

| Configuration key | Purpose |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Redis__ConnectionString` | Redis host, port, and optional password |

Do not commit passwords, tokens, or production connection strings. Use environment variables, .NET user secrets, or a managed secret store for local and deployed environments.

## License

No license has been selected yet. Add a license before accepting external contributions or allowing reuse of this project.
