namespace EFPlayground.Models;

public class Task
{
    public long Id { get; init; }

    public string? TaskReferenceNo { get; init; }

    public string TaskName { get; init; } = null!;
    
    public string Name => TaskName;

    public string? TaskDescription { get; init; }

    public long? ServiceId { get; init; }

    public DateOnly? PublishDate { get; init; }

    public int? RequirementId { get; init; }

    public int WorkflowStateId { get; init; }

    public bool? IsDeleted { get; init; }

    public string? PublishComment { get; init; }

    public string? ArchiveComment { get; init; }

    public string CreatedBy { get; init; } = null!;

    public DateTime DateCreated { get; init; }

    public string UpdatedBy { get; init; } = null!;

    public DateTime DateUpdated { get; init; }

    public virtual Service? Service { get; init; }
}