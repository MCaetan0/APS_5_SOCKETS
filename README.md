# Mensageiro C# (Sockets)

Aplicação desktop WinForms em **C# / .NET** para troca de mensagens e relatórios entre equipes de inspeção ambiental (APS UNIP). O chat usa sockets TCP em localhost; relatórios são gravados em texto.

## Funcionalidades

- **Chat em tempo real** entre múltiplos clientes no mesmo computador
- **Criação de relatórios** enviados ao servidor via socket e salvos em disco
- **Leitura de relatórios** já gerados a partir de `C:\Relatorios`

## Stack

- C# / .NET 10 (Windows)
- WinForms
- `TcpListener` / `TcpClient` (portas `54320` chat e `54321` relatórios)

## Estrutura

- `src/Mensageiro.App` — interface WinForms
- `src/Mensageiro.Core` — servidor TCP, protocolo e modelo de relatório
- `APS_5_SOCKETS.sln` — solution

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) 9 ou 10 (Windows)
- Windows (WinForms)

## Como rodar

### 1. Abrir a pasta do projeto no PowerShell

```powershell
cd caminho\para\APS_5_SOCKETS
```

### 2. Compilar / restaurar

```powershell
dotnet build
```

### 3. Abrir o primeiro chat

```powershell
dotnet run --project src/Mensageiro.App
```

Na tela inicial, clique em **Abrir Chat** e informe um nome de usuário. Essa instância sobe o servidor se as portas estiverem livres.

### 4. Abrir o segundo chat

Abra **outra** janela do PowerShell e rode de novo:

```powershell
cd caminho\para\APS_5_SOCKETS
dotnet run --project src/Mensageiro.App
```

Clique em **Abrir Chat** e use um **nome diferente**.

As duas janelas conversam em `127.0.0.1`. Relatórios ficam em `C:\Relatorios`.

## Aviso

Projeto acadêmico, fornecido "como está", sem garantias de adequação a um propósito específico.
