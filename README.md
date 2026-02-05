# MyFlix - Azure Functions Project

Este projeto é um sistema de gerenciamento de vídeos e filmes (MyFlix) desenvolvido utilizando **Azure Functions** com **.NET 8.0 (Isolated Worker Process)**. O sistema permite o upload de arquivos para o Azure Blob Storage, o armazenamento de metadados no Azure Cosmos DB e a visualização dos filmes através de uma interface web simples.

## 🚀 Funcionalidades

O projeto é composto pelas seguintes Azure Functions:

- **`fnPostDataStorage`**: Recebe arquivos (vídeos/imagens) via POST e os armazena no **Azure Blob Storage**. O container de destino é definido pelo header `file-type`.
- **`fnPostDataBase`**: Salva os metadados do filme (Título, Ano, Gênero, link do vídeo e da imagem) no **Azure Cosmos DB** (banco `MyFlixDB`, container `filmes`).
- **`fnGetAllMovies`**: Lista todos os filmes cadastrados no Cosmos DB.
- **`fnGetMovieDetails`**: Busca os detalhes de um filme específico no Cosmos DB utilizando o parâmetro `id`.
- **`fnGetMoviesUI`**: Renderiza uma interface HTML com um player de vídeo para listar e assistir aos filmes cadastrados.

## 🛠️ Tecnologias Utilizadas

- **C# / .NET 8.0**: Plataforma de desenvolvimento.
- **Azure Functions (Isolated Worker)**: Arquitetura serverless.
- **Azure Blob Storage**: Armazenamento de arquivos de mídia.
- **Azure Cosmos DB**: Banco de dados NoSQL para metadados.
- **System.Text.Json / Newtonsoft.Json**: Manipulação de dados JSON.
- **IHttpClientFactory**: Consumo de APIs internas.

## 📂 Estrutura do Projeto

```text
az204-lab3/
├── FnPostDataBase/        # Lógica de banco de dados (Cosmos DB)
├── FnPostDataStorage/     # Lógica de armazenamento (Blob Storage)
├── fnGetAllMovies/        # API para listar todos os filmes
├── fnGetMovieDetails/     # API para detalhes de filme
└── fnGetMoviesUI/         # Interface Web (Player)
```

## ⚙️ Configuração Local

Para rodar o projeto localmente, certifique-se de configurar o arquivo `local.settings.json` em cada pasta de função (`FnPostDataBase`, `FnPostDataStorage`, `fnGetAllMovies`, `fnGetMovieDetails` e `fnGetMoviesUI`).

Abaixo está um modelo genérico que cobre as chaves utilizadas em todas as funções:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true", // Ou sua Connection String do Storage Account
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "DatabaseName": "MyFlixDB",
    "CosmoDBConnection": "<SUA_CONNECTION_STRING_COSMOS_DB>"
  },
  "Host": {
    "CORS": "*" // Necessário para as funções de API (Get)
  }
}
```

### 🗝️ Observações sobre as chaves:

- **`AzureWebJobsStorage`**: No ambiente local, utilize `UseDevelopmentStorage=true` (requer Azurite). Para a função `FnPostDataStorage`, você pode fornecer uma Connection String real de uma Storage Account no Azure.
- **`CosmoDBConnection`**: String de conexão do seu banco de dados Cosmos DB.
- **`DatabaseName`**: Nome do banco de dados configurado no Cosmos DB (padrão: `MyFlixDB`).
- **`CORS`**: Configuração necessária no `Host` para permitir requisições cross-origin, especialmente importante para as funções que listam e buscam detalhes de filmes.

> [!NOTE]
> Para o `fnGetMoviesUI` funcionar localmente, a `fnGetAllMovies` deve estar rodando na porta padrão (7071).

## 📦 Instalação de Dependências

Caso os pacotes não estejam instalados, execute os comandos abaixo dentro da pasta de cada função:

### 🗄️ FnPostDataBase / fnGetAllMovies / fnGetMovieDetails
```bash
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.CosmosDB
dotnet add package Newtonsoft.Json
```

### ☁️ FnPostDataStorage
```bash
dotnet add package Azure.Storage.Blobs
```

### 🌐 fnGetAllMovies / fnGetMovieDetails
```bash
dotnet add package Microsoft.Extensions.Http
```

---
Desenvolvido como parte do laboratório AZ-204.
