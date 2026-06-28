using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Surah : BaseEntity
{
    public int Number { get; set; }

    public string NameArabic { get; set; } = default!;
    public string? NameEnglish { get; set; }

    public int AyahCount { get; set; }

    public RevelationType RevelationType { get; set; }

    public ICollection<Recitation> Recitations { get; set; } = new List<Recitation>();
    public ICollection<Preparation> Preparations { get; set; } = new List<Preparation>();
}