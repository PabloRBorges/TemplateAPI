# Use a imagem base do .NET 8
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use a imagem do SDK para build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copie os arquivos de projeto
COPY ["src/TemplateAPI/TemplateAPI.csproj", "src/TemplateAPI/"]
COPY ["src/TemplateAPI.Domain/TemplateAPI.Domain.csproj", "src/TemplateAPI.Domain/"]
COPY ["src/TemplateAPI.Infrastructure/TemplateAPI.Infrastructure.csproj", "src/TemplateAPI.Infrastructure/"]
COPY ["src/TemplateAPI.Application/TemplateAPI.Application.csproj", "src/TemplateAPI.Application/"]

# Restaure as dependências
RUN dotnet restore "src/TemplateAPI/TemplateAPI.csproj"

# Copie todo o código fonte
COPY . .

# Build da aplicação
WORKDIR "/src/src/TemplateAPI"
RUN dotnet build "TemplateAPI.csproj" -c Release -o /app/build

# Publish da aplicação
FROM build AS publish
RUN dotnet publish "TemplateAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Imagem final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Crie o diretório de logs
RUN mkdir -p /app/logs

ENTRYPOINT ["dotnet", "TemplateAPI.dll"]
