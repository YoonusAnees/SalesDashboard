# SalesDashboard — Full-Stack E-Commerce & POS System

A full-stack Point of Sale (POS) and E-Commerce web application built with **ASP.NET Core 10**, **Blazor Interactive Server**, **Entity Framework Core**, **SQL Server / Azure SQL**, and **xUnit**[cite: 1, 4].

**Live Demo:** [https://salesdashboard-yoonus.azurewebsites.net](https://salesdashboard-yoonus.azurewebsites.net)

---

## Key Features

### E-Commerce Storefront
* **Product Catalog (`/shop`):** Browse products with real-time stock visibility.
* **Shopping Cart (`/cart`):** Add, update quantities, and remove items with live navbar badge updates.
* **Customer Orders (`/my-orders`):** Place orders with shipping details and track order status (`Pending` → `Paid` → `Shipped` → `Delivered`).

### Point of Sale (POS) & Admin Management
* **Sales Dashboard (`/sales`):** Record in-store POS sales, view aggregated revenue summaries, and monitor E-Commerce orders.
* **Inventory & Customers (`/products`, `/customers`):** Full CRUD management with stock tracking.
* **Order Fulfillment (`/admin/orders`):** Admin-only portal to manage and update customer order statuses.
* **Role-Based Access Control (RBAC):** Powered by **ASP.NET Core Identity** with `Admin` and `Customer` roles[cite: 4].

---

## Engineering & Architecture Highlights

| Concept | Implementation in This Project |
| :--- | :--- |
| **Thread-Safe Data Access** | Uses `IDbContextFactory<AppDbContext>` across services to prevent concurrent `DbContext` collisions in Blazor Server[cite: 8]. |
| **Optimistic Concurrency** | `RowVersion` timestamp on products prevents overselling when multiple users order simultaneously. |
| **ACID Transactions** | Checkout and POS sales wrap stock deduction and order creation inside explicit database transactions with `EnableRetryOnFailure`[cite: 1]. |
| **SOLID & OOP Design** | Services follow Dependency Inversion via interfaces (`ICustomerService`, `IProductService`, `ISalesService`, `ICartService`, `IOrderService`)[cite: 2, 6]. |
| **Automated Unit Testing** | `SalesDashboard.Tests` uses **xUnit** and **EF Core In-Memory** database to validate business logic without touching SQL Server. |
| **Secret Management** | Local dev uses `localhost\SQLEXPRESS` and User Secrets; production uses Azure App Service Environment Variables[cite: 1]. |

---

## Tech Stack

* **Frontend:** Blazor Interactive Server, Bootstrap 5
* **Backend:** ASP.NET Core 10.0, C#[cite: 4]
* **Database:** Entity Framework Core, SQL Server Express (Local), Azure SQL Serverless (Production)[cite: 1]
* **Security:** ASP.NET Core Identity (Authentication & Role-Based Authorization)[cite: 4]
* **Testing:** xUnit, Microsoft.EntityFrameworkCore.InMemory
* **CI/CD & Hosting:** GitHub Actions, Microsoft Azure App Service (`F1` Free Tier)[cite: 1, 4]

---

## Project Structure

```text
SalesDashboard.sln
├── SalesDashboard/                 # Main Blazor Web App (POS + E-Commerce)
│   ├── Components/
│   │   ├── Layout/                 # Top-navbar MainLayout & NavMenu
│   │   └── Pages/                  # Shop, Cart, MyOrders, Sales, Products, Customers, Admin/Orders
│   ├── Data/                       # AppDbContext & EF Core Migrations
│   ├── DTOs/                       # Data Transfer Objects
│   ├── Models/                     # Domain Entities (Product, Customer, Sale, Order, CartItem)
│   └── Services/                   # Business Logic + Interfaces/
└── SalesDashboard.Tests/           # xUnit Automated Test Project
    ├── TestDbContextFactory.cs     # Isolated In-Memory IDbContextFactory
    ├── SalesServiceTests.cs
    ├── CartServiceTests.cs
    ├── OrderServiceTests.cs
    └── ProductServiceTests.cs
```

---

## Getting Started Locally

### Prerequisites
* **.NET 10.0 SDK**[cite: 4]
* **SQL Server Express** (or LocalDB)[cite: 1]
* **Visual Studio 2026** (or VS Code)[cite: 1]

### 1. Clone the Repository
```bash
git clone [https://github.com/](https://github.com/)<your-username>/SalesDashboard.git
cd SalesDashboard
```

### 2. Configure the Database
By default, `appsettings.json` points to your local SQL Server Express instance[cite: 1]:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SalesDashboardDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
Apply the EF Core migrations from the `SalesDashboard` project directory (or run `Update-Database` in Visual Studio's Package Manager Console)[cite: 1]:
```bash
dotnet ef database update --project SalesDashboard
```

### 3. Run the Application
```bash
dotnet run --project SalesDashboard
```

### 4. Run Automated xUnit Tests
```bash
dotnet test SalesDashboard.Tests
```

---

## CI/CD Deployment (GitHub Actions → Azure)

Every push to the `main` branch automatically triggers the GitHub Actions pipeline[cite: 4]:
1. Restores and builds the app targeting `win-x86`[cite: 4].
2. Runs the full **xUnit** test suite (`SalesDashboard.Tests`)[cite: 4].
3. Publishes a self-contained `.NET 10.0` release artifact[cite: 4].
4. Deploys securely to **Azure App Service** via OIDC federated credentials (`azure/login@v2`)[cite: 4].
