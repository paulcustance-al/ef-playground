namespace EFPlayground.Models;

public class DelegatedContact
{
    public int Id { get; init; }

    public long ServiceId { get; init; }

    public string? ContactName { get; init; }

    public string? ContactEmail { get; init; }

    public virtual Service Service { get; init; } = null!;
}