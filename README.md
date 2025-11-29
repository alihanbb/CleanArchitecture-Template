# Clean Architecture .NET 9.0 Application

A production-ready ASP.NET Core Web API built with Clean Architecture principles, featuring comprehensive infrastructure services and Docker containerization.

## 🏗️ Architecture

This project implements Clean Architecture with the following layers:

```
├── Core Layer
│   ├── App.Domain          # Domain entities and value objects
│   └── App.Application     # Business logic and use cases
├── Infrastructure Layer
│   ├── App.Persistence     # Database context and repositories
│   ├── App.Cache           # Redis caching implementation
│   ├── App.Bus             # RabbitMQ message broker
│   └── App.JWT             # JWT authentication
└── Presentation Layer
    └── App.API             # RESTful Web API
```

## 🚀 Features

- **Clean Architecture** - Separation of concerns with clear layer boundaries
- **CQRS** - Command Query Responsibility Segregation
- **API Versioning** - Support for multiple API versions
- **Authentication & Authorization** - JWT-based authentication
- **Caching** - Redis Master-Slave-Sentinel configuration
- **Message Queue** - RabbitMQ integration
- **Logging** - Structured logging with Seq
- **Rate Limiting** - API request throttling
- **Validation** - FluentValidation integration
- **Exception Handling** - Global exception handling middleware
- **Swagger/OpenAPI** - Interactive API documentation
- **Health Checks** - Service health monitoring
- **Docker Support** - Full containerization with Docker Compose

## 📋 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/)

## 🛠️ Technology Stack

| Category | Technology |
|----------|------------|
| **Framework** | .NET 9.0, ASP.NET Core |
| **Database** | SQL Server 2022 |
| **Caching** | Redis 7 (Master-Slave-Sentinel) |
| **Message Broker** | RabbitMQ 3 |
| **Logging** | Serilog, Seq |
| **ORM** | Entity Framework Core 9.0 |
| **Validation** | FluentValidation |
| **Containerization** | Docker, Docker Compose |

## 🚦 Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd CleanArchitechture
```

### 2. Configure Environment Variables

The `.env` file contains all necessary configuration:

```env
# SQL Server
SQL_SERVER_SA_PASSWORD=YourStrong@Passw0rd
SQL_SERVER_PORT=1434

# Redis
REDIS_MASTER_PORT=6379
REDIS_SLAVE_PORT=6380
REDIS_SENTINEL_PORT=26379

# RabbitMQ
RABBITMQ_USER=guest
RABBITMQ_PASSWORD=guest
RABBITMQ_PORT=5672
RABBITMQ_MANAGEMENT_PORT=15672

# Seq Logging
SEQ_PORT=5341

# API
API_PORT=5000
```

### 3. Run with Docker Compose

```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop all services
docker-compose down

# Stop and remove volumes
docker-compose down -v
```

### 4. Run Locally (Development)

```bash
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run API
cd src/presentation/App.API
dotnet run
```

## 🌐 Service Endpoints

| Service | URL | Credentials |
|---------|-----|-------------|
| **API** | http://localhost:5000 | - |
| **Swagger UI** | http://localhost:5000/swagger | - |
| **RabbitMQ Management** | http://localhost:15672 | guest / guest |
| **Seq Dashboard** | http://localhost:5341 | - |
| **SQL Server** | localhost,1434 | sa / YourStrong@Passw0rd |
| **Redis Master** | localhost:6379 | - |
| **Redis Slave** | localhost:6380 | - |
| **Redis Sentinel** | localhost:26379 | - |

## 🔧 Configuration

### Connection Strings

**Production (Docker):**
```json
{
  "ConnectionStrings": {
    "SqlServer": "Server=sqlserver,1433;Database=CleanArchDB;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;",
    "Redis": "redis-master:6379,redis-slave:6379,serviceName=mymaster,abortConnect=false"
  }
}
```

**Development (Local):**
```json
{
  "ConnectionStrings": {
    "SqlServer": "Server=localhost,1434;Database=CleanArchDB;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;",
    "Redis": "localhost:6379,localhost:6380,serviceName=mymaster,abortConnect=false"
  }
}
```

### JWT Settings

```json
{
  "JwtOptions": {
    "SecretKey": "your-super-secret-key-must-be-at-least-32-characters-long-for-security",
    "Issuer": "CleanArchitectureApp",
    "Audience": "CleanArchitectureAppUsers",
    "AccessTokenExpirationMinutes": 30,
    "RefreshTokenExpirationDays": 7
  }
}
```

## 🐳 Docker Services

### Infrastructure Services

#### SQL Server
- **Image**: mcr.microsoft.com/mssql/server:2022-latest
- **Port**: 1434:1433 (mapped to avoid conflicts)
- **Volume**: `sqlserver_data`
- **Health Check**: `sqlcmd` verification

#### Redis Master
- **Image**: redis:7-alpine
- **Port**: 6379:6379
- **Memory**: 256MB with LRU eviction
- **Persistence**: AOF enabled

#### Redis Slave
- **Image**: redis:7-alpine
- **Port**: 6380:6379
- **Replication**: Slave of redis-master
- **Health Check**: `redis-cli ping`

#### Redis Sentinel
- **Image**: redis:7-alpine
- **Port**: 26379:26379
- **Monitoring**: mymaster
- **Failover**: Automatic with 5s detection

#### RabbitMQ
- **Image**: rabbitmq:3-management-alpine
- **Ports**: 5672 (AMQP), 15672 (Management UI)
- **Default User**: guest/guest
- **Health Check**: `rabbitmq-diagnostics ping`

#### Seq
- **Image**: datalust/seq:latest
- **Ports**: 5341 (UI), 5342 (Ingestion)
- **Purpose**: Structured logging dashboard

### Application Service

#### API
- **Build**: Multi-stage Dockerfile
- **Port**: 5000:8080
- **Dependencies**: All infrastructure services must be healthy
- **Environment**: Production

## 📚 Project Structure

```
CleanArchitechture/
├── src/
│   ├── core/
│   │   ├── App.Domain/
│   │   │   ├── Entities/
│   │   │   ├── ValueObjects/
│   │   │   └── Interfaces/
│   │   └── App.Application/
│   │       ├── Features/
│   │       ├── DTOs/
│   │       ├── Validators/
│   │       └── Mappings/
│   ├── infrastructure/
│   │   ├── App.Persistence/
│   │   │   ├── Contexts/
│   │   │   ├── Configurations/
│   │   │   └── Repositories/
│   │   ├── App.Cache/
│   │   │   └── Services/
│   │   ├── App.Bus/
│   │   │   └── Consumers/
│   │   └── App.JWT/
│   │       └── Services/
│   └── presentation/
│       └── App.API/
│           ├── Controllers/
│           ├── Filters/
│           ├── Extensions/
│           ├── Dockerfile
│           └── Program.cs
├── test/
│   └── UnitTest/
├── docker-compose.yml
├── .env
├── .dockerignore
├── .gitignore
└── README.md
```

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true
```

## 📖 API Documentation

Once the application is running, access the Swagger UI at:
- **Development**: http://localhost:5000/swagger
- **Container**: http://localhost:5000/swagger

## 🔍 Monitoring & Logging

### Seq Structured Logging
All application logs are sent to Seq for structured querying and analysis:
```
http://localhost:5341
```

### Health Checks
Monitor service health:
```
GET /health
```

### RabbitMQ Management
Monitor message queues and consumers:
```
http://localhost:15672
Username: guest
Password: guest
```

## 🛡️ Security Features

- JWT Bearer Authentication
- Password hashing with secure algorithms
- HTTPS enforcement (configurable)
- CORS policy configuration
- Rate limiting to prevent abuse
- SQL injection protection via EF Core
- Input validation with FluentValidation

## 🔄 Database Migrations

```bash
# Add new migration
cd src/infrastructure/App.Persistence
dotnet ef migrations add MigrationName --startup-project ../../presentation/App.API

# Update database
dotnet ef database update --startup-project ../../presentation/App.API
```

## 🚀 Deployment

### Docker Deployment
```bash
# Build and deploy
docker-compose up -d --build

# Scale services (if needed)
docker-compose up -d --scale api=3
```

### Production Considerations
- Update `SQL_SERVER_SA_PASSWORD` in `.env`
- Configure proper JWT secret key
- Set up SSL certificates
- Configure appropriate memory limits for Redis
- Set up monitoring and alerting
- Implement backup strategy for SQL Server volumes

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the terms specified in [LICENSE.txt](LICENSE.txt).

## 📞 Support

For issues and questions:
- Create an issue in the repository
- Check existing documentation
- Review Docker logs: `docker-compose logs [service-name]`

## 🎯 Roadmap

- [ ] Add comprehensive unit and integration tests
- [ ] Implement API rate limiting per user
- [ ] Add OpenTelemetry for distributed tracing
- [ ] Implement CQRS with MediatR
- [ ] Add GraphQL support
- [ ] Kubernetes deployment manifests
- [ ] CI/CD pipeline configuration

---

**Built with ❤️ using Clean Architecture principles**
