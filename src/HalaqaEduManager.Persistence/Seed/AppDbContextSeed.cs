using System.Security.Cryptography;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using HalaqaEduManager.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace HalaqaEduManager.Persistence.Seed;

public static class AppDbContextSeed
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // 1. Seed Roles
        if (!await context.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new() { Name = "Admin" },
                new() { Name = "Teacher" },
                new() { Name = "Student" },
                new() { Name = "Guardian" }
            };

            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        // 2. Seed Default Admin User
        var adminEmail = "admin@halaqa.com";
        var adminExists = await context.ApplicationUsers.AnyAsync(u => u.Email == adminEmail);
        if (!adminExists)
        {
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole != null)
            {
                var adminPassword = HashPassword("Admin@123456");

                var adminUser = new ApplicationUser
                {
                    FirstName = "مدير",
                    LastName = "النظام",
                    Email = adminEmail,
                    PasswordHash = adminPassword,
                    IsActive = true,
                    IsEmailVerified = true,
                    VerificationOtp = null,
                    VerificationOtpExpiry = null
                };

                await context.ApplicationUsers.AddAsync(adminUser);
                await context.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = adminUser.Id,
                    RoleId = adminRole.Id
                };
                await context.UserRoles.AddAsync(userRole);
                await context.SaveChangesAsync();
            }
        }

        // 3. Seed Surahs
        if (!await context.Surahs.AnyAsync())
        {
            var surahs = GetSurahs();
            await context.Surahs.AddRangeAsync(surahs);
            await context.SaveChangesAsync();
        }
    }

    private static List<Surah> GetSurahs()
    {
        return new List<Surah>
        {
            new() { Number = 1, NameArabic = "الفاتحة", NameEnglish = "Al-Fatihah", AyahCount = 7, RevelationType = RevelationType.Makki },
            new() { Number = 2, NameArabic = "البقرة", NameEnglish = "Al-Baqarah", AyahCount = 286, RevelationType = RevelationType.Madani },
            new() { Number = 3, NameArabic = "آل عمران", NameEnglish = "Ali 'Imran", AyahCount = 200, RevelationType = RevelationType.Madani },
            new() { Number = 4, NameArabic = "النساء", NameEnglish = "An-Nisa", AyahCount = 176, RevelationType = RevelationType.Madani },
            new() { Number = 5, NameArabic = "المائدة", NameEnglish = "Al-Ma'idah", AyahCount = 120, RevelationType = RevelationType.Madani },
            new() { Number = 6, NameArabic = "الأنعام", NameEnglish = "Al-An'am", AyahCount = 165, RevelationType = RevelationType.Makki },
            new() { Number = 7, NameArabic = "الأعراف", NameEnglish = "Al-A'raf", AyahCount = 206, RevelationType = RevelationType.Makki },
            new() { Number = 8, NameArabic = "الأنفال", NameEnglish = "Al-Anfal", AyahCount = 75, RevelationType = RevelationType.Madani },
            new() { Number = 9, NameArabic = "التوبة", NameEnglish = "At-Tawbah", AyahCount = 129, RevelationType = RevelationType.Madani },
            new() { Number = 10, NameArabic = "يونس", NameEnglish = "Yunus", AyahCount = 109, RevelationType = RevelationType.Makki },
            new() { Number = 11, NameArabic = "هود", NameEnglish = "Hud", AyahCount = 123, RevelationType = RevelationType.Makki },
            new() { Number = 12, NameArabic = "يوسف", NameEnglish = "Yusuf", AyahCount = 111, RevelationType = RevelationType.Makki },
            new() { Number = 13, NameArabic = "الرعد", NameEnglish = "Ar-Ra'd", AyahCount = 43, RevelationType = RevelationType.Madani },
            new() { Number = 14, NameArabic = "إبراهيم", NameEnglish = "Ibrahim", AyahCount = 52, RevelationType = RevelationType.Makki },
            new() { Number = 15, NameArabic = "الحجر", NameEnglish = "Al-Hijr", AyahCount = 99, RevelationType = RevelationType.Makki },
            new() { Number = 16, NameArabic = "النحل", NameEnglish = "An-Nahl", AyahCount = 128, RevelationType = RevelationType.Makki },
            new() { Number = 17, NameArabic = "الإسراء", NameEnglish = "Al-Isra", AyahCount = 111, RevelationType = RevelationType.Makki },
            new() { Number = 18, NameArabic = "الكهف", NameEnglish = "Al-Kahf", AyahCount = 110, RevelationType = RevelationType.Makki },
            new() { Number = 19, NameArabic = "مريم", NameEnglish = "Maryam", AyahCount = 98, RevelationType = RevelationType.Makki },
            new() { Number = 20, NameArabic = "طه", NameEnglish = "Taha", AyahCount = 135, RevelationType = RevelationType.Makki },
            new() { Number = 21, NameArabic = "الأنبياء", NameEnglish = "Al-Anbiya", AyahCount = 112, RevelationType = RevelationType.Makki },
            new() { Number = 22, NameArabic = "الحج", NameEnglish = "Al-Hajj", AyahCount = 78, RevelationType = RevelationType.Madani },
            new() { Number = 23, NameArabic = "المؤمنون", NameEnglish = "Al-Mu'minun", AyahCount = 118, RevelationType = RevelationType.Makki },
            new() { Number = 24, NameArabic = "النور", NameEnglish = "An-Nur", AyahCount = 64, RevelationType = RevelationType.Madani },
            new() { Number = 25, NameArabic = "الفرقان", NameEnglish = "Al-Furqan", AyahCount = 77, RevelationType = RevelationType.Makki },
            new() { Number = 26, NameArabic = "الشعراء", NameEnglish = "Ash-Shu'ara", AyahCount = 227, RevelationType = RevelationType.Makki },
            new() { Number = 27, NameArabic = "النمل", NameEnglish = "An-Naml", AyahCount = 93, RevelationType = RevelationType.Makki },
            new() { Number = 28, NameArabic = "القصص", NameEnglish = "Al-Qasas", AyahCount = 88, RevelationType = RevelationType.Makki },
            new() { Number = 29, NameArabic = "العنكبوت", NameEnglish = "Al-'Ankabut", AyahCount = 69, RevelationType = RevelationType.Makki },
            new() { Number = 30, NameArabic = "الروم", NameEnglish = "Ar-Rum", AyahCount = 60, RevelationType = RevelationType.Makki },
            new() { Number = 31, NameArabic = "لقمان", NameEnglish = "Luqman", AyahCount = 34, RevelationType = RevelationType.Makki },
            new() { Number = 32, NameArabic = "السجدة", NameEnglish = "As-Sajdah", AyahCount = 30, RevelationType = RevelationType.Makki },
            new() { Number = 33, NameArabic = "الأحزاب", NameEnglish = "Al-Ahzab", AyahCount = 73, RevelationType = RevelationType.Madani },
            new() { Number = 34, NameArabic = "سبأ", NameEnglish = "Saba", AyahCount = 54, RevelationType = RevelationType.Makki },
            new() { Number = 35, NameArabic = "فاطر", NameEnglish = "Fatir", AyahCount = 45, RevelationType = RevelationType.Makki },
            new() { Number = 36, NameArabic = "يس", NameEnglish = "Ya-Sin", AyahCount = 83, RevelationType = RevelationType.Makki },
            new() { Number = 37, NameArabic = "الصافات", NameEnglish = "As-Saffat", AyahCount = 182, RevelationType = RevelationType.Makki },
            new() { Number = 38, NameArabic = "ص", NameEnglish = "Sad", AyahCount = 88, RevelationType = RevelationType.Makki },
            new() { Number = 39, NameArabic = "الزمر", NameEnglish = "Az-Zumar", AyahCount = 75, RevelationType = RevelationType.Makki },
            new() { Number = 40, NameArabic = "غافر", NameEnglish = "Ghafir", AyahCount = 85, RevelationType = RevelationType.Makki },
            new() { Number = 41, NameArabic = "فصلت", NameEnglish = "Fussilat", AyahCount = 54, RevelationType = RevelationType.Makki },
            new() { Number = 42, NameArabic = "الشورى", NameEnglish = "Ash-Shura", AyahCount = 53, RevelationType = RevelationType.Makki },
            new() { Number = 43, NameArabic = "الزخرف", NameEnglish = "Az-Zukhruf", AyahCount = 89, RevelationType = RevelationType.Makki },
            new() { Number = 44, NameArabic = "الدخان", NameEnglish = "Ad-Dukhan", AyahCount = 59, RevelationType = RevelationType.Makki },
            new() { Number = 45, NameArabic = "الجاثية", NameEnglish = "Al-Jathiyah", AyahCount = 37, RevelationType = RevelationType.Makki },
            new() { Number = 46, NameArabic = "الأحقاف", NameEnglish = "Al-Ahqaf", AyahCount = 35, RevelationType = RevelationType.Makki },
            new() { Number = 47, NameArabic = "محمد", NameEnglish = "Muhammad", AyahCount = 38, RevelationType = RevelationType.Madani },
            new() { Number = 48, NameArabic = "الفتح", NameEnglish = "Al-Fath", AyahCount = 29, RevelationType = RevelationType.Madani },
            new() { Number = 49, NameArabic = "الحجرات", NameEnglish = "Al-Hujurat", AyahCount = 18, RevelationType = RevelationType.Madani },
            new() { Number = 50, NameArabic = "ق", NameEnglish = "Qaf", AyahCount = 45, RevelationType = RevelationType.Makki },
            new() { Number = 51, NameArabic = "الذاريات", NameEnglish = "Adh-Dhariyat", AyahCount = 60, RevelationType = RevelationType.Makki },
            new() { Number = 52, NameArabic = "الطور", NameEnglish = "At-Tur", AyahCount = 49, RevelationType = RevelationType.Makki },
            new() { Number = 53, NameArabic = "النجم", NameEnglish = "An-Najm", AyahCount = 62, RevelationType = RevelationType.Makki },
            new() { Number = 54, NameArabic = "القمر", NameEnglish = "Al-Qamar", AyahCount = 55, RevelationType = RevelationType.Makki },
            new() { Number = 55, NameArabic = "الرحمن", NameEnglish = "Ar-Rahman", AyahCount = 78, RevelationType = RevelationType.Madani },
            new() { Number = 56, NameArabic = "الواقعة", NameEnglish = "Al-Waqi'ah", AyahCount = 96, RevelationType = RevelationType.Makki },
            new() { Number = 57, NameArabic = "الحديد", NameEnglish = "Al-Hadid", AyahCount = 29, RevelationType = RevelationType.Madani },
            new() { Number = 58, NameArabic = "المجادلة", NameEnglish = "Al-Mujadilah", AyahCount = 22, RevelationType = RevelationType.Madani },
            new() { Number = 59, NameArabic = "الحشر", NameEnglish = "Al-Hashr", AyahCount = 24, RevelationType = RevelationType.Madani },
            new() { Number = 60, NameArabic = "الممتحنة", NameEnglish = "Al-Mumtahanah", AyahCount = 13, RevelationType = RevelationType.Madani },
            new() { Number = 61, NameArabic = "الصف", NameEnglish = "As-Saff", AyahCount = 14, RevelationType = RevelationType.Madani },
            new() { Number = 62, NameArabic = "الجمعة", NameEnglish = "Al-Jumu'ah", AyahCount = 11, RevelationType = RevelationType.Madani },
            new() { Number = 63, NameArabic = "المنافقون", NameEnglish = "Al-Munafiqun", AyahCount = 11, RevelationType = RevelationType.Madani },
            new() { Number = 64, NameArabic = "التغابن", NameEnglish = "At-Taghabun", AyahCount = 18, RevelationType = RevelationType.Madani },
            new() { Number = 65, NameArabic = "الطلاق", NameEnglish = "At-Talaq", AyahCount = 12, RevelationType = RevelationType.Madani },
            new() { Number = 66, NameArabic = "التحريم", NameEnglish = "At-Tahrim", AyahCount = 12, RevelationType = RevelationType.Madani },
            new() { Number = 67, NameArabic = "الملك", NameEnglish = "Al-Mulk", AyahCount = 30, RevelationType = RevelationType.Makki },
            new() { Number = 68, NameArabic = "القلم", NameEnglish = "Al-Qalam", AyahCount = 52, RevelationType = RevelationType.Makki },
            new() { Number = 69, NameArabic = "الحاقة", NameEnglish = "Al-Haqqah", AyahCount = 52, RevelationType = RevelationType.Makki },
            new() { Number = 70, NameArabic = "المعارج", NameEnglish = "Al-Ma'arij", AyahCount = 44, RevelationType = RevelationType.Makki },
            new() { Number = 71, NameArabic = "نوح", NameEnglish = "Nuh", AyahCount = 28, RevelationType = RevelationType.Makki },
            new() { Number = 72, NameArabic = "الجن", NameEnglish = "Al-Jinn", AyahCount = 28, RevelationType = RevelationType.Makki },
            new() { Number = 73, NameArabic = "المزمل", NameEnglish = "Al-Muzzammil", AyahCount = 20, RevelationType = RevelationType.Makki },
            new() { Number = 74, NameArabic = "المدثر", NameEnglish = "Al-Muddaththir", AyahCount = 56, RevelationType = RevelationType.Makki },
            new() { Number = 75, NameArabic = "القيامة", NameEnglish = "Al-Qiyamah", AyahCount = 40, RevelationType = RevelationType.Makki },
            new() { Number = 76, NameArabic = "الإنسان", NameEnglish = "Al-Insan", AyahCount = 31, RevelationType = RevelationType.Madani },
            new() { Number = 77, NameArabic = "المرسلات", NameEnglish = "Al-Mursalat", AyahCount = 50, RevelationType = RevelationType.Makki },
            new() { Number = 78, NameArabic = "النبأ", NameEnglish = "An-Naba", AyahCount = 40, RevelationType = RevelationType.Makki },
            new() { Number = 79, NameArabic = "النازعات", NameEnglish = "An-Nazi'at", AyahCount = 46, RevelationType = RevelationType.Makki },
            new() { Number = 80, NameArabic = "عبس", NameEnglish = "'Abasa", AyahCount = 42, RevelationType = RevelationType.Makki },
            new() { Number = 81, NameArabic = "التكوير", NameEnglish = "At-Takwir", AyahCount = 29, RevelationType = RevelationType.Makki },
            new() { Number = 82, NameArabic = "الانفطار", NameEnglish = "Al-Infitar", AyahCount = 19, RevelationType = RevelationType.Makki },
            new() { Number = 83, NameArabic = "المطففين", NameEnglish = "Al-Mutaffifin", AyahCount = 36, RevelationType = RevelationType.Makki },
            new() { Number = 84, NameArabic = "الانشقاق", NameEnglish = "Al-Inshiqaq", AyahCount = 25, RevelationType = RevelationType.Makki },
            new() { Number = 85, NameArabic = "البروج", NameEnglish = "Al-Buruj", AyahCount = 22, RevelationType = RevelationType.Makki },
            new() { Number = 86, NameArabic = "الطارق", NameEnglish = "At-Tariq", AyahCount = 17, RevelationType = RevelationType.Makki },
            new() { Number = 87, NameArabic = "الأعلى", NameEnglish = "Al-A'la", AyahCount = 19, RevelationType = RevelationType.Makki },
            new() { Number = 88, NameArabic = "الغاشية", NameEnglish = "Al-Ghashiyah", AyahCount = 26, RevelationType = RevelationType.Makki },
            new() { Number = 89, NameArabic = "الفجر", NameEnglish = "Al-Fajr", AyahCount = 30, RevelationType = RevelationType.Makki },
            new() { Number = 90, NameArabic = "البلد", NameEnglish = "Al-Balad", AyahCount = 20, RevelationType = RevelationType.Makki },
            new() { Number = 91, NameArabic = "الشمس", NameEnglish = "Ash-Shams", AyahCount = 15, RevelationType = RevelationType.Makki },
            new() { Number = 92, NameArabic = "الليل", NameEnglish = "Al-Layl", AyahCount = 21, RevelationType = RevelationType.Makki },
            new() { Number = 93, NameArabic = "الضحى", NameEnglish = "Ad-Duha", AyahCount = 11, RevelationType = RevelationType.Makki },
            new() { Number = 94, NameArabic = "الشرح", NameEnglish = "Ash-Sharh", AyahCount = 8, RevelationType = RevelationType.Makki },
            new() { Number = 95, NameArabic = "التين", NameEnglish = "At-Tin", AyahCount = 8, RevelationType = RevelationType.Makki },
            new() { Number = 96, NameArabic = "العلق", NameEnglish = "Al-'Alaq", AyahCount = 19, RevelationType = RevelationType.Makki },
            new() { Number = 97, NameArabic = "القدر", NameEnglish = "Al-Qadr", AyahCount = 5, RevelationType = RevelationType.Makki },
            new() { Number = 98, NameArabic = "البينة", NameEnglish = "Al-Bayyinah", AyahCount = 8, RevelationType = RevelationType.Madani },
            new() { Number = 99, NameArabic = "الزلزلة", NameEnglish = "Az-Zalzalah", AyahCount = 8, RevelationType = RevelationType.Madani },
            new() { Number = 100, NameArabic = "العاديات", NameEnglish = "Al-'Adiyat", AyahCount = 11, RevelationType = RevelationType.Makki },
            new() { Number = 101, NameArabic = "القارعة", NameEnglish = "Al-Qari'ah", AyahCount = 11, RevelationType = RevelationType.Makki },
            new() { Number = 102, NameArabic = "التكاثر", NameEnglish = "At-Takathur", AyahCount = 8, RevelationType = RevelationType.Makki },
            new() { Number = 103, NameArabic = "العصر", NameEnglish = "Al-'Asr", AyahCount = 3, RevelationType = RevelationType.Makki },
            new() { Number = 104, NameArabic = "الهمزة", NameEnglish = "Al-Humazah", AyahCount = 9, RevelationType = RevelationType.Makki },
            new() { Number = 105, NameArabic = "الفيل", NameEnglish = "Al-Fil", AyahCount = 5, RevelationType = RevelationType.Makki },
            new() { Number = 106, NameArabic = "قريش", NameEnglish = "Quraysh", AyahCount = 4, RevelationType = RevelationType.Makki },
            new() { Number = 107, NameArabic = "الماعون", NameEnglish = "Al-Ma'un", AyahCount = 7, RevelationType = RevelationType.Makki },
            new() { Number = 108, NameArabic = "الكوثر", NameEnglish = "Al-Kawthar", AyahCount = 3, RevelationType = RevelationType.Makki },
            new() { Number = 109, NameArabic = "الكافرون", NameEnglish = "Al-Kafirun", AyahCount = 6, RevelationType = RevelationType.Makki },
            new() { Number = 110, NameArabic = "النصر", NameEnglish = "An-Nasr", AyahCount = 3, RevelationType = RevelationType.Madani },
            new() { Number = 111, NameArabic = "المسد", NameEnglish = "Al-Masad", AyahCount = 5, RevelationType = RevelationType.Makki },
            new() { Number = 112, NameArabic = "الإخلاص", NameEnglish = "Al-Ikhlas", AyahCount = 4, RevelationType = RevelationType.Makki },
            new() { Number = 113, NameArabic = "الفلق", NameEnglish = "Al-Falaq", AyahCount = 5, RevelationType = RevelationType.Makki },
            new() { Number = 114, NameArabic = "الناس", NameEnglish = "An-Nas", AyahCount = 6, RevelationType = RevelationType.Makki }
        };
    }

    /// <summary>
    /// Hash password using the same algorithm as PasswordHasher in Infrastructure.
    /// PBKDF2 with SHA256, 100k iterations, 16-byte salt, 32-byte key.
    /// </summary>
    private static string HashPassword(string password)
    {
        const int saltSize = 16;
        const int keySize = 32;
        const int iterations = 100000;

        var salt = RandomNumberGenerator.GetBytes(saltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, iterations,
            HashAlgorithmName.SHA256, keySize);

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}
