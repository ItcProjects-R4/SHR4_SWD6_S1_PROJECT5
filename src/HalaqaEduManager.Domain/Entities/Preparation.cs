using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Preparation : AuditableEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }

    public Guid SurahId { get; set; }
    public Surah Surah { get; set; } = default!;

    public Guid? HalaqaId { get; set; }
    public Halaqa? Halaqa { get; set; }

    public DateTime PreparationDate { get; set; }
    public DateTime? DueDate { get; set; }

    public PreparationType Type { get; set; }
    public PreparationStatus Status { get; set; }

    public int StartingAyah { get; set; }
    public int EndingAyah { get; set; }

    public string? Notes { get; set; }

    
}