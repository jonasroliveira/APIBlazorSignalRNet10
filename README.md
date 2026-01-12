# 🚀 Real-Time Data Dashboard (Blazor, API & SignalR)
#### Este projeto é uma aplicação web Full Stack desenvolvida com .NET 10, demonstrando a sincronização de dados em tempo real entre um servidor e múltiplos clientes utilizando SignalR, persistência em SQLite e uma interface reativa com Blazor WebAssembly.

## 🛠️ Ferramentas e Tecnologias
### Backend (Server)
- ASP.NET Core 10.
- SignalR: WebSockets.
- Entity Framework.
- SQLite: In-Memory.
- Scalar.

### Frontend (Client)
- Blazor WebAssembly.
- Bootstrap 5.
- JS Interop.
  
### Shared (Contratos)
- DTOs.
- Interfaces.
 
 ___

 ## 🏗️ Arquitetura e Padrões
- Padrão Repository.
- Injeção de Dependência.
- Observer Pattern.

## ⚡ Funcionalidades Principais
- Sincronização em Tempo Real.
- Notificações Toast.
- Desacoplamento.

___

## 👉 Comandos
- dotnet new webapi -n Server -f net10.0
- dotnet new blazorwasm -n Client -f net10.0
- dotnet new classlib -n Shared -f net10.0
- dotnet add Server reference Shared
- dotnet add Client reference Shared
- dotnet add Client/Client.csproj package Microsoft.AspNetCore.SignalR.Client

 cd Server
- dotnet add package Microsoft.AspNetCore.Components.WebAssembly.Server
- dotnet add package Scalar.AspNetCore
- dotnet add package Microsoft.EntityFrameworkCore
- dotnet add package Microsoft.EntityFrameworkCore.Sqlite
- dotnet add package Microsoft.EntityFrameworkCore.Tools
- dotnet add package Microsoft.EntityFrameworkCore.Design

cd ..
- dotnet publish ./Client/Client.csproj -c Release
- dotnet run --project server