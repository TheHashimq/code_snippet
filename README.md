# Snippet Manager API

A RESTful API for managing code snippets, built with **ASP.NET Core**, **Entity Framework Core**, and **PostgreSQL**.

## Tech Stack

* ASP.NET Core Web API
* C#
* Entity Framework Core
* PostgreSQL
* Npgsql

## Features

* CRUD operations for snippets
* Language filtering
* Pagination
* Request validation
* Error handling
* Logging

## API Endpoints

| Method   | Endpoint            | Description      |
| -------- | ------------------- | ---------------- |
| `GET`    | `/api/snippet`      | Get all snippets |
| `GET`    | `/api/snippet/{id}` | Get a snippet    |
| `POST`   | `/api/snippet`      | Create a snippet |
| `PUT`    | `/api/snippet/{id}` | Update a snippet |
| `DELETE` | `/api/snippet/{id}` | Delete a snippet |

### Filtering & Pagination

```text
GET /api/snippet?language=C%23&page=1&pageSize=10
```

## Setup

### 1. Configure PostgreSQL

Create a database named `snippetmanager` and update the connection string in `appsettings.json`.

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=snippetmanager;Username=postgres;Password=YOUR_PASSWORD"
}
```

### 2. Apply Migrations

```bash
dotnet ef database update
```

### 3. Run

```bash
dotnet run
```

## Example Request

```http
POST /api/snippet
Content-Type: application/json
```

```json
{
  "title": "Hello World",
  "code": "Console.WriteLine(\"Hello World\");",
  "language": "C#"
}
```

## Project Structure

```text
Controllers/
Data/
Dtos/
Migrations/
Models/
Program.cs
appsettings.json
```

## License

This project is for learning purposes.
