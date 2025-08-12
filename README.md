# Feature Flags Minimal API – Backend (C# .NET 8)

## Visão Geral
API simples para toggles de funcionalidades persistidos em SQLite (Dapper).

## Funcionalidades
- Criar/atualizar flags
- Listar todas as flags
- Persistência em arquivo

## Tecnologias Utilizadas
- ASP.NET Core Minimal API
- Dapper
- Microsoft.Data.Sqlite

## Pré-requisitos
- .NET SDK 8.0+

## Como Executar
Clone o repositório:
```bash
git clone https://github.com/seu-usuario/feature-flags-minimalapi.git
cd feature-flags-minimalapi
```

Restaurar e executar:
```bash
dotnet restore
dotnet run
```

Acessar:
```text
http://localhost:5217/flags
```

## Estrutura do Projeto
```
Program.cs
flags.db (gerado)
*.csproj
```

## Habilidades Demonstradas
Design de API, persistência simples, toggles de recursos.
