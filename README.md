# ECommerceMicroservices

A microservices-based e-commerce application built using ASP.NET Core 8, Entity Framework Core, SQL Server and Docker.

## Project Structure


ECommerceMicroservices/
├── src/
│   ├── OrderService/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Models/
│   │   ├── Migrations/
│   │   ├── Dockerfile
│   │   └── Program.cs
│   │
│   ├── InventoryService/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Models/
│   │   ├── Migrations/
│   │   ├── Dockerfile
│   │   └── Program.cs
│   │
│   └── PaymentService/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Models/
│       ├── Migrations/
│       ├── Dockerfile
│       └── Program.cs
│
├── compose.yaml
```

## Services

- OrderService: Creates and retrieves customer orders. Uses OrdersDb.
- InventoryService: Retrieves products and manages stock reservations. Uses InventoryDb.
- PaymentService: Creates and retrieves payment records. Uses PaymentsDb. Payments currently start with a `Pending` status; payment gateway integration is planned for a later phase.

Each service owns its database and runs in a separate Docker container.

## Tech Stack

- C# and ASP.NET Core 8
- Entity Framework Core 8
- SQL Server 2022
- Docker and Docker Compose
- IHttpClientFactory
- Microsoft.Extensions.Http.Resilience
- Swagger / OpenAPI

## Getting Started

### Prerequisites

- .NET 8 SDK
- Docker Desktop

### Configuration

Create a `.env` file in the project root:


SA_PASSWORD=Password@123

Keep this file private and do not commit it to Git.

### Run the application

powershell
docker compose up -d --build


Check running containers:

powershell
docker compose ps


Stop containers:

powershell
docker compose down

SQL Server data is persisted using a named Docker volume.

## API Endpoints

| Service | Endpoint | Method |
|---|---|---|
| Order | `/api/order` | POST |
| Order | `/api/order/{id}` | GET |
| Order | `/api/orders/inventory` | GET |
| Inventory | `/api/inventory` | GET |
| Inventory | `/api/inventory/reserve` | POST |
| Payment | `/api/payment` | POST |
| Payment | `/api/payment/{id}` | GET |

## Swagger URLs

- OrderService: http://localhost:8080/swagger
- InventoryService: http://localhost:8081/swagger
- PaymentService: http://localhost:8082/swagger

## Service Communication

OrderService communicates with InventoryService using a named HttpClient over the internal Docker Compose network.

The project also uses the standard HTTP resilience handler for outbound communication.

Each service has its own database, while Docker Compose provides the internal networking and service orchestration.

## Current Progress

- Order, Inventory and Payment APIs implemented.
- Separate databases configured for all three services.
- EF Core migrations applied.
- Dockerfiles and Docker Compose configured for all three services.
- Inter-service HTTP communication implemented between OrderService and InventoryService.
- HTTP resilience handler configured.
- SQL Server health checks configured.
- All three application services tested locally and in Docker containers.

## Planned Enhancements

- YARP API Gateway
- Azure deployment
- Azure Service Bus and asynchronous messaging
- Outbox Pattern and idempotent message processing
- Saga Pattern and distributed transactions
- Payment gateway sandbox integration
- Authentication and authorization
- Observability and CI/CD
- AI integration and RAG
