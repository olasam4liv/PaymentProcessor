# Quick Start Guide

Get the Clean Architecture template running locally in 5 minutes.

## Prerequisites

- **.NET 10 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Docker Desktop** - [Download](https://www.docker.com/products/docker-desktop)
- **Git**

## Installation

```bash
# Clone the repository
git clone https://github.com/olasam4liv/PaymentProcessor.git
cd PaymentProcessor

# Start dependencies (SQL Server, RabbitMQ, Elasticsearch, Seq, etc.)
docker-compose up -d

# Run the API
dotnet run --project src/Web.Api

# In another terminal, run the worker
dotnet run --project src/Web.Worker
```

The API will be available at: **http://localhost:5000**  
Swagger UI: **http://localhost:5000/swagger/index.html**

## Run Tests

```bash
dotnet test
```

## Core Features Included

### ✅ API & Architecture
- **Clean Architecture** - Organized into Domain, Application, Infrastructure, and Web layers
- **CQRS Pattern** - Separation of commands (write) and queries (read)
- **Domain-Driven Design** - Rich domain entities with business logic

### ✅ Security & Authorization
- **JWT Authentication** - Token-based API authentication
- **Role-Based Access Control** - Define actions by user roles
- **Permission-Based Authorization** - Fine-grained permission checks
- **Data Encryption** - AES encryption for sensitive fields
- **API Client Credentials** - Register API keys and manage client authentication

### ✅ Data Access
- **Entity Framework Core 10** - ORM for SQL Server
- **Database Migrations** - Auto-applied on startup
- **Audit Trail** - Track all entity changes (CreatedBy, CreatedAt, ModifiedBy, ModifiedAt)
- **Soft Deletes** - Logical deletion without data loss
- **Outbox Pattern** - Reliable event publishing with transactional consistency

### ✅ Event-Driven & Messaging
- **Domain Events** - Events raised within domain aggregates
- **MassTransit 9** - Distributed messaging with RabbitMQ
- **Background Workers** - Process events asynchronously
- **Email Notifications** - Send activation emails on user registration

### ✅ Caching & Performance
- **Hybrid Caching** - Dual-layer:
  - L1: In-memory cache (IMemoryCache)
  - L2: Distributed Redis with automatic failover
- **Configurable TTL** - Per-cache item expiration
- **Cache Invalidation** - Smart invalidation on data changes

### ✅ Observability
- **Structured Logging** - Serilog with rich context
- **Request/Response Logging** - Automatic capture with sensitive data masking
- **Distributed Tracing** - OpenTelemetry + Jaeger integration
- **Metrics Collection** - Prometheus for performance monitoring
- **Health Checks** - Liveness and readiness endpoints

### ✅ API Management
- **API Versioning** - Multiple versions (v1, v2) supported
- **Rate Limiting** - 100 requests per minute (configurable)
- **Swagger/OpenAPI** - Auto-generated API documentation
- **Request Validation** - FluentValidation for input validation

### ✅ Testing
- **Architecture Tests** - Enforce layer boundaries and naming conventions
- **Application Unit Tests** - Command/query handler coverage
- **Integration Tests** - (Roadmap)

## Example Endpoints

### Create a Todo (Requires Auth)
```bash
curl -X POST http://localhost:5000/api/v1/todos/create \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Learn Clean Architecture",
    "description": "Understanding CQRS and DDD patterns"
  }'
```

### Get Todos
```bash
curl http://localhost:5000/api/v1/todos \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Register a User
```bash
curl -X POST http://localhost:5000/api/v1/users/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePassword123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

## Environment Variables

Create `.env` file in `src/Web.Api/` for local development:

```env
# Database
ConnectionStrings__DefaultConnection=Server=localhost,1433;Database=clean-architecture;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;

# RabbitMQ
RabbitMQ__Host=localhost
RabbitMQ__Username=guest
RabbitMQ__Password=guest

# Redis
Redis__Url=localhost:6379

# Email (for activation links)
EmailActivationBaseUrl=http://localhost:3000

# JWT
TokenSettings__Secret=your-super-secret-key-min-32-chars-required-for-hs256
TokenSettings__ExpirationMinutes=60
```

## Docker Compose Services

| Service | Port | Purpose |
|---------|------|---------|
| SQL Server | 1433 | Database |
| RabbitMQ | 5672 | Message broker (admin: 15672) |
| Redis | 6379 | Distributed cache |
| Elasticsearch | 9200 | Log indexing |
| Seq | 5341 | Log viewer (UI) |
| Jaeger | 16686 | Trace viewer (UI) |
| Prometheus | 9090 | Metrics collector |
| Grafana | 3000 | Metrics dashboard |

## What's Next?

1. **Review Architecture** - Check [README.md](README.md) for full documentation
2. **Explore Endpoints** - Visit Swagger UI at http://localhost:5000/swagger
3. **Check Domain Models** - See `src/Domain/Entities/` for business logic examples
4. **Customize** - Modify handlers, validators, and services in Application layer
5. **Deploy** - See [docs/AZURE_DEPLOYMENT.md](docs/AZURE_DEPLOYMENT.md) for cloud deployment

## Support

- **Issues**: [GitHub Issues](https://github.com/olasam4liv/PaymentProcessor/issues)
- **Full Docs**: See [README.md](README.md)
- **Docker Issues**: Run `docker-compose logs -f` to debug
- **Test**: Run `dotnet test` to validate setup
# PaymentProcessor
