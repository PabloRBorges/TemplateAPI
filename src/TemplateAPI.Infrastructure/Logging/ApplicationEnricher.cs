using Serilog.Core;
using Serilog.Events;

namespace TemplateAPI.Infrastructure.Logging;

public class ApplicationEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        // Adiciona informações da aplicação
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Application", "TemplateAPI"));
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Version", "1.0.0"));
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Environment", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"));
        
        // Adiciona informações do servidor
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ServerName", Environment.MachineName));
        
        // Adiciona timestamp em formato ISO
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")));
        
        // Adiciona informações do usuário se disponível
        if (logEvent.Properties.TryGetValue("UserId", out var userId))
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("User", userId));
        }
        
        // Adiciona informações da requisição se disponível
        if (logEvent.Properties.TryGetValue("RequestPath", out var requestPath))
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Endpoint", requestPath));
        }
        
        if (logEvent.Properties.TryGetValue("RequestMethod", out var requestMethod))
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("HttpMethod", requestMethod));
        }
    }
}
