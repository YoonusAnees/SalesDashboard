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

        // 3. Seed Roles & Default Admin User on Startup
        using (var scope = app.Services.CreateScope())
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