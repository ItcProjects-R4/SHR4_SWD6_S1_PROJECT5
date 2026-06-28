# Halaqa Edu Manager

Halaqa Edu Manager is a Quranic school management platform built to support administrators, teachers, students, and guardians through a unified web dashboard.

## Project Overview

This system manages Halaqaat (Quranic circles) and includes features for user management, attendance tracking, recitation monitoring, student achievements, and internal notifications.

## Core Objectives

- Manage Halaqas, student enrollments, and lesson schedules.
- Track attendance, recitation, and preparation progress.
- Record achievements and deliver targeted notifications.
- Support role-based access for Admin, Teacher, Student, and Guardian.
- Provide an RTL-friendly interface for Arabic users.

## Technology Stack

- ASP.NET Core 8
- Entity Framework Core
- MediatR (CQRS)
- FluentValidation
- SQL Server
- React + Vite + TypeScript
- Zustand
- JWT Authentication

## Key Features

- Multi-role authentication with protected routes.
- Admin dashboard for user, halaqa, student, attendance, and guardian management.
- Teacher workflows for recitation, preparation, and progress tracking.
- Student achievement board and notification center.
- Guardian notification access and read status.
- RTL-compatible front-end experience.

## Running the Project

### Backend

```bash
cd src/HalaqaEduManager.API
dotnet restore
dotnet run
```

The API runs at `http://localhost:5018` by default.

### Frontend

```bash
cd client
npm install
npm run dev
```

The client runs at `http://localhost:5173`.

### Default Admin Account

The project seeds a default admin user during database initialization:

- Email: `admin@halaqa.com`
- Password: `Admin@123456`

## Project Structure

- `src/HalaqaEduManager.Domain`: Core entities and enums.
- `src/HalaqaEduManager.Application`: Business logic, CQRS handlers, and validators.
- `src/HalaqaEduManager.Infrastructure`: Authentication, email, and service implementations.
- `src/HalaqaEduManager.Persistence`: EF Core context, configurations, repositories, and seed data.
- `src/HalaqaEduManager.API`: REST API controllers and middleware.
- `client`: React front-end application.

## Screenshots

![Login](./docs/login-screen.png)
![Dashboard](./docs/dashboard-screen.png)
![Halaqas](./docs/halaqas-screen.png)
![Students](./docs/students-screen.png)
![Attendance](./docs/attendance-screen.png)
![Recitation](./docs/recitation-screen.png)
![Achievements](./docs/achievements-screen.png)
![Notifications](./docs/notifications-screen.png)

## Demo Video

A short project overview video is available in the documentation folder:

- [Halaqaat Project Demo](./docs/Halaqaat_Presentation_Video.mp4)

## Notes

- Update `src/HalaqaEduManager.API/appsettings.json` with your database connection and JWT settings.
- Do not commit real credentials or secrets to source control.
- Swagger is available at `http://localhost:5018/swagger` when the API is running.

## Future Improvements

- Add email or SMS notification delivery.
- Add analytics and reporting dashboards.
- Improve guardian and student mobile support.
- Add audit logging and more granular role permissions.
