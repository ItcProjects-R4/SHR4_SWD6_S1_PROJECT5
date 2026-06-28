# Setup Guide

## Prerequisites

- .NET 8 SDK
- Node.js 18+
- SQL Server (local or remote)
- Git

## Database Setup

1. Ensure SQL Server is running on port `1433`.
2. Update `src/HalaqaEduManager.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=HalaqaEduManagerDb;User Id=sa;Password=YOUR_DB_PASSWORD;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG",
    "Issuer": "HalaqaEduManager",
    "Audience": "HalaqaEduManager",
    "ExpiryInMinutes": 180
  },
  "EmailSettings": {
    "SmtpServer": "smtp-relay.brevo.com",
    "Port": 587,
    "SenderName": "HalaqaEduManager",
    "SenderEmail": "your-email@example.com",
    "Username": "your-smtp-username",
    "AppPassword": "your-smtp-app-password"
  }
}
```

**Important:** Replace the placeholder values below:

- `YOUR_DB_PASSWORD`: your SQL Server password
- `YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG`: a secure JWT secret key
- `your-email@example.com`: sender email address
- `your-smtp-username`: SMTP username
- `your-smtp-app-password`: SMTP password

## Run the Backend (API)

```bash
cd src/HalaqaEduManager.API
dotnet restore
dotnet run
```

The API runs at `http://localhost:5018`.

Swagger UI is available at `http://localhost:5018/swagger`.

## Run the Frontend (React Client)

```bash
cd client
npm install
cp .env.example .env
npm run dev
```

The client runs at `http://localhost:5173`.

## Security Notes

### 1. Keep sensitive settings out of source control

- `.env` is included in `.gitignore`
- Do not commit real credentials in `appsettings.json`
- Use User Secrets for local development or environment variables in production

### 2. CORS Policy

- CORS is restricted to `http://localhost:5173` and `http://localhost:5174`
- Update allowed origins for production deployment

### 3. JWT and HTTPS

- HTTPS is enabled for JWT in production
- Development mode may run without HTTPS

## Project Structure

```
HalaqaEduManager/
├── src/
│   ├── HalaqaEduManager.API/          # API layer
│   ├── HalaqaEduManager.Application/   # Application layer (CQRS)
│   ├── HalaqaEduManager.Domain/        # Domain layer (Entities)
│   ├── HalaqaEduManager.Persistence/   # Persistence layer (EF Core)
│   └── HalaqaEduManager.Infrastructure/ # Infrastructure layer (JWT, Email)
├── client/                             # React frontend
├── tests/                              # Unit and integration tests
└── ERD/                                # Database diagram
```

## Resolved Issues

1. ✅ Removed sensitive secrets from `appsettings.json`
2. ✅ Restricted CORS policy to specific origins
3. ✅ Enabled HTTPS for JWT in production
4. ✅ Added `.env.example` for the client

## Support

For more details, see:

- `Project_Documentation.md` - full project documentation
- `Project_Plan.md` - project plan and milestones
