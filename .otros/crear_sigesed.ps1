# ===========================================
# Script de creación de SIGESED 2.0 (adaptado)
# ===========================================

Write-Host "Creando solution .NET..."
dotnet new sln -n SIGESED2.0

# -----------------------------
# Crear proyectos backend
# -----------------------------
Write-Host "Creando proyectos .NET..."
dotnet new webapi -n SIGESED.Api
dotnet new classlib -n SIGESED.Core
dotnet new classlib -n SIGESED.Infrastructure

# Agregar proyectos a la solution
dotnet sln add SIGESED.Api/SIGESED.Api.csproj
dotnet sln add SIGESED.Core/SIGESED.Core.csproj
dotnet sln add SIGESED.Infrastructure/SIGESED.Infrastructure.csproj

# Referencias entre proyectos
dotnet add SIGESED.Api/SIGESED.Api.csproj reference SIGESED.Core/SIGESED.Core.csproj
dotnet add SIGESED.Api/SIGESED.Api.csproj reference SIGESED.Infrastructure/SIGESED.Infrastructure.csproj
dotnet add SIGESED.Infrastructure/SIGESED.Infrastructure.csproj reference SIGESED.Core/SIGESED.Core.csproj

# -----------------------------
# Crear carpetas internas
# -----------------------------
Write-Host "Creando carpetas internas..."
$projects = @("SIGESED.Api","SIGESED.Core","SIGESED.Infrastructure")

foreach ($p in $projects) {
    mkdir "$p/Controllers" -ErrorAction SilentlyContinue
    mkdir "$p/Services" -ErrorAction SilentlyContinue
    mkdir "$p/Interfaces" -ErrorAction SilentlyContinue
    mkdir "$p/Entities" -ErrorAction SilentlyContinue
    mkdir "$p/DTOs" -ErrorAction SilentlyContinue
    mkdir "$p/Repositories" -ErrorAction SilentlyContinue
    mkdir "$p/Data" -ErrorAction SilentlyContinue
}

# -----------------------------
# Crear frontend Vue 3
# -----------------------------
Write-Host "Creando frontend Vue 3..."
npm install -g @vue/cli
vue create frontend -d
cd frontend
vue add router
vue add pinia
cd ..

# -----------------------------
# Crear docker-compose para DB
# -----------------------------
Write-Host "Creando docker-compose.yml..."
@"
version: "3.9"
services:
  postgres:
    image: postgres:15
    environment:
      POSTGRES_USER: sigesed
      POSTGRES_PASSWORD: sigesed123
      POSTGRES_DB: sigeseddb
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data
  redis:
    image: redis:7
    ports:
      - "6379:6379"
volumes:
  pgdata:
"@ | Out-File -Encoding UTF8 docker-compose.yml

Write-Host "=============================="
Write-Host "Proyecto SIGESED 2.0 creado con éxito!"
Write-Host "Solución .NET, proyectos, carpetas internas, frontend Vue 3 y docker-compose listos."
Write-Host "Levanta DB y Redis con: docker-compose up -d"
Write-Host "=============================="