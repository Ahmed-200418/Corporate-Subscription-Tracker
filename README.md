# 📊 Corporate Expense & Subscription Tracker (CorpTracker)

Welcome to the **Corporate Expense & Subscription Tracker** (CorpTracker), a robust, enterprise-grade financial management platform designed to track corporate expenses, monitor software-as-a-service (SaaS) subscriptions, and optimize organization-wide spending. 

This system is built following the principles of **Clean Architecture** and **Domain-Driven Design (DDD)**, leveraging the power of **.NET 8**, **ASP.NET Core**, **Entity Framework Core**, **MediatR (CQRS)**, and **Blazor Server (Interactive Server Mode)**.

---

## 🏗️ System Architecture

CorpTracker is built using **Clean Architecture** to ensure that the core business logic remains independent of external frameworks, databases, and UI components. The system is split into four distinct layers:

```mermaid
graph TD
    subgraph Web ["Web & Presentation Layer (Blazor, Controllers, Program.cs)"]
        UI["Blazor Pages & Components"]
        API["REST Controllers"]
        Swagger["Swagger UI / OpenAPI"]
    end

    subgraph Infrastructure ["Infrastructure Layer (Data & Services)"]
        EF["Entity Framework Core (SQL Server)"]
        BG["Background Services (Hosted Jobs)"]
        Email["Email Notification Service"]
        Identity["Cookie Auth & Claims Manager"]
    end

    subgraph Application ["Application Layer (CQRS Features)"]
        MediatR["MediatR Pipeline"]
        Features["Commands & Queries (CQRS)"]
        Interfaces["Abstractions (IApplicationDbContext, IEmailService, etc.)"]
        DTOs["Data Transfer Objects (DTOs)"]
    end

    subgraph Domain ["Domain Layer (Core Logic)"]
        Entities["Domain Entities (User, Expense, Subscription, etc.)"]
        Enums["Domain Enums (BillingCycle, Statuses, Roles)"]
        Base["Base/Auditable Entities & Interface Types"]
    end

    %% Dependencies flow direction: outer layers depend on inner layers
    Web --> Application
    Infrastructure --> Application
    Application --> Domain
    Web -.-> Infrastructure
```

### 1. [Domain](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain) (Core Domain Models)
Contains the enterprise business models, domain enums, and base abstractions. It has **zero dependencies** on external packages, libraries, or other layers of the project.
*   **Entities**: [User](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/User.cs), [Expense](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/Expense.cs), [Subscription](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/Subscription.cs), [Department](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/Department.cs), [Vendor](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/Vendor.cs), [CostCenter](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/CostCenter.cs), and [AuditLog](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Entities/AuditLog.cs).
*   **Common Interfaces**: [ISoftDelete](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Common/ISoftDelete.cs) and abstractions like [AuditableEntity](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Domain/Common/AuditableEntity.cs).

### 2. [Application](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Application) (Business Logic & Use Cases)
Contains the application's business rules and acts as the mediator between the Domain and Web/Infrastructure. 
*   **CQRS Features**: Orchestrated via [MediatR](https://github.com/jbogard/MediatR). Separated into logical commands and queries under the `Features/` folder (e.g., `CreateExpenseCommand`, `GetDashboardStatsQuery`).
*   **Interfaces**: Declares standard ports like `IApplicationDbContext`, `INotificationService`, and `IEmailService` implemented in the Infrastructure layer.
*   **DTOs**: Lightweight structures for transmitting UI-safe and serialized data.

### 3. [Infrastructure](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Infrastructure) (Persistence, Cross-Cutting Services)
Implements all external adapters, database mapping, and hosted background processes.
*   **Persistence**: [ApplicationDbContext](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Infrastructure/Persistence/ApplicationDbContext.cs) handles EF Core configuration for SQL Server LocalDB, automatic Auditing, and Soft Delete execution.
*   **Background Jobs**: Houses the [RenewalAlertJob](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Infrastructure/BackgroundJobs/RenewalAlertJob.cs) that runs on a daily schedule to evaluate renewal deadlines.
*   **Services**: Implementations of email dispatchers, in-memory real-time user notification pipelines, and authentication claims mapping.

### 4. [Web](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Web) (Blazor Frontend & Web API UI)
The entry point of the application containing the routing configuration, API controllers, and the interactive Blazor interface.
*   **UI Components**: High-fidelity Blazor pages for dashboard analytics, settings configuration, department budgets, and user controls.
*   **Web API**: REST endpoints exposing services to external applications, integrated with Swagger.
*   **Middleware**: Configures security pipelines, global exception handlers, and Cookie Authentication.

---

## 🗄️ Database Schema & Entities

The system maps data entities to a relational database using Entity Framework Core. Below is the Entity-Relationship Diagram (ERD):

```mermaid
erDiagram
    Department ||--o{ CostCenter : "contains"
    Department ||--o{ User : "contains"
    Department ||--o{ Subscription : "allocated_to"
    Department ||--o{ Expense : "charged_to"
    User ||--o{ Expense : "submits"
    Vendor ||--o{ Subscription : "provides"
    
    Department {
        Guid Id PK
        string Name
        string Code
        decimal AnnualBudget
    }

    CostCenter {
        Guid Id PK
        Guid DepartmentId FK
        string Name
        string Code
    }

    User {
        Guid Id PK
        Guid DepartmentId FK "Nullable"
        string Email
        string PasswordHash
        string FullName
        UserRole Role
    }

    Vendor {
        Guid Id PK
        string Name
        string WebsiteUrl
        string ContactEmail
        VendorCategory Category
    }

    Subscription {
        Guid Id PK
        Guid VendorId FK
        Guid DepartmentId FK
        string Name
        decimal Cost
        string Currency
        BillingCycle BillingCycle
        DateTime RenewalDate
        bool AutoRenew
        SubscriptionStatus Status
        int SeatsCount
    }

    Expense {
        Guid Id PK
        Guid DepartmentId FK
        Guid SubmittedById FK
        string Title
        decimal Amount
        string Currency
        DateTime PaymentDate
        ExpenseCategory Category
        string ReceiptUrl "Nullable"
        ExpenseStatus Status
    }

    AuditLog {
        Guid Id PK
        string EntityName
        Guid EntityId
        string Action
        string ChangedBy
        DateTime TimestampUtc
        string ChangesJson
    }
```

---

## ⚡ Key System Workflows

### 1. CQRS (Command Query Responsibility Segregation) Flow
When a user triggers an action (e.g., submits an expense), the UI doesn't talk directly to the database. Instead, it dispatches a command through MediatR, separating data retrieval (Queries) from state-modification operations (Commands).

```mermaid
sequenceDiagram
    autonumber
    actor Client as User / UI (Blazor)
    participant MedPipeline as MediatR Pipeline
    participant Handler as Query / Command Handler
    participant DbContext as ApplicationDbContext (EF Core)
    database DB as SQL Server

    Client->>MedPipeline: Send Command / Query (e.g., CreateExpenseCommand)
    activate MedPipeline
    Note over MedPipeline: Applies pipeline behaviors<br/>(Validation, Auditing, Logging)
    MedPipeline->>Handler: Route to Handler
    activate Handler
    Handler->>DbContext: Retrieve or Modify Entities
    activate DbContext
    DbContext->>DB: Execute Query / Save Changes
    activate DB
    DB-->>DbContext: Result / Rows Affected
    deactivate DB
    
    Note over DbContext: Intercepts SaveChangesAsync<br/>to record Audit Log & Soft Delete
    DbContext-->>Handler: Return Entity / Success Status
    deactivate DbContext
    Handler-->>MedPipeline: Return DTO / CommandResult
    deactivate Handler
    MedPipeline-->>Client: Send Response to UI
    deactivate MedPipeline
```

### 2. Auto-Auditing & Global Soft-Delete
The [ApplicationDbContext](file:///d:/3-Coding/C%23/1-Projects/Corporate%20Expense%20&%20Subscription%20Tracker/src/CorporateTracker.Infrastructure/Persistence/ApplicationDbContext.cs) overrides the standard `SaveChangesAsync` behavior to implement enterprise data governance requirements transparently:

*   **Soft Delete**: Instead of physically purging records that implement `ISoftDelete`, the DbContext catches standard `.Remove()` calls, intercepts the state change, sets `IsDeleted = true`, and marks the state as `Modified`. A global query filter automatically omits soft-deleted records from subsequent EF queries.
*   **Audit Logging**: For all modified, added, or deleted records of type `Subscription` or `Expense`, the system captures the properties changed. It logs the user who initiated the change, a timestamp, and generates a structured JSON object containing a comparative breakdown (`OldValues` vs `NewValues`) saved directly inside the `AuditLogs` table.

### 3. Automated SaaS Subscription Renewal Alert Job
A background Hosted Service (`RenewalAlertJob`) checks active software subscriptions daily to prevent unmonitored auto-renewals from draining departmental budgets.

```mermaid
graph TD
    Start([Background Thread Awakens every 24 Hours]) --> FetchActive[Query database for Active subscriptions with Auto-Renew enabled]
    FetchActive --> Loop[Loop through each Active Subscription]
    Loop --> CheckDays{Days remaining until RenewalDate = 30, 14, 7, or 1?}
    CheckDays -- Yes --> FindManager[Retrieve Department Manager emails]
    CheckDays -- No --> NextSub[Move to next Subscription]
    FindManager --> HasManager{Manager found?}
    HasManager -- Yes --> SendAlert[Send alert email to Department Manager]
    HasManager -- No --> FindAdmins[Retrieve Admin & Finance user emails]
    FindAdmins --> SendAdminAlert[Send alert email to Admin & Finance]
    SendAlert --> NextSub
    SendAdminAlert --> NextSub
    NextSub --> CheckEnd{All subscriptions evaluated?}
    CheckEnd -- No --> Loop
    CheckEnd -- Yes --> Wait[Sleep for 24 Hours]
    Wait --> Start
```

---

## 🛠️ Technology Stack & Libraries

*   **Runtime Environment**: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   **Application Server**: ASP.NET Core Kestrel
*   **Database Engine**: SQL Server / LocalDB (`(localdb)\MSSQLLocalDB`)
*   **Object-Relational Mapper (ORM)**: Entity Framework Core 8
*   **UI Architecture**: Blazor Server (Interactive Server Mode)
*   **Framework Mediator**: MediatR (v12)
*   **Testing & Mocking**: Bogus (for database seeding)
*   **API Exploration**: Swagger / OpenAPI (Microsoft.AspNetCore.OpenApi)
*   **Styling**: Custom CSS styling with full custom utility classes, responsive grid system, CSS variables, and dynamic dark mode settings.

---

## 📂 Codebase Directory Layout

```
├── CorporateTracker.slnx              # C# Solution Configuration
├── dotnet-tools.json                  # EF Core CLI and code styling tools
└── src
    ├── CorporateTracker.Domain        # Enterprise Entities, Enums, Base Types
    │   ├── Common                     # BaseEntity, AuditableEntity, ISoftDelete
    │   ├── Entities                   # Core Business Tables (User, Expense, etc.)
    │   └── Enums                      # BillingCycle, ExpenseStatus, UserRole
    │
    ├── CorporateTracker.Application   # Business Logic layer
    │   ├── Common                     # Security helper models & Interface contracts
    │   ├── DTOs                       # Front-end serialized DTO contracts
    │   ├── Features                   # MediatR CQRS Queries & Commands
    │   └── DependencyInjection.cs     # Injection registration for Application
    │
    ├── CorporateTracker.Infrastructure # Data persistence, DB Seeding, and Hosted Jobs
    │   ├── BackgroundJobs             # RenewalAlertJob hosted service
    │   ├── Migrations                 # Entity Framework migration scripts
    │   ├── Persistence                # DbContext, Entities Config, and Bogus Seeder
    │   ├── Services                   # Email, Notifications, and Current User mappings
    │   └── DependencyInjection.cs     # Infrastructure DI registration
    │
    └── CorporateTracker.Web           # Blazor Server UI & Web API Controllers
        ├── Components                 # Razor pages (Home, Expenses, Subscriptions)
        ├── Controllers                # REST API Controllers (Swagger friendly)
        ├── Middleware                 # Exception filters and Routing Middleware
        └── wwwroot                    # Static assets, Custom CSS (app.css), Theme JS
```

---

## 🔑 Authentication & Default Seed Credentials

In `Development` mode, the database executes missing migrations and seeds the database automatically using Bogus. The seeder populates departments, cost centers, SaaS vendors, subscriptions, and users.

All seeded users use the password: **`Password123!`**

| Email Address | Full Name | Organization Role | Assigned Department |
| :--- | :--- | :--- | :--- |
| **`admin@corp.com`** | Sarah Admin | **Admin** | *Cross-Department* |
| **`finance@corp.com`** | John Finance | **Finance** | *Finance / Treasury* |
| **`eng.manager@corp.com`** | Alex EngManager | **Manager** | Engineering |
| **`mkt.manager@corp.com`** | Emma MktManager | **Manager** | Marketing |
| **`hr.manager@corp.com`** | David HrManager | **Manager** | Human Resources |
| **`employee1@corp.com`** | James Developer | **Employee** | Engineering |
| **`employee2@corp.com`** | Sophia Designer | **Employee** | Marketing |
| **`employee3@corp.com`** | Oliver OpsSpecialist | **Employee** | Operations |
| **`employee4@corp.com`** | Isabella SalesRep | **Employee** | Sales |
| **`employee5@corp.com`** | Lucas HRCoordinator | **Employee** | Human Resources |

---

## 🚀 Getting Started

### Prerequisites
*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (comes standard with Visual Studio or SQL Server Express)

### Setup & Run Commands

1.  **Clone or navigate** to the repository folder.
2.  **Restore dotnet workloads and tools**:
    ```powershell
    dotnet restore
    ```
3.  **Build the solution**:
    ```powershell
    dotnet build
    ```
4.  **Run the Web Application**:
    ```powershell
    dotnet run --project src/CorporateTracker.Web
    ```
5.  **Access the Application**:
    *   Open your browser and navigate to: **`https://localhost:7198`** (or the port indicated in the terminal).
    *   To view and interact with the API Swagger documentation, navigate to: **`https://localhost:7198/swagger`**
