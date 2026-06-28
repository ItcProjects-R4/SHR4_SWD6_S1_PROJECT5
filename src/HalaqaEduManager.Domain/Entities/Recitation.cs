using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Recitation : AuditableEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = default!;

    public Guid SurahId { get; set; }
    public Surah Surah { get; set; } = default!;

    public Guid EndingSurahId { get; set; }
    public Surah EndingSurah { get; set; } = default!;

    public Guid? HalaqaId { get; set; }
    public Halaqa? Halaqa { get; set; }

    public DateTime RecitationDate { get; set; }

    public RecitationType Type { get; set; }

    public int StartingAyah { get; set; }
    public int EndingAyah { get; set; }

    public decimal Grade { get; set; }

    public string? Notes { get; set; }


}
