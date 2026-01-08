# PersonDemo

Minimal ASP.NET Core (`.NET 10`) demo exposing a single `GET /person/{name}` endpoint and a Swagger UI.

## Prerequisites
- .NET 10 SDK
- Optional: Visual Studio 2026 or a terminal

## Build & run

1. Restore and build:

```
dotnet restore dotnet build
```

2. Add Swagger (Swashbuckle) if not already added:

```
dotnet add package Swashbuckle.AspNetCore
```

3. Run the app:

```
dotnet run
```

4. Open the Swagger UI in your browser:
- `https://localhost:{port}/` or `http://localhost:{port}/` (Swagger UI is served at the application root)

## What we started with
- A single-file `Program.cs` creating a minimal web app.
- An in-memory `people` list and an endpoint that returns people whose `FirstName` starts with the provided `name`.

## What we have done
- Ensured a `Person` model/class exists in the project (the app references `Person`).
- Added Swagger/OpenAPI support (`AddEndpointsApiExplorer`, `AddSwaggerGen` and `UseSwagger` / `UseSwaggerUI`).
- Configured a basic OpenAPI document (`Title`, `Version`, `Description`).
- Created a `.gitignore` to exclude build artifacts, editor folders, secrets, and OS files.
- Added this `README.md`.


























