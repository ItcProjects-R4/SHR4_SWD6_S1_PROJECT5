# Project Requirements

## Prerequisites

- .NET 8 SDK
- Node.js 18 or later
- SQL Server 2019 or later
- Git
- Visual Studio Code or Visual Studio

## Environment Configuration

Update `src/HalaqaEduManager.API/appsettings.json` with the following settings:

- `ConnectionStrings`
- `JwtSettings`
- `EmailSettings` (optional)

## Run the Project

### Backend

```bash
cd src/HalaqaEduManager.API
dotnet restore
dotnet run
```

### Frontend

```bash
cd client
npm install
npm run dev
```

## Notes

- Use `TrustServerCertificate=True` in your SQL Server connection string for local testing.
- Do not commit real credentials or secrets to source control.
- Add a demo video link to `README.md` after recording the walkthrough.
