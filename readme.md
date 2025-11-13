# GS2 Microservices - Gerenciamento de Versão de Prompts

Este projeto é um microserviço focado no **Gerenciamento de Versão de Prompts** para modelos de linguagem (LLMs). Ele fornece uma API RESTful para operações CRUD (Criar, Ler, Atualizar) em objetos `Prompt`, permitindo o controle e a rastreabilidade das diferentes versões de prompts utilizadas.

## Arquitetura do Projeto

O projeto segue uma arquitetura em camadas, com separação clara de responsabilidades:

| Camada | Projeto | Responsabilidade |
| :--- | :--- | :--- |
| **Domínio** | `Domain` | Contém as entidades de negócio (`Prompt`, `PromptVersion`). |
| **Repositório** | `Repository` | Define e implementa a lógica de acesso a dados (`IRepositoryPrompt`, `RepositoryPrompt`). |
| **Serviço** | `performance-cache` | Contém a lógica de negócio (`IServicePrompt`, `ServicePrompt`). |
| **Apresentação/API** | `performance-cache` | Contém os Controllers e Endpoints RESTful (`PromptController`). |

### Implementações Recentes

As seguintes funcionalidades foram adicionadas:

*   **Camada de Serviço (`IServicePrompt` e `ServicePrompt`):** Implementa a lógica de negócio e atua como intermediário entre o Controller e o Repositório.
*   **Controller (`PromptController`):** Expõe os endpoints da API para o gerenciamento de prompts.
*   **Injeção de Dependência (DI):** Configurada no `Program.cs` para gerenciar as dependências entre `IRepositoryPrompt` -> `RepositoryPrompt` e `IServicePrompt` -> `ServicePrompt`.

**Nota:** A implementação atual utiliza o modelo de domínio (`Prompt`) diretamente nos Controllers, conforme solicitado, **sem a utilização de DTOs (Data Transfer Objects)**.

## Requisitos

*   .NET SDK 8.0 ou superior.

## Como Executar

1.  **Navegue até o diretório do projeto principal:**
    ```bash
    cd GS2Microservices/performance-cache
    ```

2.  **Restaure as dependências:**
    ```bash
    dotnet restore
    ```

3.  **Execute o projeto:**
    ```bash
    dotnet run
    ```

O serviço será iniciado, geralmente na porta `5000` ou `5001` (HTTPS).

## Endpoints da API

A API está exposta sob a rota base `/Prompt`. A documentação interativa (Swagger UI) está disponível em `/swagger` quando o projeto é executado em ambiente de desenvolvimento.

| Método | Rota | Descrição | Corpo da Requisição |
| :--- | :--- | :--- | :--- |
| `GET` | `/Prompt` | Retorna uma lista de todos os prompts. | Nenhum |
| `GET` | `/Prompt/{id}` | Retorna um prompt específico pelo seu ID. | Nenhum |
| `POST` | `/Prompt` | Cria um novo prompt. | Objeto `Prompt` completo. |
| `PUT` | `/Prompt/{id}` | Atualiza o `nome` e `conteudo` de um prompt existente. | Objeto `Prompt` contendo os campos `nome` e `conteudo`. |
