using TemplateAPI.Application.Common.Interfaces;

namespace TemplateAPI.Infrastructure.Logging;

public class StructuredLogger<T> : IStructuredLogger<T>
{
    private readonly ILogger<T> _logger;

    public StructuredLogger(ILogger<T> logger)
    {
        _logger = logger;
    }

    public void LogInformation(string message, params object[] args)
    {
        _logger.LogInformation(message, args);
    }

    public void LogWarning(string message, params object[] args)
    {
        _logger.LogWarning(message, args);
    }

    public void LogError(Exception exception, string message, params object[] args)
    {
        _logger.LogError(exception, message, args);
    }

    public void LogError(string message, params object[] args)
    {
        _logger.LogError(message, args);
    }

    public void LogDebug(string message, params object[] args)
    {
        _logger.LogDebug(message, args);
    }

    public void LogTrace(string message, params object[] args)
    {
        _logger.LogTrace(message, args);
    }

    public void LogInformationWithProperties(string message, object properties, params object[] args)
    {
        using (Serilog.Context.LogContext.PushProperty("Properties", properties, true))
        {
            _logger.LogInformation(message, args);
        }
    }

    public void LogWarningWithProperties(string message, object properties, params object[] args)
    {
        using (Serilog.Context.LogContext.PushProperty("Properties", properties, true))
        {
            _logger.LogWarning(message, args);
        }
    }

    public void LogErrorWithProperties(Exception exception, string message, object properties, params object[] args)
    {
        using (Serilog.Context.LogContext.PushProperty("Properties", properties, true))
        {
            _logger.LogError(exception, message, args);
        }
    }

    public void LogErrorWithProperties(string message, object properties, params object[] args)
    {
        using (Serilog.Context.LogContext.PushProperty("Properties", properties, true))
        {
            _logger.LogError(message, args);
        }
    }
}
