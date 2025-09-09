using Serilog.Events;

namespace TemplateAPI.Infrastructure.Logging;

public static class ElasticsearchFailureCallback
{
    public static void Callback(LogEvent logEvent, Exception exception)
    {
        // Log da falha no console
        Console.WriteLine($"Failed to write log to Elasticsearch: {exception.Message}");
        Console.WriteLine($"Log Event: {logEvent.RenderMessage()}");
        
        // Aqui você pode implementar fallback strategies como:
        // - Escrever em arquivo local
        // - Enviar para outro sistema de logging
        // - Notificar equipe de monitoramento
    }
}
