using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;

namespace TemplateAPI.HealthChecks;

public class LoggingHealthCheck : IHealthCheck
{
    private readonly ILogger<LoggingHealthCheck> _logger;

    public LoggingHealthCheck(ILogger<LoggingHealthCheck> logger)
    {
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            // Testa se o Serilog está funcionando
            _logger.LogInformation("Health check test log message");
            
            // Verifica se o diretório de logs existe e é gravável
            var logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "logs");
            if (!Directory.Exists(logsDirectory))
            {
                Directory.CreateDirectory(logsDirectory);
            }

            // Testa se consegue escrever um arquivo de teste
            var testFile = Path.Combine(logsDirectory, "health-check-test.txt");
            await File.WriteAllTextAsync(testFile, $"Health check test at {DateTime.UtcNow:O}", cancellationToken);
            
            // Remove o arquivo de teste
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
            }

            return HealthCheckResult.Healthy("Logging system is working correctly");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Logging system is not working correctly", ex);
        }
    }
}
