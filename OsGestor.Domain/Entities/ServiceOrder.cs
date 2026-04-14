namespace OsGestor.Domain.Entities;

public enum OrderStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled
}

public class ServiceOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public int Number { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Diagnosis { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Open;
    public decimal? QuotedAmount { get; set; }
    public decimal? FinalAmount { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}
