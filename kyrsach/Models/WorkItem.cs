namespace Kyrsach.Models;

/// <summary>Base class for entities that have an identifier and creation date.</summary>
public abstract class WorkItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public virtual string GetStatusLabel() => "Без статуса";
}
