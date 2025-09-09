# Script PowerShell para gerar um novo projeto a partir do template
param(
    [Parameter(Mandatory=$true, Position=0)]
    [string]$ProjectName,
    
    [Parameter(Position=1)]
    [string]$OutputPath = "."
)

# Verificar se o nome do projeto foi fornecido
if ([string]::IsNullOrEmpty($ProjectName)) {
    Write-Host "❌ Uso: .\setup.ps1 <NomeDoProjeto> [CaminhoDestino]" -ForegroundColor Red
    exit 1
}

$ProjectPath = Join-Path $OutputPath $ProjectName
$ProjectNameLower = $ProjectName.ToLower()

Write-Host "🚀 Gerando novo projeto: $ProjectName" -ForegroundColor Green

# Verificar se o nome do projeto é válido
if ($ProjectName -notmatch '^[a-zA-Z][a-zA-Z0-9]*$') {
    Write-Host "❌ Nome do projeto inválido. Use apenas letras e números, começando com letra." -ForegroundColor Red
    exit 1
}

# Verificar se o diretório já existe
if (Test-Path $ProjectPath) {
    Write-Host "❌ Diretório $ProjectPath já existe." -ForegroundColor Red
    exit 1
}

Write-Host "📁 Criando estrutura do projeto..." -ForegroundColor Yellow
New-Item -ItemType Directory -Path $ProjectPath -Force | Out-Null

Write-Host "📋 Copiando arquivos do template..." -ForegroundColor Yellow
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$TemplateDir = Split-Path -Parent $ScriptDir

# Diretórios e arquivos a serem excluídos
$ExcludeDirectories = @('bin', 'obj', 'logs', '.git', 'node_modules', '.vs')

# Copiar arquivos excluindo diretórios desnecessários
Get-ChildItem -Path $TemplateDir -Recurse | Where-Object {
    $relativePath = $_.FullName.Substring($TemplateDir.Length + 1)
    $shouldExclude = $false
    
    foreach ($exclude in $ExcludeDirectories) {
        if ($relativePath -like "*$exclude*") {
            $shouldExclude = $true
            break
        }
    }
    
    -not $shouldExclude
} | ForEach-Object {
    $destinationPath = $_.FullName.Replace($TemplateDir, $ProjectPath)
    
    if ($_.PSIsContainer) {
        if (-not (Test-Path $destinationPath)) {
            New-Item -ItemType Directory -Path $destinationPath -Force | Out-Null
        }
    } else {
        $destinationDir = Split-Path -Parent $destinationPath
        if (-not (Test-Path $destinationDir)) {
            New-Item -ItemType Directory -Path $destinationDir -Force | Out-Null
        }
        Copy-Item -Path $_.FullName -Destination $destinationPath -Force
    }
}

Write-Host "🔄 Substituindo nomes nos arquivos..." -ForegroundColor Yellow

# Função para substituir texto em arquivos
function Update-TextInFiles {
    param(
        [string]$SearchText,
        [string]$ReplaceText,
        [string]$Path
    )
    
    $Extensions = @('*.cs', '*.csproj', '*.sln', '*.json', '*.yml', '*.yaml', '*.md', '*.ps1', '*.sh', '*.conf', '*.txt')
    
    foreach ($extension in $Extensions) {
        Get-ChildItem -Path $Path -Filter $extension -Recurse | ForEach-Object {
            try {
                $content = Get-Content -Path $_.FullName -Raw -ErrorAction Stop
                if ($content -and $content.Contains($SearchText)) {
                    $newContent = $content.Replace($SearchText, $ReplaceText)
                    Set-Content -Path $_.FullName -Value $newContent -NoNewline -ErrorAction Stop
                }
            }
            catch {
                Write-Warning "Não foi possível processar o arquivo: $($_.FullName)"
            }
        }
    }
}

# Substituir TemplateAPI pelo nome do projeto
Update-TextInFiles -SearchText "TemplateAPI" -ReplaceText $ProjectName -Path $ProjectPath

# Substituir templateapi (minúsculo) pelo nome do projeto em minúsculo
Update-TextInFiles -SearchText "templateapi" -ReplaceText $ProjectNameLower -Path $ProjectPath

Write-Host "📝 Renomeando arquivos e diretórios..." -ForegroundColor Yellow

# Renomear arquivos .csproj
Get-ChildItem -Path $ProjectPath -Filter "TemplateAPI*.csproj" -Recurse | ForEach-Object {
    $newName = $_.Name.Replace("TemplateAPI", $ProjectName)
    Rename-Item -Path $_.FullName -NewName $newName
}

# Renomear diretórios (processar do mais profundo para o mais raso)
Get-ChildItem -Path $ProjectPath -Directory -Recurse | Where-Object { $_.Name -like "TemplateAPI*" } | 
    Sort-Object FullName -Descending | ForEach-Object {
    $newName = $_.Name.Replace("TemplateAPI", $ProjectName)
    Rename-Item -Path $_.FullName -NewName $newName
}

# Renomear arquivo .sln
$slnFile = Join-Path $ProjectPath "TemplateAPI.sln"
if (Test-Path $slnFile) {
    Rename-Item -Path $slnFile -NewName "$ProjectName.sln"
}

Write-Host ""
Write-Host "🎉 Projeto $ProjectName criado com sucesso!" -ForegroundColor Green
Write-Host "📁 Localização: $ProjectPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "Para configurar o projeto:" -ForegroundColor Yellow
Write-Host "  cd $ProjectName" -ForegroundColor White
Write-Host "  .\scripts\setup.ps1" -ForegroundColor White
Write-Host ""
Write-Host "Para executar o projeto:" -ForegroundColor Yellow
Write-Host "  dotnet run --project src\$ProjectName" -ForegroundColor White