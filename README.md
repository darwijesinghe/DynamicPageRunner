# Dynamic Page Runner

Dynamic Page Runner is a .NET 8 Web API built as an R&D (research and development) project for a client request.  
The goal was to explore whether Razor pages and database tables could be created and executed dynamically at runtime.

## Features

- Dynamic Razor page editor (HTML + C# backend logic)
- Live preview rendering
- Dynamic table builder (columns, PK, FK, required, etc.)
- Creates SQL tables instantly using raw SQL (no migrations)
- Entity Framework Core used for database access

## Tech Stack

- .NET 8 Web API
- Entity Framework Core
- SQL Server (or any supported EF Core database)
- Monaco Editor (frontend code editor)
- RazorLight + Roslyn compiler used for dynamic Razor rendering and backend C# execution

## Pages

| Page				   | URL				   | Purpose								   |
| -------------------- | --------------------- | ----------------------------------------- |
| `admin.html`		   | `/admin.html`		   | Create & edit dynamic Razor pages		   |
| `table-builder.html` | `/table-builder.html` | Create & edit database tables dynamically |

## Run the Project

```bash
dotnet restore
dotnet ef database update
dotnet run
```

Then open:

```bash
http://localhost:5248/admin.html
http://localhost:5248/table-builder.html
```

## Support

Darshana Wijesinghe  
Email address - [dar.mail.work@gmail.com](mailto:dar.mail.work@gmail.com)  
Linkedin - [darwijesinghe](https://www.linkedin.com/in/darwijesinghe/)  
GitHub - [darwijesinghe](https://github.com/darwijesinghe)

## License

This project is licensed under the terms of the **MIT** license.