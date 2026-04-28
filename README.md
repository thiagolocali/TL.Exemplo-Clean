# CleanArch Mongo API

API RESTful construída com **Clean Architecture**, **ASP.NET Core 8**, **MongoDB** e **Refit**.

## 🏗️ Arquitetura

```
TL.Exemplo-Clean/
├── src/
│   ├── TL.Domain/            # Camada de Domínio (núcleo)
│   │   ├── Entities/                # Entidades de negócio
│   │   ├── Interfaces/              # Contratos de repositórios
│   │   └── Exceptions/              # Exceções de domínio
│   │
│   ├── TL.Application/       # Camada de Aplicação
│   │   ├── Common/
│   │   │   ├── Behaviors/           # Pipelines MediatR (Validation, Logging)
│   │   │   ├── Exceptions/          # Exceções de aplicação
│   │   │   ├── Interfaces/          # Contratos de serviços
│   │   │   └── Models/              # ApiResponse, PaginatedResult
│   │   └── Features/
│   │       └── Products/
│   │           ├── Commands/        # CQRS Commands + Validators
│   │           └── Queries/         # CQRS Queries
│   │
│   ├── TL.Infrastructure/    # Camada de Infraestrutura
│   │   ├── Persistence/
│   │   │   ├── Context/             # MongoDbContext + Settings
│   │   │   └── Repositories/        # Implementações dos repositórios
│   │   └── ExternalServices/        # Clientes Refit (ViaCEP, ExchangeRate)
│   │
│   └── TL.Api/               # Camada de Apresentação
│       ├── Controllers/             # Controllers REST
│       ├── Middlewares/             # GlobalExceptionMiddleware
│       └── Extensions/              # Swagger, configurações
│
└── docker-compose.yml               # MongoDB + Mongo Express
```

## 🚀 Tecnologias

| Tecnologia | Finalidade |
|---|---|
| ASP.NET Core 8 | Framework Web |
| MongoDB.Driver | Banco de Dados NoSQL |
| MediatR | CQRS + Mediator Pattern |
| FluentValidation | Validação de entrada |
| Refit | HTTP Client tipado (ViaCEP, ExchangeRate) |
| Serilog | Logging estruturado |
| Swagger/OpenAPI | Documentação da API |

## ▶️ Como Executar

### 1. Subir o MongoDB com Docker

```bash
docker-compose up -d
```

> MongoDB disponível em `localhost:27017`  
> Mongo Express (UI) disponível em `http://localhost:8081`

### 2. Executar a API

```bash
cd src/TL.Api
dotnet run
```

> Swagger UI disponível em `http://localhost:5000`

## 📋 Endpoints

### Produtos (`/api/v1/products`)

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/v1/products` | Lista paginada com busca |
| `GET` | `/api/v1/products/{id}` | Busca por ID |
| `GET` | `/api/v1/products/category/{category}` | Busca por categoria |
| `POST` | `/api/v1/products` | Cria produto |
| `PUT` | `/api/v1/products/{id}` | Atualiza produto |
| `DELETE` | `/api/v1/products/{id}` | Soft delete |

### Endereço (`/api/v1/address`)

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/v1/address/{cep}` | Busca endereço via ViaCEP (Refit) |

## 📦 Padrão de Request/Response

### Request - Criar Produto

```json
{
  "name": "Notebook Pro 15",
  "description": "Notebook de alta performance",
  "price": 4999.99,
  "stockQuantity": 50,
  "category": "Eletrônicos",
  "sku": "NTB-PRO-15"
}
```

### Response - Sucesso (200/201)

```json
{
  "success": true,
  "data": { ... },
  "message": "Produto criado com sucesso.",
  "errors": []
}
```

### Response - Erro de Validação (400)

```json
{
  "success": false,
  "data": null,
  "message": "Erro de validação",
  "errors": [
    "O nome do produto é obrigatório.",
    "O preço não pode ser negativo."
  ]
}
```

### Response - Não Encontrado (404)

```json
{
  "success": false,
  "data": null,
  "message": "Recurso não encontrado",
  "errors": ["'Product' com identificador 'xyz' não foi encontrado."]
}
```

### Response - Conflito (409)

```json
{
  "success": false,
  "data": null,
  "message": "Conflito de dados",
  "errors": ["Já existe um produto com o SKU 'NTB-PRO-15'."]
}
```

### Response - Erro Interno (500)

```json
{
  "success": false,
  "data": null,
  "message": "Erro interno do servidor",
  "errors": ["Ocorreu um erro interno. Por favor, tente novamente mais tarde."]
}
```

## 🏛️ Princípios Aplicados

- **Clean Architecture** — dependências apontam para dentro (Domain ← Application ← Infrastructure ← API)
- **CQRS** — Commands e Queries separados via MediatR
- **Repository Pattern** — abstração do acesso a dados
- **Pipeline Behaviors** — Validação e Logging automáticos em todas as requests
- **Soft Delete** — registros não são removidos fisicamente do banco
- **FluentValidation** — validações ricas com mensagens em português
- **Global Exception Middleware** — tratamento centralizado de erros com códigos HTTP corretos
- **Refit** — clientes HTTP fortemente tipados para APIs externas
