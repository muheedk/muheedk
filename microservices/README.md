# E-Commerce Microservices (.NET 8)

A complete reference implementation of a .NET Core microservice architecture deployed on Azure/OpenShift Container Platform (OCP) with enterprise-grade CI/CD, security scanning, logging, and monitoring.

## Architecture Overview

```
┌──────────────┐     ┌──────────────────┐     ┌───────────────────┐
│  API Gateway │────▶│  Order Service   │────▶│   Kafka Broker    │
│  (YARP)      │     │  (Producer)      │     │                   │
└──────────────┘     └──────────────────┘     └─────────┬─────────┘
                                                        │
                     ┌──────────────────┐               │
                     │Inventory Service │◀──────────────┤ (order-created)
                     │(Consumer+Producer)│──────────────▶│ (inventory-reserved)
                     └──────────────────┘               │ (order-completed)
                                                        │
                     ┌──────────────────┐               │
                     │Notification Svc  │◀──────────────┘ (order-completed)
                     │  (Consumer)      │
                     └──────────────────┘
```

## Services

| Service | Role | Port | Kafka Topics |
|---------|------|------|--------------|
| **API Gateway** | Reverse proxy (YARP) | 5000 | — |
| **Order Service** | Creates orders, produces events | 5001 | Produces: `order-created` |
| **Inventory Service** | Reserves stock, processes orders | 5002 | Consumes: `order-created`, Produces: `inventory-reserved`, `order-completed` |
| **Notification Service** | Sends notifications | 5003 | Consumes: `order-completed` |

## Tech Stack

- **.NET 8** — Microservice APIs
- **Apache Kafka** — Event-driven messaging (producer/consumer pattern)
- **Docker / Docker Compose** — Containerization & local development
- **Kubernetes / OpenShift** — Orchestration & deployment
- **Helm** — Kubernetes package management
- **Harness** — CI/CD pipeline
- **SonarQube** — Code quality & static analysis
- **Checkmarx** — SAST (Static Application Security Testing)
- **Black Duck** — SCA (Software Composition Analysis)
- **Splunk** — Centralized logging (via Serilog + HEC)
- **AppDynamics** — APM (Application Performance Monitoring)

## Quick Start (Local Development)

```bash
# Start all services with Kafka infrastructure
cd microservices
docker-compose up -d

# With monitoring stack (Splunk)
docker-compose -f docker-compose.yml -f docker-compose.monitoring.yml up -d

# View Kafka UI
open http://localhost:8090

# Test the flow
curl -X POST http://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
    "customerEmail": "customer@example.com",
    "items": [
      {
        "productId": "11111111-1111-1111-1111-111111111111",
        "productName": "Laptop",
        "quantity": 1,
        "unitPrice": 999.99
      }
    ]
  }'
```

## Project Structure

```
microservices/
├── src/
│   ├── ApiGateway/          # YARP reverse proxy
│   ├── OrderService/        # Order management (Kafka producer)
│   ├── InventoryService/    # Stock management (Kafka consumer + producer)
│   ├── NotificationService/ # Notifications (Kafka consumer)
│   └── Shared/              # Common models, Kafka infrastructure
├── deploy/
│   ├── kubernetes/          # Raw K8s/OCP manifests
│   └── helm/                # Helm chart for deployment
├── pipeline/
│   ├── harness/             # Harness CI/CD pipeline definition
│   ├── sonar/               # SonarQube configuration
│   ├── checkmarx/           # Checkmarx SAST config
│   └── blackduck/           # Black Duck SCA config
├── monitoring/
│   ├── splunk/              # Splunk HEC config & dashboards
│   └── appdynamics/         # AppDynamics agent configuration
├── docker-compose.yml       # Local development infrastructure
└── docker-compose.monitoring.yml  # Optional monitoring stack
```

## CI/CD Pipeline (Harness)

The pipeline (`pipeline/harness/pipeline.yaml`) includes:

1. **Build & Test** — Restore, build, run unit tests with coverage
2. **Security Scans** — SonarQube, Checkmarx SAST, Black Duck SCA (parallel)
3. **Docker Build** — Build & push images to Azure Container Registry
4. **Deploy Dev** — Rolling deployment to dev OCP cluster
5. **Deploy Prod** — Manual approval gate + rolling deployment

## Kafka Event Flow

```
Order Created → [order-created topic]
    → Inventory Service consumes
        → Reserves stock
        → Produces [inventory-reserved]
        → Produces [order-completed] (success/fail)
            → Notification Service consumes
                → Sends email notification
```

## Deployment (Azure/OpenShift)

```bash
# Using Helm
helm install ecommerce deploy/helm/ecommerce-microservices/ \
  --namespace ecommerce \
  --set global.registry=myacr.azurecr.io \
  --set appdynamics.controllerHost=my-controller.saas.appdynamics.com

# Using kubectl (raw manifests)
kubectl apply -f deploy/kubernetes/
```

## Monitoring

- **Splunk**: Structured JSON logs via Serilog → Splunk HEC
- **AppDynamics**: .NET Core profiler agent for distributed tracing & BT detection
- **Health checks**: Each service exposes `/health` endpoint

## Security Scanning

- **SonarQube**: Code quality gates (bugs, code smells, coverage)
- **Checkmarx**: SAST vulnerabilities (zero high findings policy)
- **Black Duck**: Open-source license compliance & known CVEs
