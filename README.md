# UserManagementAPI

Small ASP.NET Core Web API for managing users (CRUD).

## Run

1. `dotnet restore`
2. `dotnet build`
3. `dotnet run`

The app uses development launch settings and may run on dynamic local ports.

## Endpoints

- `GET /api/users`
- `GET /api/users/{id}`
- `POST /api/users`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`

## Notes

- Swagger/OpenAPI is enabled in Development.
- Model validation is applied to user fields (name, email, department).
