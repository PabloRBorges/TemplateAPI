using MassTransit;
using TemplateAPI.Infrastructure.Messaging;

namespace TemplateAPI.Infrastructure.Messaging;

public class ProductCreatedConsumer : IConsumer<ProductCreatedEvent>
{
    private readonly ILogger<ProductCreatedConsumer> _logger;

    public ProductCreatedConsumer(ILogger<ProductCreatedConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProductCreatedEvent> context)
    {
        var message = context.Message;
        
        _logger.LogInformation("Produto criado: {ProductId} - {Name} - {Category} - {Price:C}", 
            message.ProductId, message.Name, message.Category, message.Price);

        // Aqui você pode implementar lógica adicional como:
        // - Enviar email de notificação
        // - Atualizar cache
        // - Integrar com sistemas externos
        // - etc.

        await Task.CompletedTask;
    }
}
