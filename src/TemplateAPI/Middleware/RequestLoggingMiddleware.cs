using System.Diagnostics;
using System.Text;

namespace TemplateAPI.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
        
        // Log da requisição recebida
        _logger.LogInformation(
            "Incoming request {Method} {Path} from {RemoteIpAddress} with CorrelationId {CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            context.Connection.RemoteIpAddress?.ToString(),
            correlationId
        );

        // Captura o body da requisição se for POST/PUT/PATCH
        string? requestBody = null;
        if (ShouldLogRequestBody(context.Request.Method))
        {
            requestBody = await ReadRequestBodyAsync(context.Request);
        }

        // Captura o response body
        var originalResponseBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unhandled exception in request {Method} {Path} with CorrelationId {CorrelationId}",
                context.Request.Method,
                context.Request.Path,
                correlationId);
            throw;
        }
        finally
        {
            stopwatch.Stop();
            
            // Lê o response body
            var responseBody = await ReadResponseBodyAsync(responseBodyStream);
            
            // Restaura o response body original
            await responseBodyStream.CopyToAsync(originalResponseBodyStream);
            context.Response.Body = originalResponseBodyStream;

            // Log estruturado da resposta
            _logger.LogInformation(
                "Request completed {Method} {Path} with status {StatusCode} in {ElapsedMilliseconds}ms. " +
                "RequestBody: {RequestBody}, ResponseBody: {ResponseBody}, CorrelationId: {CorrelationId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                requestBody ?? "N/A",
                responseBody ?? "N/A",
                correlationId
            );
        }
    }

    private static bool ShouldLogRequestBody(string method)
    {
        return method is "POST" or "PUT" or "PATCH";
    }

    private static async Task<string?> ReadRequestBodyAsync(HttpRequest request)
    {
        try
        {
            request.EnableBuffering();
            request.Body.Position = 0;
            
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
            
            return string.IsNullOrEmpty(body) ? null : body;
        }
        catch
        {
            return null;
        }
    }

    private static async Task<string?> ReadResponseBodyAsync(Stream responseBodyStream)
    {
        try
        {
            responseBodyStream.Position = 0;
            using var reader = new StreamReader(responseBodyStream, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            responseBodyStream.Position = 0;
            
            return string.IsNullOrEmpty(body) ? null : body;
        }
        catch
        {
            return null;
        }
    }
}
