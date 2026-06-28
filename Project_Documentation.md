# Halaqa Edu Manager Documentation

This document explains the architecture, entity model, and key design decisions for Halaqa Edu Manager.

## 1. Project Architecture

The application follows Clean Architecture principles, separating concerns into distinct layers:

- `HalaqaEduManager.Domain`: Core domain entities, enums, and shared models.
- `HalaqaEduManager.Application`: Business rules, CQRS handlers, DTOs, interfaces, and validation.
- `HalaqaEduManager.Infrastructure`: Concrete implementations for authentication, email, hashing, and external services.
- `HalaqaEduManager.Persistence`: Entity Framework Core DbContext, entity configurations, repositories, migrations, and seeding.
- `HalaqaEduManager.API`: REST API controllers, middleware, and HTTP routing.

## 2. Entity Model (29 Entities)

The system uses 29 entities across user management, Halaqa operations, activities, committees, co-curriculum, achievements, and supervision.

### System and User Entities

1. **ApplicationUser**
   - Represents the core user account.
   - Linked to either a `Student`, `Teacher`, or `Guardian` profile.

2. **Role**
   - Represents a user role such as Admin, Teacher, Student, or Guardian.
   - Connected to users through `UserRole`.

3. **UserRole**
   - A junction entity mapping users to roles.
   - Supports many-to-many relationships between `ApplicationUser` and `Role`.

4. **Notification**
   - Stores notifications for users.
   - Linked to the receiving user and includes message details.

### Core Halaqa Entities

5. **Student**
   - Represents a student profile.
   - Connected to attendance, recitation, preparation, halaqa enrollment, and guardians.

6. **Teacher**
   - Represents a teacher or instructor.
   - Connected to halaqas, student progress, and supervision relationships.

7. **Guardian**
   - Represents a student's guardian.
   - Linked to students and notification records.

8. **Halaqa**
   - Represents a Quranic class or circle.
   - Connected to students and teachers through enrollment entities.

### Core Junction Entities

9. **StudentHalaqa**
   - Links `Student` to `Halaqa`.
   - Tracks enrollment metadata and membership.

10. **HalaqaTeacher**
   - Links `Teacher` to `Halaqa`.
   - Defines teacher assignments for each halaqa.

11. **StudentGuardian**
   - Links `Student` to `Guardian`.
   - Supports multiple guardians per student and multiple students per guardian.

### Daily Operations Entities

12. **Surah**
   - Represents a Quranic surah with name, ayah count, and revelation type.
   - Used by recitation and preparation records.

13. **Attendance**
   - Records student attendance for each session.
   - Linked to `Student`, `Halaqa`, and the registering `Teacher`.

14. **Recitation**
   - Records student recitation performance for a specified surah.
   - Linked to `Student`, `Halaqa`, `Teacher`, and `Surah`.

15. **Preparation**
   - Records student preparation progress.
   - Linked to `Student`, `Teacher`, `Halaqa`, and `Surah`.

### Activity Entities

16. **StudentActivity**
   - Represents extracurricular student activities.

17. **StudentActivityOrganization**
   - Represents the organization behind activities.

18. **StudentActivityParticipation**
   - Links `Student` to `StudentActivity`.
   - Tracks participation details.

### Committee Entities

19. **StudentCommittee**
   - Represents student committees or clubs.

20. **StudentCommitteeMembership**
   - Links `Student` to `StudentCommittee`.

21. **StudentCommitteeManager**
   - Links a `Student` or `Teacher` as a committee manager.
   - Defines committee leadership responsibilities.

### Co-Curriculum Entities

22. **CoCurriculum**
   - Represents supplementary learning tracks such as Tajweed, Seerah, or Aqeedah.

23. **StudentCoCurriculum**
   - Links `Student` to co-curriculum tracks.

24. **TeacherCoCurriculum**
   - Links `Teacher` to the co-curriculum content they teach.

### Achievement and Contact Entities

25. **StudentAchievement**
   - Records student milestones, awards, and academic accomplishments.

26. **TeacherScientificAchievement**
   - Records teacher credentials and academic achievements.

27. **GuardianPhoneNumber**
   - Stores guardian phone numbers.

28. **TeacherPhoneNumber**
   - Stores teacher phone numbers.

### Supervision Entity

29. **TeacherSupervision**
   - Models supervision relationships between teachers.
   - Allows one teacher to supervise another.

## 3. Database Configuration and Fluent API

The `Persistence` layer uses EF Core with explicit configuration classes for each entity.

Key configuration patterns:

- **Constraints:** Enforce required fields and maximum lengths using `IsRequired()` and `HasMaxLength()`.
- **Table Naming:** Explicitly map tables with `ToTable()`.
- **Relationships:** Define navigation properties and foreign keys with `HasOne(...).WithMany(...)`.
- **Delete Behavior:** Use `DeleteBehavior.Restrict` for sensitive relationships and cascade where safe.
- **Default Values:** Set default values for common fields and maintain database compatibility.

## 4. Advanced Design Concepts

The project applies several architectural practices:

- **Base Entities:** Shared properties like `Id`, `CreatedAt`, `UpdatedAt`, `IsActive`, and `IsDeleted` are centralized.
- **Soft Delete:** Records are soft deleted using `IsDeleted` instead of being permanently removed.
- **Enums:** Enums standardize domain values such as roles, notification types, and statuses.
- **CQRS:** MediatR separates command behavior from query behavior.
- **Global Exception Handling:** Middleware standardizes API error responses.
- **Validation Pipeline:** FluentValidation validates requests before handler execution.
