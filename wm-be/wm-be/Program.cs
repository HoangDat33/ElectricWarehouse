using Microsoft.EntityFrameworkCore;
using wm_be.Configurations;
using wm_be.Databases.Models;
using wm_be.Services.Interfaces;
using wm_be.Services.Implementations;
using wm_be.Repositories.Implementations;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Customers;
using wm_be.Services.InternalTransferItems;
using wm_be.Services.InternalTransfers;
using wm_be.Services.Suppliers;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;

namespace wm_be
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add controller & Odata
            builder.Services.AddControllers().AddOData(opt =>
            {
                var odataBuilder = new ODataConventionModelBuilder();
                opt.AddRouteComponents("odata", odataBuilder.GetEdmModel())
                    .Select()
                    .Filter()
                    .OrderBy()
                    .Expand()
                    .Count()
                    .SetMaxTop(100);
            });

            // DI DbContext
            builder.Services.AddDbContext<WarehouseManagementDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn"))
            );

            // Add DI Service & Repository

            // Token
            builder.Services.AddScoped<ITokenService, TokenService>();

            // User
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();

            // Role
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            // Category
            builder.Services.AddScoped<ICategoriesService, CategoriesService>();
            builder.Services.AddScoped<ICategoriesRepository, CategoriesRepository>();

            // Product
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            // InboundOrder
            builder.Services.AddScoped<IInboundOrderService, InboundOrderService>();
            builder.Services.AddScoped<IInboundOrderRepository, InboundOrderRepository>();

            // ─── Swagger / JWT / AutoMapper ───────────────────────────────────────
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddCustomSwagger();
            builder.Services.AddJwtAuthentication(builder.Configuration);

            // Cors
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            // Add Policy
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("ManagerOnly", policy => policy.RequireRole("Manager"));
                options.AddPolicy("Staff", policy => policy.RequireRole("Staff", "Manager"));
            });

            // Mapper: Dùng để map giữa DTO - Entity
            builder.Services.AddAutoMapper(typeof(Program));
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<ISupplierService, SupplierService>();
            builder.Services.AddScoped<IInternalTransferService, InternalTransferService>();
            builder.Services.AddScoped<IInternalTransferItemService, InternalTransferItemService>();

            // Build App
            var app = builder.Build();

            // Environment-based Swagger UI
            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
                    c.RoutePrefix = "swagger";
                });
            }
            // Use cors
            app.UseCors();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
