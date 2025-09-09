param(
    [Parameter(Mandatory=$true)]
    [string]$ProjectName,
    
    [Parameter(Mandatory=$false)]
    [string]$OutputPath = "."
)

Write-Host "Gerando novo projeto: $ProjectName" -ForegroundColor Green

# Verificar se o nome do projeto é válido
if ($ProjectName -notmatch "^[a-zA-Z][a-zA-Z0-9]*$") {
    Write-Host "Nome do projeto invalido. Use apenas letras e numeros, comecando com letra." -ForegroundColor Red
    exit 1
}

# Criar diretório do projeto
$ProjectPath = Join-Path $OutputPath $ProjectName
if (Test-Path $ProjectPath) {
    Write-Host "Diretorio $ProjectPath ja existe." -ForegroundColor Red
    exit 1
}

Write-Host "Criando estrutura do projeto..." -ForegroundColor Yellow
New-Item -ItemType Directory -Path $ProjectPath -Force | Out-Null

# Copiar todos os arquivos do template
Write-Host "Copiando arquivos do template..." -ForegroundColor Yellow
$TemplatePath = Split-Path -Parent $PSScriptRoot
Get-ChildItem -Path $TemplatePath -Exclude "bin", "obj", "logs", ".git", "node_modules" | ForEach-Object {
    if ($_.Name -ne $ProjectName) {
        Copy-Item -Path $_.FullName -Destination $ProjectPath -Recurse -Force
    }
}

# Renomear diretórios PRIMEIRO
Write-Host "Renomeando diretorios..." -ForegroundColor Yellow

# Renomear pastas dentro de src
$srcPath = Join-Path $ProjectPath "src"
if (Test-Path $srcPath) {
    Get-ChildItem -Path $srcPath -Directory -Filter "TemplateAPI*" | ForEach-Object {
        $newName = $_.Name -replace "TemplateAPI", $ProjectName
        Rename-Item -Path $_.FullName -NewName $newName
        Write-Host "  Renomeado pasta src: $($_.Name) -> $newName" -ForegroundColor Green
    }
}

# Renomear pastas dentro de tests
$testsPath = Join-Path $ProjectPath "tests"
if (Test-Path $testsPath) {
    Get-ChildItem -Path $testsPath -Directory -Filter "TemplateAPI*" | ForEach-Object {
        $newName = $_.Name -replace "TemplateAPI", $ProjectName
        Rename-Item -Path $_.FullName -NewName $newName
        Write-Host "  Renomeado pasta tests: $($_.Name) -> $newName" -ForegroundColor Green
    }
}

# Função para substituir texto em arquivos
function Replace-InFiles {
    param(
        [string]$Path,
        [string]$SearchText,
        [string]$ReplaceText
    )
    
    Get-ChildItem -Path $Path -Recurse -File | ForEach-Object {
        if ($_.Extension -in @(".cs", ".csproj", ".sln", ".json", ".yml", ".yaml", ".md", ".ps1", ".sh", ".conf", ".txt")) {
            $content = Get-Content $_.FullName -Raw -Encoding UTF8
            if ($content -match [regex]::Escape($SearchText)) {
                $newContent = $content -replace [regex]::Escape($SearchText), $ReplaceText
                Set-Content -Path $_.FullName -Value $newContent -Encoding UTF8 -NoNewline
                Write-Host "  Atualizado: $($_.Name)" -ForegroundColor Green
            }
        }
    }
}

# Substituir TemplateAPI pelo nome do projeto
Write-Host "Substituindo nomes nos arquivos..." -ForegroundColor Yellow
Replace-InFiles -Path $ProjectPath -SearchText "TemplateAPI" -ReplaceText $ProjectName

# Substituir templateapi (minúsculo) pelo nome do projeto em minúsculo
$ProjectNameLower = $ProjectName.ToLower()
Replace-InFiles -Path $ProjectPath -SearchText "templateapi" -ReplaceText $ProjectNameLower

# Renomear arquivos .csproj
Write-Host "Renomeando arquivos..." -ForegroundColor Yellow
Get-ChildItem -Path $ProjectPath -Recurse -Filter "TemplateAPI*.csproj" | ForEach-Object {
    $newName = $_.Name -replace "TemplateAPI", $ProjectName
    Rename-Item -Path $_.FullName -NewName $newName
    Write-Host "  Renomeado: $($_.Name) -> $newName" -ForegroundColor Green
}

# Renomear arquivo .sln
$slnFile = Get-ChildItem -Path $ProjectPath -Filter "TemplateAPI.sln"
if ($slnFile) {
    $newSlnName = "$ProjectName.sln"
    Rename-Item -Path $slnFile.FullName -NewName $newSlnName
    Write-Host "  Renomeado: $($slnFile.Name) -> $newSlnName" -ForegroundColor Green
}

Write-Host ""
Write-Host "Projeto $ProjectName criado com sucesso!" -ForegroundColor Green
Write-Host ""
Write-Host "Localizacao: $ProjectPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "Para configurar o projeto:" -ForegroundColor Yellow
Write-Host "  cd $ProjectName" -ForegroundColor White
Write-Host "  .\scripts\setup.ps1" -ForegroundColor White
Write-Host ""
Write-Host "Para executar o projeto:" -ForegroundColor Yellow
Write-Host "  dotnet run --project src/$ProjectName" -ForegroundColor White
Write-Host ""
Write-Host "Para acessar a documentacao:" -ForegroundColor Yellow
Write-Host "  http://localhost:5000" -ForegroundColor White