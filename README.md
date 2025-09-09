# Template API - C# .NET 8

Este é um template completo de API em C# seguindo as melhores práticas de desenvolvimento, incluindo DDD, SOLID, Identity, JWT, CQRS, MassTransit e muito mais.

## 🚀 Características

- **.NET 8** - Framework mais recente
- **DDD (Domain-Driven Design)** - Arquitetura orientada ao domínio
- **SOLID** - Princípios de design de software
- **Identity & JWT** - Autenticação e autorização
- **CQRS** - Command Query Responsibility Segregation
- **MassTransit** - Mensageria com RabbitMQ
- **Entity Framework Core** - ORM para acesso a dados
- **Repository Pattern** - Padrão de repositório
- **Testes Unitários e de Integração** - Cobertura completa de testes
- **Docker & Docker Compose** - Containerização
- **Swagger** - Documentação da API
- **CI/CD** - Pipeline automatizado com GitHub Actions
- **Serilog** - Logging estruturado com ELK Stack

## 🔄 Template Reutilizável

Este template foi projetado para ser reutilizável, permitindo que você crie novos projetos com nomes personalizados sem precisar alterar manualmente todos os arquivos.

### 🛠️ Scripts de Geração Automática

O template inclui scripts que automatizam a criação de novos projetos:

#### **Windows (PowerShell)**
```powershell
# Gerar um novo projeto chamado "MinhaAPI"
.\scripts\generate-project.ps1 -ProjectName "MinhaAPI"

# Gerar em um diretório específico
.\scripts\generate-project.ps1 -ProjectName "MinhaAPI" -OutputPath "C:\MeusProjetos"
```

#### **Linux/macOS (Bash)**
```bash
# Tornar o script executável
chmod +x scripts/generate-project.sh

# Gerar um novo projeto chamado "MinhaAPI"
./scripts/generate-project.sh MinhaAPI

# Gerar em um diretório específico
./scripts/generate-project.sh MinhaAPI /caminho/para/projetos
```

### ✨ O que os Scripts Fazem

1. **📋 Validação**: Verifica se o nome do projeto é válido
2. **📁 Cópia**: Copia todos os arquivos do template
3. **🔄 Substituição**: Substitui "TemplateAPI" pelo nome do novo projeto em todos os arquivos
4. **📝 Renomeação**: Renomeia arquivos e diretórios automaticamente
5. **✅ Configuração**: Atualiza configurações específicas (Docker, README, etc.)

### 📊 Exemplo de Uso

```bash
# Gerar projeto "ECommerceAPI"
.\scripts\generate-project.ps1 -ProjectName "ECommerceAPI"

# Resultado:
# - ECommerceAPI/
#   - src/
#     - ECommerceAPI/
#     - ECommerceAPI.Domain/
#     - ECommerceAPI.Application/
#     - ECommerceAPI.Infrastructure/
#   - tests/
#     - ECommerceAPI.Tests/
#     - ECommerceAPI.IntegrationTests/
#   - ECommerceAPI.sln
#   - docker-compose.yml (com ecommerceapi)
#   - README.md (atualizado)
```

### 🔧 Solução Manual (Alternativa)

Se preferir fazer manualmente:

1. **Copie o template:**
   ```bash
   cp -r TemplateAPI MeuNovoProjeto
   cd MeuNovoProjeto
   ```

2. **Use find/replace em todos os arquivos:**
   ```bash
   # Linux/macOS
   find . -type f -name "*.cs" -o -name "*.csproj" -o -name "*.sln" -o -name "*.json" | xargs sed -i 's/TemplateAPI/MeuNovoProjeto/g'
   find . -type f -name "*.cs" -o -name "*.csproj" -o -name "*.sln" -o -name "*.json" | xargs sed -i 's/templateapi/meunovoprojeto/g'
   ```

3. **Renomeie os arquivos:**
   ```bash
   # Renomear arquivos .csproj
   find . -name "TemplateAPI*.csproj" -exec rename 's/TemplateAPI/MeuNovoProjeto/' {} \;
   
   # Renomear diretórios
   find . -type d -name "TemplateAPI*" -exec rename 's/TemplateAPI/MeuNovoProjeto/' {} \;
   
   # Renomear .sln
   mv TemplateAPI.sln MeuNovoProjeto.sln
   ```

### 🎯 Vantagens da Solução Automática

✅ **Rápida**: Cria um novo projeto em segundos  
✅ **Consistente**: Substitui todos os nomes corretamente  
✅ **Segura**: Valida o nome do projeto  
✅ **Flexível**: Permite escolher o diretório de destino  
✅ **Completa**: Renomeia arquivos, diretórios e conteúdo  


## 📁 Estrutura do Projeto

```
TemplateAPI/
├── src/
│   ├── TemplateAPI/                 # API Principal
│   ├── TemplateAPI.Domain/          # Camada de Domínio (DDD)
│   ├── TemplateAPI.Application/     # Camada de Aplicação (CQRS)
│   └── TemplateAPI.Infrastructure/  # Camada de Infraestrutura
├── tests/
│   ├── TemplateAPI.Tests/           # Testes Unitários
│   └── TemplateAPI.IntegrationTests/ # Testes de Integração
├── .github/workflows/               # CI/CD Pipeline
├── docker-compose.yml              # Orquestração de containers
└── Dockerfile                      # Imagem Docker
```

## 🛠️ Tecnologias Utilizadas

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core 8**
- **SQL Server**
- **RabbitMQ**
- **MassTransit**
- **MediatR**
- **FluentValidation**
- **Serilog**
- **Elasticsearch**
- **Kibana**
- **Logstash**
- **xUnit**
- **FluentAssertions**
- **Moq**
- **Docker**
- **GitHub Actions**

## 🚀 Como Executar

### Pré-requisitos

- .NET 8 SDK
- SQL Server (ou usar Docker)
- RabbitMQ (ou usar Docker)

### Usando Docker Compose (Recomendado)

```bash
# Clone o repositório
git clone <repository-url>
cd TemplateAPI

# Execute com Docker Compose
docker-compose up -d

# A API estará disponível em:
# HTTP: http://localhost:5000
# HTTPS: https://localhost:5001
# Swagger: http://localhost:5000
# RabbitMQ Management: http://localhost:15672 (guest/guest)
# Kibana: http://localhost:5601
# Elasticsearch: http://localhost:9200
# Health Checks: http://localhost:5000/health
# Health Checks UI: http://localhost:5000/health-ui
```

### Executando Localmente

```bash
# Restaure as dependências
dotnet restore

# Execute as migrações
dotnet ef database update --project src/TemplateAPI

# Execute a aplicação
dotnet run --project src/TemplateAPI
```

## 📚 Documentação da API

Acesse o Swagger UI em `http://localhost:5000` para visualizar e testar a API.

## 📊 Sistema de Logging

O template inclui um sistema completo de logging estruturado com Serilog e ELK Stack:

### Características do Logging

- **Logging Estruturado**: Todos os logs são estruturados em JSON para facilitar análise
- **Correlation ID**: Cada requisição recebe um ID único para rastreamento
- **Múltiplos Sinks**: Console, arquivo e Elasticsearch
- **Enrichers**: Informações adicionais como máquina, thread, processo, etc.
- **Health Checks**: Monitoramento da saúde do sistema de logging

### Visualização dos Logs

- **Kibana**: `http://localhost:5601` - Interface para visualização e análise dos logs
- **Elasticsearch**: `http://localhost:9200` - API para consulta direta dos logs
- **Health Checks**: `http://localhost:5000/health` - Status dos serviços
- **Health Checks UI**: `http://localhost:5000/health-ui` - Interface visual dos health checks

### Estrutura dos Logs

Os logs incluem as seguintes propriedades estruturadas:
- `@timestamp`: Data e hora do evento
- `level`: Nível do log (Information, Warning, Error, etc.)
- `message`: Mensagem do log
- `CorrelationId`: ID único da requisição
- `Application`: Nome da aplicação
- `Environment`: Ambiente (Development, Production, etc.)
- `ServerName`: Nome do servidor
- `User`: ID do usuário (quando disponível)
- `RequestPath`: Caminho da requisição
- `RequestMethod`: Método HTTP

### Endpoints Principais

- `POST /api/auth/register` - Registrar usuário
- `POST /api/auth/login` - Login do usuário
- `GET /api/products` - Listar produtos (com paginação)
- `GET /api/products/{id}` - Obter produto por ID
- `POST /api/products` - Criar produto
- `PUT /api/products/{id}` - Atualizar produto
- `DELETE /api/products/{id}` - Remover produto

## 🧪 Testes

```bash
# Executar todos os testes
dotnet test

# Executar apenas testes unitários
dotnet test tests/TemplateAPI.Tests/

# Executar apenas testes de integração
dotnet test tests/TemplateAPI.IntegrationTests/

# Executar com cobertura de código
dotnet test --collect:"XPlat Code Coverage"
```

## 🐳 Docker

### Build da Imagem

```bash
docker build -t templateapi .
```

### Executar Container

```bash
docker run -p 5000:80 templateapi
```

## 🔧 Configuração

### Variáveis de Ambiente

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TemplateAPI;Trusted_Connection=true;TrustServerCertificate=true;",
    "RabbitMQ": "amqp://guest:guest@localhost:5672"
  },
  "JwtSettings": {
    "SecretKey": "sua-chave-secreta-aqui",
    "Issuer": "TemplateAPI",
    "Audience": "TemplateAPI_Users",
    "ExpiryInMinutes": 60
  }
}
```

## 🚀 CI/CD

O projeto inclui um pipeline completo de CI/CD configurado para GitHub Actions:

- **Testes Automáticos** - Executa testes unitários e de integração
- **Build Docker** - Constrói e publica imagem Docker
- **Deploy** - Deploy automático para produção (configurável)

## 📝 Padrões Implementados

### DDD (Domain-Driven Design)
- Entidades de domínio
- Agregados
- Repositórios
- Eventos de domínio

### SOLID
- **S** - Single Responsibility Principle
- **O** - Open/Closed Principle
- **L** - Liskov Substitution Principle
- **I** - Interface Segregation Principle
- **D** - Dependency Inversion Principle

### CQRS
- Commands para operações de escrita
- Queries para operações de leitura
- Handlers separados para cada comando/query

### Repository Pattern
- Abstração do acesso a dados
- Implementação específica por entidade
- Unit of Work para transações

## 🤝 Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 📞 Suporte

Para dúvidas ou suporte, abra uma issue no repositório.
