# Product API - .NET 8 Web API

## How to run
1. Have .NET 8 SDK installed
2. Open terminal in project folder
3. `dotnet run`
4. Open https://localhost:7XXX/swagger

## Login
POST /api/auth/login
```json
{ "username": "test", "password": "test" }