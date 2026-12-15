# Todo API

A to-do list: an ASP.NET Core (.NET 10) Web API with Entity Framework Core, and a small web page
that calls it with plain JavaScript. It started from Microsoft's ASP.NET Core to-do tutorial and
was later moved from .NET Core 2.1 to .NET 10.

## Endpoints

| Method and path | What it does |
|---|---|
| `GET /api/todo` | List all items |
| `GET /api/todo/{id}` | Get one item |
| `POST /api/todo` | Add an item; the server chooses the id |
| `PUT /api/todo/{id}` | Replace an item |
| `DELETE /api/todo/{id}` | Remove an item |

A name is required and can be up to 200 characters. Data is held in memory and resets on restart.

## Run it

```
cd TodoApi
dotnet run
```

Then open `https://localhost:5001`.

## Test it

```
dotnet test
```

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
