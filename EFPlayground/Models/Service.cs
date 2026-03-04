namespace EFPlayground.Models;

public class Service
{
    public long Id { get; init; }

    public string? ServiceReferenceNo { get; init; }

    public string ServiceName { get; init; } = null!;

    public string? Acronym { get; init; }

    public string? ServiceDescription { get; init; }

    public string? DigitalServiceLink { get; init; }

    public int? GroupId { get; init; }

    public int? DirectorateId { get; init; }

    public string? DeputyDirector { get; init; }

    public string? TeamInboxEmail { get; init; }

    public string? ServiceOwnerNames { get; init; }

    public int ServiceStatusId { get; init; }

    public DateOnly? DueToDecommissionDate { get; init; }

    public bool? IsExactDecommissionDate { get; init; }

    public string CreatedBy { get; init; } = null!;

    public DateTime DateCreated { get; init; }

    public string UpdatedBy { get; init; } = null!;

    public DateTime DateUpdated { get; init; }

    public bool? IsDeleted { get; init; }

    public int? SupportLevelId { get; init; }

    public virtual ICollection<Task> Tasks { get; init; } = [];
    
    public virtual ICollection<DelegatedContact> DelegatedContacts { get; init; } = [];
}