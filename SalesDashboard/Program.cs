using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesDashboard.Components;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services;
using SalesDashboard.Services.Interfaces;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddDbContextFactory<AppDbContext>(options =>
      options.UseSqlServer(
          builder.Configuration.GetConnectionString("DefaultConnection"),
          sqlOptions => sqlOptions.EnableRetryOnFailure(
              maxRetryCount: 5,
              maxRetryDelay: TimeSpan.FromSeconds(10),
              errorNumbersToAdd: null)));

        // Needed so AddIdentity's AddEntityFrameworkStores<AppDbContext>() can resolve AppDbContext
        builder.Services.AddScoped(p =>
            p.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        // 1. Register Identity (Authentication + Roles)
        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/login";
            options.AccessDeniedPath = "/access-denied";
        });

        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddAuthorization();

        // 2. Register Services via Interfaces (Dependency Inversion)
        builder.Services.AddScoped<ICustomerService, CustomerServices>();
        builder.Services.AddScoped<IProductService, ProductServices>();
        builder.Services.AddScoped<ISalesService, SalesServices>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<ICartService, CartService>();


        var app = builder.Build();

        // 3. Seed Roles, Run Migrations & Default Admin User on Startup
        using (var scope = app.Services.CreateScope())
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                await db.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while applying EF Core database migrations on startup.");
            }

            try
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                string[] roles = ["Admin", "Cashier", "Customer"];
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }

                var adminEmail = "admin@pos.com";
                if (await userManager.FindByEmailAsync(adminEmail) is null)
                {
                    var admin = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "System Admin",
                        CreateAt = DateTime.UtcNow,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(admin, "Admin123");
                    await userManager.AddToRoleAsync(admin, "Admin");
                }

                var cashierEmail = "cashier@pos.com";
                if (await userManager.FindByEmailAsync(cashierEmail) is null)
                {
                    var cashier = new ApplicationUser
                    {
                        UserName = cashierEmail,
                        Email = cashierEmail,
                        FullName = "Store Cashier",
                        CreateAt = DateTime.UtcNow,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(cashier, "Cashier123");
                    await userManager.AddToRoleAsync(cashier, "Cashier");
                }

                var customerEmail = "customer@store.com";
                if (await userManager.FindByEmailAsync(customerEmail) is null)
                {
                    var customer = new ApplicationUser
                    {
                        UserName = customerEmail,
                        Email = customerEmail,
                        FullName = "Sample Customer",
                        CreateAt = DateTime.UtcNow,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(customer, "Customer123");
                    await userManager.AddToRoleAsync(customer, "Customer");
                }

                if (!await db.Products.AnyAsync())
                {
                    var sampleProducts = new List<Product>
                    {
                        new() { Name = "MacBook Pro 16\" M3 Max", Category = "Laptops", UnitPrice = 899000.00m, StockQuantity = 8, Description = "High-performance workstation laptop with Apple Silicon M3 Max." },
                        new() { Name = "Dell XPS 15 OLED", Category = "Laptops", UnitPrice = 575000.00m, StockQuantity = 12, Description = "Sleek infinity-edge OLED display laptop for creators." },
                        new() { Name = "iPhone 16 Pro Max 256GB", Category = "Smartphones", UnitPrice = 450000.00m, StockQuantity = 15, Description = "Titanium design, A18 Pro chip, and advanced camera system." },
                        new() { Name = "Samsung Galaxy S24 Ultra", Category = "Smartphones", UnitPrice = 415000.00m, StockQuantity = 10, Description = "Galaxy AI powerhouse with built-in S-Pen and 200MP camera." },
                        new() { Name = "Sony WH-1000XM5 Wireless", Category = "Audio", UnitPrice = 115000.00m, StockQuantity = 22, Description = "Industry-leading noise cancelling wireless headphones." },
                        new() { Name = "Apple AirPods Pro (2nd Gen)", Category = "Audio", UnitPrice = 85000.00m, StockQuantity = 30, Description = "Active noise cancellation and adaptive audio transparency." },
                        new() { Name = "Keychron Q1 Pro Mechanical", Category = "Accessories", UnitPrice = 68000.00m, StockQuantity = 18, Description = "Custom wireless mechanical keyboard with hot-swappable switches." },
                        new() { Name = "Logitech MX Master 3S Mouse", Category = "Accessories", UnitPrice = 36000.00m, StockQuantity = 25, Description = "Ergonomic quiet precision mouse with 8K DPI tracking." },
                        new() { Name = "LG UltraFine 32\" 4K Monitor", Category = "Monitors", UnitPrice = 185000.00m, StockQuantity = 6, Description = "UHD Ergo IPS monitor with USB-C 90W power delivery." }
                    };
                    db.Products.AddRange(sampleProducts);
                    await db.SaveChangesAsync();
                }

                if (!await db.Customers.AnyAsync())
                {
                    var sampleCustomers = new List<Customer>
                    {
                        new() { FullName = "Kasun Perera", Email = "kasun.perera@example.com", PhoneNumber = "+94 77 123 4567", Address = "142 Galle Road, Colombo 03" },
                        new() { FullName = "Amara Silva", Email = "amara.silva@example.com", PhoneNumber = "+94 71 987 6543", Address = "25 Kandy Road, Kiribathgoda" },
                        new() { FullName = "Dishan Fernando", Email = "dishan.f@example.com", PhoneNumber = "+94 76 555 1212", Address = "88 Negombo Road, Ja-Ela" },
                        new() { FullName = "Nethmi Jayawardena", Email = "nethmi.j@example.com", PhoneNumber = "+94 70 333 4455", Address = "12 Havelock Road, Colombo 05" }
                    };
                    db.Customers.AddRange(sampleCustomers);
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while seeding default data on startup.");
            }
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        // Order matters: Authentication MUST come before Authorization
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Redirect("/login");
        });

        app.Run();
    }
}