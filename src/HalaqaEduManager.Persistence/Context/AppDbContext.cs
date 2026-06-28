using System.Linq.Expressions;
using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HalaqaEduManager.Persistence.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<TeacherPhoneNumber> TeacherPhoneNumbers => Set<TeacherPhoneNumber>();
    public DbSet<TeacherScientificAchievement> TeacherScientificAchievements => Set<TeacherScientificAchievement>();
    public DbSet<TeacherSupervision> TeacherSupervisions => Set<TeacherSupervision>();

    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentAchievement> StudentAchievements => Set<StudentAchievement>();

    public DbSet<Guardian> Guardians => Set<Guardian>();
    public DbSet<GuardianPhoneNumber> GuardianPhoneNumbers => Set<GuardianPhoneNumber>();
    public DbSet<StudentGuardian> StudentGuardians => Set<StudentGuardian>();

    public DbSet<Halaqa> Halaqas => Set<Halaqa>();
    public DbSet<StudentHalaqa> StudentHalaqas => Set<StudentHalaqa>();
    public DbSet<HalaqaTeacher> HalaqaTeachers => Set<HalaqaTeacher>();

    public DbSet<Surah> Surahs => Set<Surah>();
    public DbSet<Recitation> Recitations => Set<Recitation>();
    public DbSet<Preparation> Preparations => Set<Preparation>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    public DbSet<CoCurriculum> CoCurriculums => Set<CoCurriculum>();
    public DbSet<TeacherCoCurriculum> TeacherCoCurriculums => Set<TeacherCoCurriculum>();
    public DbSet<StudentCoCurriculum> StudentCoCurriculums => Set<StudentCoCurriculum>();

    public DbSet<StudentCommittee> StudentCommittees => Set<StudentCommittee>();
    public DbSet<StudentCommitteeMembership> StudentCommitteeMemberships => Set<StudentCommitteeMembership>();
    public DbSet<StudentCommitteeManager> StudentCommitteeManagers => Set<StudentCommitteeManager>();

    public DbSet<StudentActivity> StudentActivities => Set<StudentActivity>();
    public DbSet<StudentActivityParticipation> StudentActivityParticipations => Set<StudentActivityParticipation>();
    public DbSet<StudentActivityOrganization> StudentActivityOrganizations => Set<StudentActivityOrganization>();

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(SoftDeletableEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(SoftDeletableEntity.IsDeleted));
                var notDeleted = Expression.Not(property);
                var lambda = Expression.Lambda(notDeleted, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }
}