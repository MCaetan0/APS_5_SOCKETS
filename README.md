# Mensageiro Java (Sockets) 📨🔌

Projeto Java de um serviço de mensagens para troca de informações entre os participantes do chat, usado para a criação de relatórios de análise de conformidade das empresas com os padrões de sustentabilidade. Este sistema permite a comunicação entre agentes públicos localizados em diferentes localidades para compartilhar dados e insights sobre as empresas fiscalizadas.

## Funcionalidades ✅

- **Chat em Tempo Real:** O sistema fornece um chat em tempo real que permite que os agentes públicos conversem entre si, compartilhem informações e discutam análises.
- **Criação de Relatórios:** Os participantes do chat podem colaborar na criação de relatórios de análise das empresas. Isso ajuda a avaliar se as empresas estão seguindo os padrões de sustentabilidade estabelecidos.
- **Troca de Dados:** Os agentes podem compartilhar dados relevantes, documentos e insights sobre as empresas fiscalizadas, facilitando a tomada de decisões informadas.

## Requisitos 📝

- Ambiente de desenvolvimento Java de sua preferência

## Aviso ❗

Este projeto foi desenvolvido como parte de uma atividade acadêmica e visa demonstrar o uso de tecnologias de autenticação por impressão digital. O código fonte e o README são fornecidos "como estão", sem garantias de adequação a um propósito específico ou garantia de funcionamento sem erros. Os desenvolvedores não são responsáveis por quaisquer problemas ou consequências decorrentes do uso deste software.

## Como rodar

Requisito: JDK instalado (`java` e `javac` no terminal).

### 1. Abrir a pasta do projeto no PowerShell

```powershell
cd caminho\para\APS_5_SOCKETS
```

### 2. Compilar (só precisa fazer uma vez, ou depois de alterar o código)

```powershell
New-Item -ItemType Directory -Force -Path bin | Out-Null
javac -encoding UTF-8 -d bin (Get-ChildItem -Recurse src\*.java).FullName
```

### 3. Abrir o primeiro chat

```powershell
java -cp bin view.abertura
```

Na tela inicial, clique em **Abrir Chat** e informe um nome de usuário.

### 4. Abrir o segundo chat (outra pessoa / outro lado da conversa)

Abra **outra** janela do PowerShell e rode de novo:

```powershell
cd caminho\para\APS_5_SOCKETS
java -cp bin view.abertura
```

Clique em **Abrir Chat** e use um **nome diferente**.

Pronto: as duas janelas conversam entre si no mesmo computador (`127.0.0.1`, portas `54320` e `54321`). Relatórios gerados ficam em `C:\Relatorios`.
