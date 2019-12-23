# Invoice Management API - ASP.NET Core 3.1 (2020)

## Project Overview

Multi-tenant SaaS invoice management system built with ASP.NET Core 3.1 for managing invoices, customers, and payments across multiple organizations. The system provides RESTful APIs with real-time updates via SignalR, PDF generation, Azure integration, and full multi-tenancy support.

## Architecture

**Clean Architecture with Multi-Tenancy**

```
                    ┌─────────────────────────┐
                    │   API Layer (Web)       │
                    │  Controllers, SignalR   │
                    └───────────┬─────────────┘
                                │
                    ┌───────────▼─────────────┐
                    │  Application Layer      │
                    │  Services, DTOs         │
                    └───────────┬─────────────┘
                                │
                    ┌───────────▼─────────────┐
                    │  Domain Layer           │
                    │  Entities, Interfaces   │
                    └───────────┬─────────────┘
                                │
                    ┌───────────▼─────────────┐
                    │  Infrastructure Layer   │
                    │  EF Core, Repositories  │
                    └─────────────────────────┘
```

## Technology Stack

| Component      | Technology            | Version |
| -------------- | --------------------- | ------- |
| Framework      | ASP.NET Core          | 3.1 LTS |
| Language       | C#                    | 8.0     |
| ORM            | Entity Framework Core | 3.1     |
| Database       | Azure SQL Database    | 12.0    |
| Cache          | Azure Redis Cache     | 6.0     |
| Storage        | Azure Blob Storage    | 12.0    |
| Real-time      | SignalR               | 1.1     |
| Authentication | JWT Bearer            | -       |
| API Docs       | Swagger/OpenAPI       | 5.0     |
| Logging        | Serilog               | 2.9     |
| PDF Generation | iTextSharp            | 5.5     |
| Mapping        | AutoMapper            | 9.0     |
| Validation     | FluentValidation      | 8.6     |
| Testing        | xUnit, Moq            | -       |

## Project Structure

```
InvoiceAPI/
├── InvoiceAPI.Domain/              # Domain Layer
│   ├── Entities/
│   │   ├── Invoice.cs
│   │   ├── InvoiceItem.cs
│   │   ├── Customer.cs
│   │   ├── Payment.cs
│   │   └── Tenant.cs
│   └── Interfaces/
│       ├── IRepository.cs
│       └── IUnitOfWork.cs
│
├── InvoiceAPI.Application/         # Application Layer
│   ├── DTOs/
│   │   ├── InvoiceDto.cs
│   │   ├── CustomerDto.cs
│   │   └── PaymentDto.cs
│   ├── Services/
│   │   ├── InvoiceService.cs
│   │   ├── PaymentService.cs
│   │   ├── PdfGenerationService.cs
│   │   └── TenantService.cs
│   ├── Validators/
│   │   ├── InvoiceValidator.cs
│   │   └── CustomerValidator.cs
│   └── Mappings/
│       └── MappingProfile.cs
│
├── InvoiceAPI.Infrastructure/      # Infrastructure Layer
│   ├── Data/
│   │   ├── InvoiceDbContext.cs
│   │   ├── Repository.cs
│   │   └── UnitOfWork.cs
│   ├── Migrations/
│   └── Services/
│       ├── AzureBlobService.cs
│       └── CacheService.cs
│
├── InvoiceAPI.Web/                 # Presentation Layer
│   ├── Controllers/
│   │   ├── InvoicesController.cs
│   │   ├── CustomersController.cs
│   │   └── PaymentsController.cs
│   ├── Middleware/
│   │   ├── MultiTenancyMiddleware.cs
│   │   ├── ExceptionHandlingMiddleware.cs
│   │   └── RequestLoggingMiddleware.cs
│   ├── Hubs/
│   │   └── InvoiceHub.cs
│   ├── Startup.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── InvoiceAPI.Tests/               # Unit Tests
│   ├── ServiceTests/
│   └── ControllerTests/
│
├── Dockerfile                      # Docker Configuration
├── azure-pipelines.yml            # Azure DevOps CI/CD
└── README.md
```

## Core Features

### 1. Multi-Tenancy

- Tenant isolation via TenantId discriminator
- Tenant context resolution from JWT claims
- Automatic tenant filtering in queries
- Tenant-specific configuration

### 2. Invoice Management

- Create, update, delete invoices
- Invoice versioning and history
- Invoice status workflow (Draft → Sent → Paid → Void)
- Line item management
- Tax and discount calculations
- Due date tracking

### 3. Customer Management

- Customer CRUD operations
- Customer credit limit tracking
- Outstanding balance calculation
- Payment history
- Customer statements

### 4. Payment Processing

- Record payments against invoices
- Partial payment support
- Payment allocation logic
- Payment method tracking (Credit Card, Bank Transfer, Cash, Check)
- Refund processing

### 5. PDF Generation

- Invoice PDF generation with logo and branding
- Email PDF attachments
- Store PDFs in Azure Blob Storage
- Custom invoice templates

### 6. Real-time Updates

- SignalR hub for live invoice updates
- Notify clients when invoice status changes
- Real-time payment notifications
- Dashboard live statistics

### 7. Reporting & Analytics

- Revenue reports by period
- Aging reports (30/60/90 days)
- Customer payment trends
- Tax summaries

## Database Schema

### Core Tables

**Tenants** - Organization/company records

- TenantId (PK, UNIQUEIDENTIFIER)
- Name, Domain, IsActive
- SubscriptionPlan, SubscriptionExpiryDate
- CreatedAt, UpdatedAt

**Customers** - Customer records (tenant-scoped)

- CustomerId (PK, INT)
- TenantId (FK)
- CustomerCode, Name, Email, Phone
- BillingAddress, ShippingAddress (JSON)
- CreditLimit, OutstandingBalance
- IsActive, CreatedAt, UpdatedAt

**Invoices** - Invoice headers (tenant-scoped)

- InvoiceId (PK, INT)
- TenantId (FK), CustomerId (FK)
- InvoiceNumber (unique per tenant)
- InvoiceDate, DueDate
- SubTotal, TaxAmount, DiscountAmount, TotalAmount
- AmountPaid, BalanceDue
- Status (Draft, Sent, Paid, PartiallyPaid, Overdue, Void)
- Notes, Terms, PdfUrl
- CreatedBy, CreatedAt, UpdatedAt

**InvoiceItems** - Invoice line items

- InvoiceItemId (PK, INT)
- InvoiceId (FK)
- Description, Quantity, UnitPrice
- LineTotal, TaxRate, TaxAmount
- DiscountPercentage, DiscountAmount

**Payments** - Payment transactions (tenant-scoped)

- PaymentId (PK, INT)
- TenantId (FK), CustomerId (FK), InvoiceId (FK)
- PaymentNumber, PaymentDate
- PaymentAmount, PaymentMethod
- ReferenceNumber, Notes
- CreatedBy, CreatedAt

## API Endpoints

### Authentication

```
POST   /api/auth/login              # Authenticate user, get JWT token
POST   /api/auth/register           # Register new tenant/user
POST   /api/auth/refresh            # Refresh JWT token
```

### Invoices

```
GET    /api/invoices                # Get all invoices (paginated, filtered)
GET    /api/invoices/{id}           # Get invoice by ID
POST   /api/invoices                # Create new invoice
PUT    /api/invoices/{id}           # Update invoice
DELETE /api/invoices/{id}           # Delete invoice (soft delete)
PUT    /api/invoices/{id}/send      # Mark invoice as sent
PUT    /api/invoices/{id}/void      # Void invoice
GET    /api/invoices/{id}/pdf       # Download invoice PDF
POST   /api/invoices/{id}/email     # Email invoice to customer
GET    /api/invoices/overdue        # Get overdue invoices
GET    /api/invoices/statistics     # Get invoice statistics
```

### Customers

```
GET    /api/customers               # Get all customers (paginated)
GET    /api/customers/{id}          # Get customer by ID
POST   /api/customers               # Create new customer
PUT    /api/customers/{id}          # Update customer
DELETE /api/customers/{id}          # Delete customer
GET    /api/customers/{id}/invoices # Get customer invoices
GET    /api/customers/{id}/payments # Get customer payments
GET    /api/customers/{id}/balance  # Get customer balance
```

### Payments

```
GET    /api/payments                # Get all payments (paginated)
GET    /api/payments/{id}           # Get payment by ID
POST   /api/payments                # Record new payment
PUT    /api/payments/{id}           # Update payment
DELETE /api/payments/{id}           # Delete payment
GET    /api/payments/invoice/{id}   # Get payments for invoice
```

### Reports

```
GET    /api/reports/revenue         # Revenue report by period
GET    /api/reports/aging           # Accounts receivable aging
GET    /api/reports/tax-summary     # Tax summary report
GET    /api/reports/customer-sales  # Customer sales report
```

### Tenants (Admin only)

```
GET    /api/tenants                 # Get all tenants
GET    /api/tenants/{id}            # Get tenant by ID
POST   /api/tenants                 # Create new tenant
PUT    /api/tenants/{id}            # Update tenant
PUT    /api/tenants/{id}/activate   # Activate tenant
PUT    /api/tenants/{id}/deactivate # Deactivate tenant
```

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:invoiceapi.database.windows.net,1433;Database=InvoiceDB;User ID=sqladmin;Password=***;Encrypt=True;TrustServerCertificate=False;",
    "RedisCache": "invoiceapi.redis.cache.windows.net:6380,password=***,ssl=True,abortConnect=False"
  },
  "AzureStorage": {
    "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=invoiceapistorage;AccountKey=***;EndpointSuffix=core.windows.net",
    "ContainerName": "invoices"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyForJWT2020Invoice",
    "Issuer": "https://api.invoiceapp.com",
    "Audience": "https://invoiceapp.com",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "AllowedHosts": "*",
  "Cors": {
    "AllowedOrigins": [
      "https://app.invoiceapp.com",
      "https://admin.invoiceapp.com"
    ]
  }
}
```

## Multi-Tenancy Implementation

### Tenant Context Resolution

```csharp
// Middleware extracts TenantId from JWT claims
public class MultiTenancyMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        var tenantId = context.User.FindFirst("TenantId")?.Value;
        if (!string.IsNullOrEmpty(tenantId))
        {
            context.Items["TenantId"] = Guid.Parse(tenantId);
        }
        await _next(context);
    }
}

// Global query filter automatically filters by tenant
modelBuilder.Entity<Invoice>().HasQueryFilter(
    i => i.TenantId == _currentTenant.TenantId
);
```

## Authentication & Authorization

### JWT Authentication

- JWT tokens issued on login with tenant claims
- Token includes: UserId, TenantId, Email, Roles
- Refresh token mechanism for better UX
- Role-based authorization (Admin, User, ReadOnly)

### Sample JWT Payload

```json
{
  "sub": "user123",
  "email": "john@company.com",
  "tenantId": "550e8400-e29b-41d4-a716-446655440000",
  "role": "Admin",
  "exp": 1609459200
}
```

## Real-time Features (SignalR)

### Invoice Hub

```csharp
public class InvoiceHub : Hub
{
    // Client -> Server
    public async Task JoinTenantGroup(string tenantId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, tenantId);
    }

    // Server -> Clients
    public async Task NotifyInvoiceCreated(InvoiceDto invoice)
    {
        await Clients.Group(invoice.TenantId).SendAsync("InvoiceCreated", invoice);
    }
}
```

### Client Usage

```javascript
const connection = new signalR.HubConnectionBuilder()
  .withUrl("/hubs/invoice")
  .build();

connection.on("InvoiceCreated", (invoice) => {
  console.log("New invoice created:", invoice);
});

await connection.start();
await connection.invoke("JoinTenantGroup", tenantId);
```

## Docker Configuration

### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build
WORKDIR /src
COPY ["InvoiceAPI.Web/InvoiceAPI.Web.csproj", "InvoiceAPI.Web/"]
RUN dotnet restore "InvoiceAPI.Web/InvoiceAPI.Web.csproj"
COPY . .
WORKDIR "/src/InvoiceAPI.Web"
RUN dotnet build "InvoiceAPI.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "InvoiceAPI.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InvoiceAPI.Web.dll"]
```

## Azure DevOps CI/CD Pipeline

### azure-pipelines.yml

```yaml
trigger:
  branches:
    include:
      - main
      - develop

pool:
  vmImage: "ubuntu-latest"

variables:
  buildConfiguration: "Release"
  azureSubscription: "InvoiceAPI-ServiceConnection"
  webAppName: "invoiceapi-prod"

stages:
  - stage: Build
    jobs:
      - job: BuildJob
        steps:
          - task: UseDotNet@2
            inputs:
              version: "3.1.x"

          - task: DotNetCoreCLI@2
            displayName: "Restore NuGet Packages"
            inputs:
              command: "restore"
              projects: "**/*.csproj"

          - task: DotNetCoreCLI@2
            displayName: "Build Solution"
            inputs:
              command: "build"
              projects: "**/*.csproj"
              arguments: "--configuration $(buildConfiguration)"

          - task: DotNetCoreCLI@2
            displayName: "Run Unit Tests"
            inputs:
              command: "test"
              projects: "**/*Tests.csproj"
              arguments: '--configuration $(buildConfiguration) --collect:"Code Coverage"'

          - task: DotNetCoreCLI@2
            displayName: "Publish Application"
            inputs:
              command: "publish"
              publishWebProjects: true
              arguments: "--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)"
              zipAfterPublish: true

          - task: PublishBuildArtifacts@1
            displayName: "Publish Artifacts"
            inputs:
              PathtoPublish: "$(Build.ArtifactStagingDirectory)"
              ArtifactName: "drop"

  - stage: Deploy
    dependsOn: Build
    condition: and(succeeded(), eq(variables['Build.SourceBranch'], 'refs/heads/main'))
    jobs:
      - deployment: DeployToAzure
        environment: "Production"
        strategy:
          runOnce:
            deploy:
              steps:
                - task: AzureWebApp@1
                  displayName: "Deploy to Azure App Service"
                  inputs:
                    azureSubscription: "$(azureSubscription)"
                    appName: "$(webAppName)"
                    package: "$(Pipeline.Workspace)/drop/*.zip"

                - task: AzureAppServiceManage@0
                  displayName: "Restart App Service"
                  inputs:
                    azureSubscription: "$(azureSubscription)"
                    Action: "Restart Azure App Service"
                    WebAppName: "$(webAppName)"
```

## Security Best Practices

### Data Protection

- All sensitive data encrypted at rest (Azure SQL TDE)
- Sensitive configuration stored in Azure Key Vault
- HTTPS enforced with HSTS
- CORS configured for specific origins only

### Input Validation

- FluentValidation for DTO validation
- SQL injection prevention via parameterized queries (EF Core)
- XSS prevention via output encoding
- Rate limiting on API endpoints

### Authentication & Authorization

- JWT with short expiration (60 minutes)
- Refresh tokens with rotation
- Role-based access control (RBAC)
- Claims-based authorization for fine-grained control

## Performance Optimization

### Caching Strategy

- Redis distributed cache for frequently accessed data
- Response caching for GET endpoints
- Cache invalidation on data changes
- Sliding expiration for active data

### Database Optimization

- Proper indexing on foreign keys and filter columns
- Connection pooling enabled
- Async/await throughout for non-blocking I/O
- Pagination for large result sets
- Select only required columns (projection)

### API Optimization

- gzip compression enabled
- Minimal API surface (DTOs, not entities)
- Batch operations support
- Background jobs for long-running tasks (PDF generation, email)

## Monitoring & Logging

### Application Insights

- Request/response logging
- Exception tracking
- Performance metrics
- Custom events for business metrics
- Dependency tracking (SQL, Redis, Blob Storage)

### Serilog Configuration

```csharp
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentName()
    .WriteTo.Console()
    .WriteTo.ApplicationInsights(TelemetryConfiguration.Active, TelemetryConverter.Traces)
    .CreateLogger();
```

## Testing

### Unit Tests (xUnit)

- Service layer tests with mocked repositories
- Controller tests with mocked services
- Validator tests for business rules
- Coverage target: 80%+

### Integration Tests

- In-memory database tests
- API endpoint tests with TestServer
- Authentication/authorization tests

### Sample Test

```csharp
[Fact]
public async Task CreateInvoice_ValidData_ReturnsCreatedInvoice()
{
    // Arrange
    var mockRepo = new Mock<IInvoiceRepository>();
    var service = new InvoiceService(mockRepo.Object);
    var dto = new CreateInvoiceDto { /* ... */ };

    // Act
    var result = await service.CreateInvoiceAsync(dto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(dto.CustomerId, result.CustomerId);
}
```

## Installation & Setup

### Prerequisites

- .NET Core 3.1 SDK
- Azure SQL Database
- Azure Redis Cache
- Azure Blob Storage account
- Visual Studio 2019 or VS Code

### Local Development Setup

```bash
# Clone repository
git clone https://github.com/company/invoice-api.git
cd invoice-api

# Update connection strings in appsettings.Development.json

# Restore packages
dotnet restore

# Apply database migrations
dotnet ef database update --project InvoiceAPI.Infrastructure

# Run application
dotnet run --project InvoiceAPI.Web

# Access Swagger UI
open https://localhost:5001/swagger
```

### Production Deployment

```bash
# Build Docker image
docker build -t invoiceapi:1.0 .

# Push to Azure Container Registry
az acr login --name invoiceapiregistry
docker tag invoiceapi:1.0 invoiceapiregistry.azurecr.io/invoiceapi:1.0
docker push invoiceapiregistry.azurecr.io/invoiceapi:1.0

# Deploy to Azure App Service
az webapp create --resource-group InvoiceAPI-RG --plan InvoiceAPI-Plan --name invoiceapi-prod --deployment-container-image-name invoiceapiregistry.azurecr.io/invoiceapi:1.0
```

## Future Enhancements

- Recurring invoices and subscriptions
- Multi-currency support
- Payment gateway integration (Stripe, PayPal)
- Email templates with customization
- Mobile app (Xamarin.Forms)
- Advanced reporting with charts
- Invoice approval workflow
- Integration with accounting systems (QuickBooks, Xero)
- OCR for expense receipt scanning
- E-invoicing compliance (EU, Latin America)

## Team

- **Architects**: 2
- **Backend Developers**: 4 (C# .NET Core)
- **Frontend Developer**: 2 (Angular/React)
- **DevOps Engineers**: 1
- **QA Engineers**: 2
- **Product Owner**: SaaS Business Analyst

## License

Proprietary - SaaS Company Internal Use Only

---

**Last Updated**: November 2025  
**Version**: 3.1.0  
**Status**: Production - Multi-tenant SaaS Platform
