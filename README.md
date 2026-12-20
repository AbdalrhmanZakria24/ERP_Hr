
# HR Management & ERP System

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Architecture](https://img.shields.io/badge/Architecture-Microservices-blue)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)
![RabbitMQ](https://img.shields.io/badge/Messaging-RabbitMQ-orange)
![Redis](https://img.shields.io/badge/Cache-Redis-red)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED)

## Overview

A multi-tenant HR management and ERP platform built using ASP.NET Core and distributed microservices architecture.

The system focuses on modularity, maintainability, secure authentication, asynchronous communication, and independent service responsibilities.

## Microservices

| Service | Responsibility |
| --- | --- |
| Identity | Authentication and authorization |
| Tenant | Tenant and organization management |
| Employee | Employee management |
| Attendance | Employee attendance tracking |
| Leave | Leave management |
| Notification | System notifications |
| API Gateway | Centralized API routing |

## System Architecture

```mermaid
flowchart TD
    Client[Client Application] --> Gateway[API Gateway - YARP]

    Gateway --> Identity[Identity Service]
    Gateway --> Tenant[Tenant Service]
    Gateway --> Employee[Employee Service]
    Gateway --> Attendance[Attendance Service]
    Gateway --> Leave[Leave Service]
    Gateway --> Notification[Notification Service]

    Identity <--> MQ[RabbitMQ]
    Tenant <--> MQ
    Employee <--> MQ
    Attendance <--> MQ
    Leave <--> MQ
    Notification <--> MQ

    Gateway --> Redis[(Redis)]

    Identity --> DB[(SQL Server)]
    Tenant --> DB
    Employee --> DB
    Attendance --> DB
    Leave --> DB
    Notification --> DB
```

Each business microservice has its own database configuration.

## Technical Highlights

- Clean Architecture and separation of concerns
- CQRS using MediatR
- SOLID principles and dependency injection
- Domain-driven design concepts
- RabbitMQ and event-driven communication
- ASP.NET Core Identity and JWT authentication
- Role-based authorization and multi-tenancy
- Redis distributed caching
- Centralized API routing using YARP
- Request validation using FluentValidation
- Entity Framework Core with SQL Server
- Docker and Docker Compose

## Technology Stack

| Category | Technologies |
| --- | --- |
| Backend | C#, .NET 10, ASP.NET Core |
| Database | SQL Server, Entity Framework Core |
| Messaging | RabbitMQ |
| Caching | Redis |
| API Gateway | YARP Reverse Proxy |
| Application Layer | CQRS, MediatR, FluentValidation |
| API Documentation | OpenAPI, Swagger, Scalar |
| Containerization | Docker, Docker Compose |

## Repository Structure

```text
ERP_Hr/
├── ApiGateway/
├── Attendance/
├── BuildingBlocks.Messaging/
├── Employee/
├── Identity/
├── Kernel/
├── Leave/
├── Notification/
├── TenantServisce/
├── ERP_Hr/
├── ERP_Hr.slnx
└── docker-compose.yml
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker and Docker Compose
- Git

### Clone the Repository

```bash
git clone https://github.com/AbdalrhmanZakria24/ERP_Hr.git
cd ERP_Hr
```

Configure local development credentials and connection strings before starting the containers.

```bash
docker compose up --build -d
```

### Development Ports

| Service | Port |
| --- | --- |
| API Gateway | 32794 |
| Identity | 32792 |
| Leave | 32790 |
| Attendance | 32788 |
| Employee | 32786 |
| Tenant | 32784 |
| Notification | 32782 |
| RabbitMQ Management | 15672 |

## Author

**Abdalrhman Mohamed Zakaria**

.NET Backend Developer

[Portfolio](https://abdalrhmanzakria24.github.io/abdalrhman-portfolio/) | [GitHub](https://github.com/AbdalrhmanZakria24)
