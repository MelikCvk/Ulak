# Ulak

**Ulak** is an open-source internal messaging web application built with ASP.NET Core MVC and .NET 10. It provides registered users with an organized messaging experience and administrators with tools to manage users and reported content.

[Turkish documentation](README.md) · [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md) · [MIT License](LICENSE.txt)

## Features

- User registration, sign-in, email-based password recovery, and account lockout.
- Inbox, sent messages, starred messages, drafts, and trash.
- Rich-text composition with server-side HTML sanitization.
- File attachments, replies, search, and filtering.
- Per-user message state, categories, user blocking, and message reporting.
- Administrative dashboard, user management, and reported-message review.
- Responsive Bootstrap 5.3 interface with light and dark themes.

## Technology

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| ORM | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity |
| Frontend | Razor Views, Bootstrap 5.3, jQuery |
| Rich text | Quill.js |
| HTML sanitization | HtmlSanitizer |
| Image validation | SixLabors.ImageSharp |
| License | MIT |

## Getting started

### Prerequisites
- .NET 10 SDK
- Microsoft SQL Server or SQL Server Express
- An SMTP account for email-based features

### Setup
1. Clone https://github.com/MelikCvk/Ulak.git
2. Open the solution in Visual Studio or your preferred .NET IDE.
3. Configure the database connection string and email settings using your local development configuration. Never commit credentials or secrets.
4. From the solution directory, run:

   dotnet restore

   dotnet build

5. Apply Entity Framework Core migrations using the project's configured DbContext and migration setup, then run the web application.

Configuration names and migration commands may vary with the current project setup. Check the application configuration and project files before running database commands.

## Project status

Ulak is an independently maintained project. Bug reports, focused feature suggestions, documentation improvements, and code contributions are welcome. The project does not currently claim a particular number of users, external contributors, or production deployments.

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md) before opening an issue or pull request.

## Security

Read [SECURITY.md](SECURITY.md) for responsible vulnerability reporting.

## License

Ulak is licensed under the [MIT License](LICENSE.txt).
