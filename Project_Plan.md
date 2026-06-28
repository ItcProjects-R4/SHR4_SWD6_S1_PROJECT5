# HalaqaEduManager - Project Plan

## 1. Overview
HalaqaEduManager is an integrated system for managing Quranic schools (Halaqaat), built with **.NET 8 Web API** and **SQL Server**, following **Clean Architecture** principles with **CQRS** pattern using **MediatR**.

---

## 2. Phases

- **Phase 1: Database & Infrastructure Setup** (Completed)
- **Phase 2: Authentication & Identity (JWT)** (Completed)
- **Phase 3: Core Education Management** (Completed)
- **Phase 4: Extended Features (Co-Curriculums, Committees, Activities)** (Completed)
- **Phase 5: Notifications, Achievements & Polish** (Completed)

---

### Phase 1: Database & Infrastructure Setup
**Goal:** Build the project foundation and prepare the database.
**Steps:**
1. Create Clean Architecture project structure (5 layers: Domain, Application, Persistence, Infrastructure, API).
2. Define all Entities and relationships in Domain layer, configure DB via EF Core in Persistence.
3. Build Generic Repository Pattern and Unit of Work in Application & Persistence layers.
4. Database Seeding (Roles: Admin, Teacher, Student, Guardian + 114 Surahs).

---

### Phase 2: Authentication & Identity
**Goal:** User management and API security with JWT Tokens.
**Steps:**
1. Integrate ASP.NET Core Identity with custom entities (ApplicationUser, Role, UserRole).
2. Build encryption and JWT Token Generator services in Infrastructure layer.
3. Create Register/Login logic via CQRS (MediatR) in Application layer.
4. Build AuthController in API layer.

---

### Phase 3: Core Education Management
**Goal:** Build daily operations for the Quranic school.
**Steps:**
1. **Teachers & Halaqas:** CRUD for Teachers and Halaqas, HalaqaTeacher linking, TeacherSupervision.
2. **Students & Guardians:** Student registration, StudentGuardian linking, StudentHalaqa enrollment.
3. **Daily Operations:** Attendance, Recitation, Preparation tracking.

---

### Phase 4: Extended Features
**Goal:** Enable additional educational and social features.
**Steps:**
1. **Co-Curriculum:** Tajweed, Aqeedah, Seerah curricula management, teacher/student assignments.
2. **Student Committees:** Committee creation, manager assignment, membership management.
3. **Student Activities:** Activities organization, student participation tracking and evaluation.

---

### Phase 5: Notifications, Achievements & Polish
**Goal:** Finalize the system with interactive features and production polish.
**Steps:**
1. **Achievements (Honor Board):** Student achievements CRUD with AchievementType enum.
2. **Notifications:** Send/Read/MarkAll/Delete notifications with NotificationType enum.
3. **Global Exception Handling:** GlobalExceptionHandlerMiddleware, Custom Exceptions (NotFoundException, ValidationException, BadRequestException).
4. **FluentValidation:** ValidationBehaviour MediatR Pipeline + Validators for all new commands.

---

## 3. Current Status

ALL 5 PHASES COMPLETED SUCCESSFULLY!

### Phase 5 Deliverables:

| Component | Files Created | Status |
|-----------|--------------|--------|
| Enums | AchievementType.cs, NotificationType.cs | Done |
| Entities (Updated) | StudentAchievement.cs, Notification.cs | Done |
| DTOs | StudentAchievementDto.cs, NotificationDto.cs | Done |
| Exceptions | NotFoundException.cs, ValidationException.cs, BadRequestException.cs | Done |
| Behaviours | ValidationBehaviour.cs (MediatR Pipeline) | Done |
| Achievements Feature | Commands (CRUD) + Queries + Validators | Done |
| Notifications Feature | Commands (Send, Read, ReadAll, Delete) + Queries + Validators | Done |
| Controllers | AchievementsController.cs, NotificationsController.cs | Done |
| Middleware | GlobalExceptionHandlerMiddleware.cs | Done |
| DI Registration | FluentValidation + ValidationBehaviour | Done |
| Migration | Phase5_AchievementsNotificationsEnhancements | Done |

### New API Endpoints:

**Achievements:**
- POST   /api/achievements - Create achievement
- PUT    /api/achievements/{id} - Update achievement
- DELETE /api/achievements/{id} - Delete achievement
- GET    /api/achievements/{id} - Get achievement by ID
- GET    /api/achievements - Get all achievements
- GET    /api/achievements/student/{studentId} - Get student achievements

**Notifications:**
- POST   /api/notifications - Send notification
- GET    /api/notifications/user/{userId} - Get user notifications
- GET    /api/notifications/user/{userId}/unread-count - Unread count
- PATCH  /api/notifications/{id}/read - Mark as read
- PATCH  /api/notifications/user/{userId}/read-all - Mark all as read
- DELETE /api/notifications/{id} - Delete notification

---

## 4. Architecture

```
HalaqaEduManager/
  Domain/          -> Entities, Enums, Common (BaseEntity, AuditableEntity)
  Application/     -> Features (CQRS), DTOs, Interfaces, Exceptions, Behaviours, Validators
  Persistence/     -> DbContext, Migrations, Repositories, UnitOfWork, Seed
  Infrastructure/  -> JWT, Password Hashing, External Services
  API/             -> Controllers, Middleware, Program.cs
```

## 5. Tech Stack

| Technology | Purpose |
|-----------|---------|
| .NET 8 Web API | Core framework |
| Entity Framework Core 8 | Database ORM |
| SQL Server | Database |
| MediatR | CQRS pattern |
| FluentValidation | Input validation |
| JWT Bearer | Authentication |
| AutoMapper | Entity mapping |
| Swagger (Swashbuckle) | API documentation |
