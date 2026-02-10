# 🚀 Microservice Architecture E-Commerce Case Study

[![.NET 10.0](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![RabbitMQ](https://img.shields.io/badge/RabbitMQ-FF6600?style=flat&logo=rabbitmq&logoColor=white)](https://www.rabbitmq.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat&logo=docker&logoColor=white)](https://www.docker.com/)

This repository demonstrates a robust, event-driven microservices architecture implementation using **.NET 10**, **MassTransit**, **RabbitMQ**, and individual **PostgreSQL** databases for each service.

---

## 🏗️ Architecture Overview

The system follows a decoupled architecture where services communicate asynchronously via events.

```mermaid
graph TD
    Client[Client / Postman] -->|HTTP POST| Gateway(Reverse Proxy :5005)
    Gateway -->|Forward| OrderAPI(Order Service :8000)
    
    subgraph Services
        OrderAPI -->|Publish OrderCreatedEvent| RabbitMQ((RabbitMQ))
        RabbitMQ -->|Consume Event| StockAPI(Stock Service :8001)
        RabbitMQ -->|Consume Event| NotificationAPI(Notification Service :8002)
    end

    subgraph Data Stores
        OrderAPI --- OrderDB[(PostgreSQL)]
        StockAPI --- StockDB[(PostgreSQL)]
        NotificationAPI --- NotificationDB[(PostgreSQL)]
    end
```

---

## 🛠️ Tech Stack & Key Features

- **Runtime**: [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Communication**: [MassTransit](https://masstransit-project.com/) for abstraction over **RabbitMQ**.
- **Database**: [PostgreSQL](https://www.npgsql.org/efcore/) with **Entity Framework Core**.
- **API Documentation**: [Swagger/OpenAPI](https://swagger.io/)
- **Orchestration**: [Docker Compose](https://docs.docker.com/compose/)
- **API Gateway**: [YARP (Yet Another Reverse Proxy)](https://microsoft.github.io/reverse-proxy/) for request routing.
- **Logging**: [Serilog](https://serilog.net/) for structured logging.
- **Validation**: [FluentValidation](https://docs.fluentvalidation.net/) for request validation.
- **Patterns**: Repository Pattern, Event-Driven Communication, Retry Policies, **Outbox Pattern**.

### 🔒 Security & Resilience Features

- **Rate Limiting**: Fixed Window Rate Limiter implemented across all services and API Gateway to prevent API abuse and ensure fair resource usage.
  - API Gateway: 5 requests per 10 seconds
  - Microservices: 10 requests per 10 seconds
  - Returns `429 Too Many Requests` when limit exceeded
  
- **Global Exception Handler**: Centralized exception handling using `IExceptionHandler` interface with ProblemDetails (RFC 7807) responses for consistent error formatting across all services.

- **Request/Response Logging**: Custom middleware in API Gateway with sensitive data masking (passwords, tokens, credit card numbers) for security compliance.

### 🗄️ Data Management Features

- **Outbox Pattern**: All services (Order, Stock, Notification) implement the **Transactional Outbox Pattern** using MassTransit's Entity Framework Core integration. This ensures reliable event publishing by storing messages in the same database transaction as business data, preventing message loss and guaranteeing at-least-once delivery semantics. Events are stored in `OutboxMessage` and `OutboxState` tables and are automatically published to RabbitMQ after successful transaction commits.

- **Optimistic Concurrency Control**: Stock entity implements row versioning using PostgreSQL's `xmin` system column through Entity Framework Core's `[Timestamp]` attribute. This ensures data integrity by detecting concurrent modifications and preventing lost updates during stock operations.

---

## 📂 Project Structure

- **`src/Services/Order.API`**: Handles order processing and triggers the workflow.
- **`src/Services/Stock.API`**: Manages inventory and updates stock upon order creation.
- **`src/Services/Notification.API`**: Sends notifications (logs) when orders are placed.
- **`src/ApiGateway`**: Entry point for all client requests.
- **`src/BuildingBlocks`**: Contains shared libraries and event message contracts.

---

## 🚦 Getting Started

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed.

### Installation & Run
1.  **Clone the repository**:
    ```bash
    git clone https://github.com/sametkayikci/Dotnet10Microservice.git
    cd DotnetMicroservice
    ```
2.  **Start all services**:
    ```bash
    docker-compose up -d --build
    ```
3.  **Verify running containers**:
    ```bash
    docker ps
    ```

---

## 🔗 Service Endpoints

| Service | Porta (Host) | Interactive UI |
| :--- | :--- | :--- |
| **API Gateway** | `5005` | Entry Point |
| **Order Service** | `8000` | [Swagger UI](http://localhost:8000/swagger) |
| **Stock Service** | `8001` | [Swagger UI](http://localhost:8001/swagger) |
| **Notification Service** | `8002` | [Swagger UI](http://localhost:8002/swagger) |
| **RabbitMQ Management** | `15672` | [Management Console](http://localhost:15672) (guest/guest) |

---

## 🔄 System Workflow

1.  **Checkout**: A client sends a `POST` request to `/api/v1/Order/Checkout` through the API Gateway.
2.  **Rate Limiting**: API Gateway and services validate request rate limits before processing.
3.  **Request Validation**: FluentValidation validates the incoming request payload automatically.
4.  **Persistence**: The **Order Service** saves the order to its own PostgreSQL database.
5.  **Event Publishing**: The Order Service publishes an `OrderCreatedEvent` to the **RabbitMQ** exchange.
6.  **Asynchronous Processing**:
    -   **Stock Service** consumes the event and decrements the product stock (with optimistic concurrency control via row versioning).
    -   **Notification Service** consumes the event and logs a successful notification.
7.  **Fault Tolerance**: If a service is down, RabbitMQ holds the message until the service returns online (implemented via retry policies).
8.  **Error Handling**: Any exceptions are caught by the Global Exception Handler and returned as standardized ProblemDetails responses.

---

## 🧪 Testing the API

You can test the checkout endpoint using cURL or Postman:

### Using cURL
```bash
curl -X POST 'http://localhost:5005/order-service/api/v1/Order/checkout' \
  --header 'accept: text/plain' \
  --header 'Content-Type: application/json' \
  --data '{
  "userName": "samet.kayikci",
  "totalPrice": 10,
  "productId": 1,
  "quantity": 1
}'
```

### Using Postman
1. Create a new **POST** request
2. Enter the URL: `http://localhost:5005/order-service/api/v1/Order/checkout`
3. Set headers:
   - `accept: text/plain`
   - `Content-Type: application/json`
4. Select **Body** → **Raw** → **JSON** and paste:
```json
{
  "userName": "samet.kayikci",
  "totalPrice": 10,
  "productId": 1,
  "quantity": 1
}
```
5. Click **Send**

### Expected Response
- **Success (201/200)**: Order is created and `OrderCreatedEvent` is published to RabbitMQ
- **Rate Limit (429)**: Too many requests in the time window
- **Validation Error (400)**: Invalid request payload

---

## 🛠️ Database Management

Each service has its own dedicated database container to ensure high decoupling and scalability:

- **OrderDb**: `localhost:5432`
- **StockDb**: `localhost:5433`
- **NotificationDb**: `localhost:5434`

*Note: Migrations are automatically applied on startup within the Docker containers.*

### Concurrency Control

The Stock service implements **Optimistic Concurrency Control (OCC)** using PostgreSQL's row versioning mechanism. The `Stock` entity includes a `RowVersion` property annotated with `[Timestamp]`, which Entity Framework Core maps to PostgreSQL's `xmin` system column. This ensures that concurrent stock updates are detected and handled gracefully, preventing race conditions and data corruption in high-traffic scenarios.

---

