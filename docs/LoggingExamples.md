# Exemplos de Uso do Sistema de Logging

## 1. Logging Básico

```csharp
public class ExampleService
{
    private readonly IStructuredLogger<ExampleService> _logger;

    public ExampleService(IStructuredLogger<ExampleService> logger)
    {
        _logger = logger;
    }

    public async Task ProcessDataAsync(string data)
    {
        _logger.LogInformation("Processing data: {Data}", data);
        
        try
        {
            // Processamento aqui
            await SomeOperationAsync(data);
            
            _logger.LogInformation("Data processed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing data: {Data}", data);
            throw;
        }
    }
}
```

## 2. Logging com Propriedades Estruturadas

```csharp
public async Task CreateUserAsync(CreateUserRequest request)
{
    _logger.LogInformationWithProperties("Creating user", new
    {
        Email = request.Email,
        FirstName = request.FirstName,
        LastName = request.LastName,
        RequestId = HttpContext.Items["CorrelationId"]
    });

    try
    {
        var user = new User(request.Email, request.FirstName, request.LastName);
        await _userRepository.AddAsync(user);

        _logger.LogInformationWithProperties("User created successfully", new
        {
            UserId = user.Id,
            Email = user.Email,
            RequestId = HttpContext.Items["CorrelationId"]
        });
    }
    catch (Exception ex)
    {
        _logger.LogErrorWithProperties(ex, "Failed to create user", new
        {
            Email = request.Email,
            RequestId = HttpContext.Items["CorrelationId"]
        });
        throw;
        }
    }
}
```

## 3. Logging de Performance

```csharp
public async Task<IActionResult> GetProductsAsync()
{
    var stopwatch = Stopwatch.StartNew();
    
    _logger.LogInformationWithProperties("Starting products retrieval", new
    {
        RequestId = HttpContext.Items["CorrelationId"],
        UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
    });

    try
    {
        var products = await _productService.GetAllAsync();
        
        stopwatch.Stop();
        
        _logger.LogInformationWithProperties("Products retrieved successfully", new
        {
            Count = products.Count(),
            Duration = stopwatch.ElapsedMilliseconds,
            RequestId = HttpContext.Items["CorrelationId"]
        });

        return Ok(products);
    }
    catch (Exception ex)
    {
        stopwatch.Stop();
        
        _logger.LogErrorWithProperties(ex, "Failed to retrieve products", new
        {
            Duration = stopwatch.ElapsedMilliseconds,
            RequestId = HttpContext.Items["CorrelationId"]
        });
        
        return StatusCode(500, "Internal server error");
    }
}
```

## 4. Logging de Validação

```csharp
public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    private readonly IStructuredLogger<CreateProductCommandValidator> _logger;

    public CreateProductCommandValidator(IStructuredLogger<CreateProductCommandValidator> logger)
    {
        _logger = logger;

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nome é obrigatório")
            .Must(BeUniqueName)
            .WithMessage("Nome já existe");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Preço deve ser maior que zero");
    }

    private bool BeUniqueName(string name)
    {
        var isUnique = !_productRepository.ExistsAsync(p => p.Name == name).Result;
        
        if (!isUnique)
        {
            _logger.LogWarningWithProperties("Product name already exists", new { Name = name });
        }
        
        return isUnique;
    }
}
```

## 5. Logging de Integração Externa

```csharp
public class ExternalApiService
{
    private readonly IStructuredLogger<ExternalApiService> _logger;
    private readonly HttpClient _httpClient;

    public async Task<ApiResponse> CallExternalApiAsync(string endpoint, object data)
    {
        _logger.LogInformationWithProperties("Calling external API", new
        {
            Endpoint = endpoint,
            Data = JsonSerializer.Serialize(data),
            RequestId = HttpContext.Items["CorrelationId"]
        });

        try
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            
            _logger.LogInformationWithProperties("External API call successful", new
            {
                Endpoint = endpoint,
                StatusCode = response.StatusCode,
                RequestId = HttpContext.Items["CorrelationId"]
            });

            return await response.Content.ReadFromJsonAsync<ApiResponse>();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogErrorWithProperties(ex, "External API call failed", new
            {
                Endpoint = endpoint,
                RequestId = HttpContext.Items["CorrelationId"]
            });
            throw;
        }
    }
}
```

## 6. Configuração de Logs por Ambiente

### Development
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug"
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"
        }
      }
    ]
  }
}
```

### Production
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    },
    "WriteTo": [
      {
        "Name": "Elasticsearch",
        "Args": {
          "nodeUris": "http://elasticsearch:9200",
          "indexFormat": "templateapi-logs-{0:yyyy.MM.dd}"
        }
      }
    ]
  }
}
```

## 7. Consultas no Kibana

### Buscar logs por Correlation ID
```
CorrelationId:"12345678-1234-1234-1234-123456789012"
```

### Buscar logs de erro
```
level:Error
```

### Buscar logs de uma operação específica
```
message:"Creating user" AND level:Information
```

### Buscar logs por usuário
```
User:"user@example.com"
```

### Buscar logs por endpoint
```
RequestPath:"/api/products" AND RequestMethod:"GET"
```

## 8. Dashboards no Kibana

O template inclui dashboards pré-configurados para:
- Logs por nível
- Logs por endpoint
- Logs por usuário
- Performance de requisições
- Erros e exceções
- Logs por ambiente

## 9. Alertas e Monitoramento

Configure alertas no Kibana para:
- Taxa de erro > 5%
- Tempo de resposta > 2 segundos
- Falhas de autenticação
- Erros de banco de dados
- Falhas de integração externa
