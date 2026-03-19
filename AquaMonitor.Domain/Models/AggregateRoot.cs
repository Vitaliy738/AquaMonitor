namespace AquaMonitor.Domain.Models;

public abstract class AggregateRoot<TId> : Entity<TId>
    where TId : notnull
{
    public bool IsActive { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }
    
    protected AggregateRoot(TId id) : base(id) 
    {
        IsActive = true;
    }
    
#pragma warning disable CS8618
    protected AggregateRoot()
    {
        IsActive = true;
    }
#pragma warning restore CS8618
    
    public virtual void Deactivate()
    {
        if (!IsActive) return;

        IsActive = false;
        DeactivatedAt = DateTime.UtcNow;
    }

    public virtual void Activate()
    {
        if (IsActive) return;
        
        IsActive = true;
        DeactivatedAt = null;
    }
}