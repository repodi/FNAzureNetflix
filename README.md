# Azure Function - .NET 8 (C#)

Este projeto contém uma Azure Function desenvolvida com .NET 8 utilizando o modelo **Isolated Worker**.
Tem a finalidade de registrar arquivos de video.
Tem duas functions, uma gera um ticket de processamento e valida as informações de entrada e outra irá gerar um link para envio do arquivo. 

---

## Resumo

No projeto existem duas funções HttpTrigger:
- CreateSendTicket
- GenerateUploadUrl

### CreateSendTicket 
Quando for cadastrado um novo filme para o catalogo é gerado um ticket para iniciar o processamento. 
Nesta etapa são enviados apenas os dados simples como título, ano, etc. 
Esses dados iniciais são validados e é aberto um ticket (gerado um GUID).
O ticket é o Id de referência de todo o processo. 
Após a validação e geração do número do ticket os dados são persistidos no banco não relacional Cosmos, e avança o status de acompanhamento do ticket. 
O retorno é o número do ticket gerado. 

### GenerateUploadUrl
Na segunda etapa após o ticket gerado. Com esse número de ticket, será aberto um novo processo para enviar o arquivo, novamente o número do ticket é validado, recupera-se os dados do ticket do storage (Cosmos), e se tudo estiver correto irá conectar com a storage account do Azure e gerar um link para enviar o arquivo. 
O retorno será a URL disponibilizada para upload do arquivo. 

---


## 📋 Pré-requisitos

Antes de executar o projeto, instale:

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- [Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
- (Opcional) [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) para simular o Storage localmente
    - o azurite pode ser instalado no visual studio pelo visual studio extensions
- Visual Studio 2022+ ou VS Code

Verifique as instalações:

```bash
dotnet --version
func --version
```

# 🚀 Executando o Projeto Localmente

## 1️⃣ Restaurar dependências

```bash
dotnet restore
```

---

## 2️⃣ Configurar variáveis locais

Crie (ou edite) o arquivo:

```
local.settings.json
```

Exemplo:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "AZURE_FUNCTIONS_ENVIRONMENT": "Development",
    "CosmosDBConnection": "conexaoAzureCosmos",
    "StorageConnectionString": "conexaoAzureStorage"
  }
}
```

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "AZURE_FUNCTIONS_ENVIRONMENT": "Development",
    "CosmosDBConnection": "AccountEndpoint=https://localhost:8081;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+UXNLYAYAXH/aSCazRuHNdrf7DEMdHc14ng5PTzbyJQw==",
    "StorageConnectionString": "DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=Eby8vdM02xNOcqFlqUwJPLlmEtlCDXJ1OUzFT50uSRZ6IFsuFq2UVErCz4I6tq/K1SZFPTOtr/KBHBeksoGMGw==;BlobEndpoint=http://127.0.0.1:10000/devstoreaccount1;"
  }
}
```

⚠️ **Importante:**  
O arquivo `local.settings.json` não deve ser versionado no repositório.

---


## 3️⃣ Compilar o projeto

```bash
dotnet build
```

---

## 4️⃣ Executar a Function

Você pode iniciar com:

```bash
func start
```

Ou:

```bash
dotnet run
```
---


# 🧪 Testando a Function

Para facilitar os testes das functions usar o Postmand e preferência.

Localmente a função não conecta com o COSMOS e irá emular as informações. 

Para simular o azure storage Local o blob do Azurite deve estar executando. 

No terminal de comandos do VS Code (Azurite: Start Blob)


## CreateSendTicket 

Gera o ticket, endpoint local (POST): 
```
http://localhost:7071/api/CreateSendTicket
```
Body Request

```json
{
    "title": "teste", 
    "year": 1950, 
    "genre": "comedy"
}
```
Response
```json
{
    "id": "fdf4fd65-4eb4-4923-acbb-44f886ce6ad4",
    "ticketStatusId": 1,
    "dataCreated": "2026-03-04T16:03:36.8992173-03:00",
    "mensagem": "Ticket criado"
}
```

## GenerateUploadUrl 

Gera o url para upload do arquivo, endpoint local (POST): 
```
http://localhost:7071/api/GenerateUploadUrl
```
Body Request

```json
{
    "ticketId": "fdf4fd65-4eb4-4923-acbb-44f886ce6ad4",
    "fileName": "movieTest.mp4",
    "extension": "mp4",
    "fileType": 1
}
```
Response
```
http://127.0.0.1:10000/devstoreaccount1/videos/videos/fdf4fd65-4eb4-4923-acbb-44f886ce6ad4.mp4?sv=2026-02-06&se=2026-03-05T02%3A03%3A36Z&sr=b&sp=cw&sig=26NIqD%2FUbFCAk77vnaK%2FXq%2BKGYXA7l9J7taUX7ZX9xU%3D
```

---

# ⚙️ Arquivos Importantes

## Program.cs (Modelo .NET 8 Isolated)

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .Build();

host.Run();
```

---

## host.json (Exemplo básico)

```json
{
  "version": "2.0"
}
```

---

# ☁️ Publicação no Azure

## 1️⃣ Login na Azure

```bash
az login
```

## 2️⃣ Publicar a Function

```bash
func azure functionapp publish NOME_DA_FUNCTION_APP
```

---

# 🔧 Configuração no Azure

As variáveis de ambiente devem ser configuradas em:

```
Function App → Configuration → Application Settings
```

Nunca utilize `local.settings.json` em produção.

---

# 📝 Logs

## Local
Logs aparecem diretamente no console ao executar `func start`.

## Azure
Acesse:

```
Function App → Monitoring → Log Stream
```

---

# 🧹 Comandos Úteis

## Limpar build

```bash
dotnet clean
```

## Restaurar pacotes

```bash
dotnet restore
```

## Atualizar Azure Functions Core Tools

```bash
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

---

