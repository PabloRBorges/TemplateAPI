using Microsoft.Extensions.Logging;

namespace TemplateAPI.Application.Common.Interfaces;

public interface IStructuredLogger<T>
{
    void LogInformation(string message, params object[] args);
    void LogWarning(string message, params object[] args);
    void LogError(Exception exception, string message, params object[] args);
    void LogError(string message, params object[] args);
    void LogDebug(string message, params object[] args);
    void LogTrace(string message, params object[] args);
    
    // Métodos para logging estruturado com propriedades customizadas
    void LogInformationWithProperties(string message, object properties, params object[] args);
    void LogWarningWithProperties(string message, object properties, params object[] args);
    void LogErrorWithProperties(Exception exception, string message, object properties, params object[] args);
    void LogErrorWithProperties(string message, object properties, params object[] args);
}
