using TemplateAPI.Domain.Common;

namespace TemplateAPI.Infrastructure.Messaging;

public class ProductCreatedEvent : IDomainEvent
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime OccurredOn { get; set; }

    public ProductCreatedEvent()
    {
        OccurredOn = DateTime.UtcNow;
    }
}
