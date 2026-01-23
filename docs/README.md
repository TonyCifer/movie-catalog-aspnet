# ASP.NET Core Movie Catalog

A full-stack movie catalog application built with ASP.NET Core MVC, MongoDB, and JWT authentication. Features complete CRUD functionality, user authentication, RESTful API endpoints, and comprehensive unit testing.

## Demo

![App Demo](./demo.gif)

## Features

- [x] **Create** - Add new movies with validation
- [x] **Read** - View all movies in a responsive catalog
- [x] **Update** - Edit existing movie details
- [x] **Delete** - Remove movies from database
- [x] **Authentication** - JWT-based user login and registration
- [x] **API Documentation** - Interactive Swagger/OpenAPI docs
- [x] **Unit Testing** - Comprehensive test coverage
- [ ] Add movie search and filtering
- [ ] Implement movie ratings and reviews
- [ ] Add image uploads for movie posters

## Tech Stack

- **Backend**: ASP.NET Core 9.0 MVC
- **Database**: MongoDB with MongoDB.Driver
- **Authentication**: JWT Bearer tokens + Cookie authentication
- **Security**: BCrypt password hashing
- **API Docs**: Swagger/OpenAPI
- **Testing**: xUnit
- **Frontend**: Razor Views, Bootstrap 5

## Prerequisites

Before running this application, ensure you have the following installed:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MongoDB Atlas account](https://www.mongodb.com/cloud/atlas/register) (or local MongoDB instance)

## Setup

1. Clone the repository:

```bash
git clone git@github.com:TonyCifer/movie-catalog-aspnet.git
cd movie-catalog-aspnet
```

2. Configure your settings:

Copy `appsettings.example.json` to `appsettings.json` and fill in your values:

```json
{
  "MongoSettings": {
    "ConnectionString": "your-mongodb-connection-string",
    ...
  },
  "JwtOptions": {
    "Key": "your-secret-key-at-least-32-characters",
    ...
  }
}
```

3. Restore dependencies:

```bash
dotnet restore
```

4. Run the application:

```bash
dotnet run --project MovieCatalog
# or for development with watch
dotnet watch --project MovieCatalog
```

5. The application will be available at `https://localhost:5001` (or the port shown in console)

## Running Tests

```bash
dotnet test
```

## API Documentation

When running in development mode, access the Swagger UI at:

```
https://localhost:5001/swagger
```

## License

This project is open source and available for educational purposes.
