# AarogyaCare Hospital Management System

AarogyaCare is the user-facing name for this healthcare platform. The codebase is in staged migration: Reporting now exposes hospital records and synthetic demo encounters, while Data and AI still contain legacy financial-reporting behavior. This is not yet the complete target healthcare microservices platform.

The .NET solution and namespaces retain the internal `FinDavos` name during migration; the Angular product UI uses AarogyaCare branding.

## Target architecture

- Angular frontend and YARP API Gateway.
- Separate ASP.NET Core services and databases for Identity, Organization, Patient, Appointment, Clinical, Admission, ICU, Operation Theatre, Nursing, Laboratory, Radiology, Pharmacy, Billing, Insurance, Emergency, Ambulance, Staff, Inventory, Facilities, Patient Portal, Telemedicine, Reporting, Notification, and Healthcare AI.
- Each service owns its API contracts, Domain, Application, Infrastructure, migrations, and database.
- Inter-service data access uses secured APIs or versioned asynchronous events; direct database sharing and cross-service foreign keys are prohibited.
- RabbitMQ is the initial event broker. OpenTelemetry, outbox/inbox processing, idempotency, retries, dead-letter handling, and deployment automation are introduced incrementally.

## Current migration phase

IdentityService is first. It has its own IdentityDB and is being extended with healthcare roles and auditable access grants scoped by hospital, optional branch/department, and optional patient. Production OIDC remains delegated to Okta. Identity's access grants are not sufficient by themselves: every consuming service must validate those scopes before serving its own data.

The remaining architecture, sequence, and phase acceptance criteria are in [ARCHITECTURE_MIGRATION.md](./ARCHITECTURE_MIGRATION.md). Current implementation status and open Identity validation work are tracked in [IMPLEMENTATION_SUMMARY.md](./IMPLEMENTATION_SUMMARY.md).

The prioritized, issue-by-issue remediation checklist is in [HEALTHCARE_ISSUES_AND_FIX_PLAN.md](./HEALTHCARE_ISSUES_AND_FIX_PLAN.md).

## Local backend validation

```bash
cd backend
dotnet restore FinDavos.slnx
dotnet build FinDavos.slnx --no-restore
dotnet test FinDavos.slnx --no-build
```

Provide database connection strings, Okta settings, AI credentials, and other secrets through environment-specific configuration or a secrets manager. Never commit credentials to appsettings files.

## Deployment

Docker Compose remains the local development target. Kubernetes, independent service pipelines, production secrets management, centralized monitoring, and rollback automation are planned platform phases, not yet complete.
