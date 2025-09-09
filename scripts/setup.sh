#!/bin/bash

# Script de configuração inicial para Template API
# Execute este script no terminal

echo "🚀 Configurando Template API..."

# Verificar se o .NET 8 SDK está instalado
echo "Verificando .NET 8 SDK..."
if command -v dotnet &> /dev/null; then
    DOTNET_VERSION=$(dotnet --version)
    if [[ $DOTNET_VERSION == 8.* ]]; then
        echo "✅ .NET 8 SDK encontrado: $DOTNET_VERSION"
    else
        echo "❌ .NET 8 SDK não encontrado. Instale o .NET 8 SDK primeiro."
        exit 1
    fi
else
    echo "❌ .NET SDK não encontrado. Instale o .NET 8 SDK primeiro."
    exit 1
fi

# Verificar se o Docker está instalado
echo "Verificando Docker..."
if command -v docker &> /dev/null; then
    DOCKER_VERSION=$(docker --version)
    echo "✅ Docker encontrado: $DOCKER_VERSION"
else
    echo "❌ Docker não encontrado. Instale o Docker primeiro."
    exit 1
fi

# Restaurar dependências
echo "Restaurando dependências..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "❌ Erro ao restaurar dependências"
    exit 1
fi
echo "✅ Dependências restauradas"

# Executar testes
echo "Executando testes..."
dotnet test
if [ $? -ne 0 ]; then
    echo "❌ Alguns testes falharam"
    exit 1
fi
echo "✅ Todos os testes passaram"

# Iniciar serviços de infraestrutura
echo "Iniciando serviços de infraestrutura..."
docker-compose -f docker-compose.dev.yml up -d
if [ $? -ne 0 ]; then
    echo "❌ Erro ao iniciar serviços Docker"
    exit 1
fi
echo "✅ Serviços iniciados"

# Aguardar SQL Server estar pronto
echo "Aguardando SQL Server estar pronto..."
sleep 30

# Executar migrações
echo "Executando migrações..."
dotnet ef database update --project src/TemplateAPI
if [ $? -ne 0 ]; then
    echo "❌ Erro ao executar migrações"
    exit 1
fi
echo "✅ Migrações executadas"

echo "🎉 Configuração concluída com sucesso!"
echo ""
echo "Para executar a aplicação:"
echo "  dotnet run --project src/TemplateAPI"
echo ""
echo "Para acessar a documentação:"
echo "  http://localhost:5000"
echo ""
echo "Para acessar o RabbitMQ Management:"
echo "  http://localhost:15672 (guest/guest)"
echo ""
echo "Para parar os serviços Docker:"
echo "  docker-compose -f docker-compose.dev.yml down"
