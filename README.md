# Agentic Commerce with .NET Aspire and Azure

This repository documents the step-by-step development of an e-commerce platform built with the Microsoft ecosystem, starting from a small commerce application and gradually evolving toward an event-driven, agentic architecture on Azure.

The project is intentionally developed in small increments. Each stage introduces one architectural capability at a time so that the reasoning behind the design remains visible alongside the implementation.

## Project Goal

The long-term objective is to build an e-commerce platform where AI agents operate primarily in the backend.

Rather than exposing a conversational shopping assistant, agents will react to commerce and customer signals such as:

* cart abandonment
* customer retention opportunities
* marketing opportunities
* customer-support events
* merchandising signals

Agents will be responsible for reasoning and proposing actions, while deterministic services and governance policies remain responsible for authorization and execution.

The intended long-term flow is:

```text
Customer activity
        │
        ▼
Commerce platform
        │
        ▼
Events and signals
        │
        ▼
Agentic backend
        │
        ▼
Governance
        │
        ▼
Business actions
```

## Current Stage

The project is currently at the foundation stage.

Implemented so far:

* .NET 10
* .NET Aspire
* Aspire AppHost
* Blazor web frontend
* ASP.NET Core API service
* Aspire Service Defaults
* Azure SQL resource modeled through Aspire
* local SQL Server container for development
* Entity Framework Core SQL Server integration
* initial commerce database configuration

Aspire is used as the application orchestration layer so that local development and the future Azure architecture can share the same logical resource model.

## Technology Stack

### Application

* C#
* .NET 10
* ASP.NET Core
* Blazor
* Entity Framework Core

### Local orchestration

* .NET Aspire
* Aspire Dashboard
* Docker

### Azure target architecture

The platform will gradually introduce:

* Azure SQL Database
* Azure Service Bus
* Microsoft Foundry
* Microsoft Entra ID / Managed Identity
* Azure Communication Services
* Azure Container Apps
* Azure Monitor
* Application Insights
* Azure Key Vault
* Azure Cosmos DB
* Azure Event Hubs
* Microsoft Agent 365
* Azure API Management
* Private networking
* centralized customer intelligence
* agent governance and policy enforcement

## Architecture Principles

Several architectural boundaries are being maintained from the beginning.

### Commerce remains deterministic

Products, carts, orders, inventory, payments, and other transactional operations remain controlled by commerce services.

AI agents will not become the system of record.

### Agents reason, services execute

An agent may propose an action such as a retention intervention.

The actual operation must pass through deterministic business and governance rules before execution.

```text
Agent
   │
   ▼
Action proposal
   │
   ▼
Governance
   │
   ▼
Approved command
   │
   ▼
Commerce service
```

### Privacy by design

Customer information used by future agents will be minimized according to purpose.

Direct customer identity and sensitive transactional information should not automatically become part of model context.

The architecture will be designed with GDPR and EU AI Act considerations in mind as the customer-intelligence and agent layers are introduced.

## Development Roadmap

The project will evolve incrementally.

```text
01 — Aspire foundation
02 — Azure SQL and EF Core
03 — Product catalog
04 — Shopping cart
05 — Customer model
06 — Checkout and orders
07 — Commerce events
08 — Azure Service Bus
09 — Cart abandonment detection
10 — Microsoft Foundry integration
11 — Retention Agent
12 — Governance layer
13 — Communication worker
14 — Customer intelligence
15 — Cosmos DB
16 — Event Hubs
17 — Enterprise identity and security
18 — Observability
19 — Azure deployment
20 — Enterprise hardening
```

## Repository Structure

```text
AgenticCommerce/
│
├── AgenticCommerce.AppHost/
│   └── Aspire distributed application definition
│
├── AgenticCommerce.ApiService/
│   └── Commerce backend API
│
├── AgenticCommerce.ServiceDefaults/
│   └── OpenTelemetry, health checks and service defaults
│
├── AgenticCommerce.Web/
│   └── Blazor storefront
│
├── docs/
│   ├── architecture/
│   └── blog/
│
└── README.md
```

## Running the Project

Prerequisites:

* .NET 10 SDK
* Aspire CLI
* Docker Desktop
* Visual Studio Code
* C# Dev Kit
* Aspire VS Code extension

Clone the repository:

```bash
git clone https://github.com/YOUR-USERNAME/agentic-commerce-aspire.git
cd agentic-commerce-aspire
```

Start Docker Desktop.

Then run:

```bash
aspire run
```

Aspire will start the distributed application and expose the Aspire Dashboard.

The dashboard can be used to inspect:

* resources
* application state
* endpoints
* logs
* distributed traces
* metrics
* dependencies

## Documentation

Architectural decisions and implementation notes will be documented alongside the source code.

The project will primarily reference official Microsoft documentation, including:

* Aspire documentation
* Microsoft Learn
* Azure Architecture Center
* Azure Well-Architected Framework
* Microsoft Foundry documentation

The goal is not only to produce a working application, but to preserve the reasoning behind each architectural decision.



