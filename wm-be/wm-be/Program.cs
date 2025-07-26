using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OData;
using wm_be.Configurations;
using wm_be.Databases.Models;
using wm_be.Middlewares;
using wm_be.Repositories.Implementations;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Implementations;
using wm_be.Services.Interfaces;
using wm_be.Services.Customers;
using wm_be.Services.InternalTransferItems;
using wm_be.Services.InternalTransfers;
using wm_be.Services.Suppliers;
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

            // Logger
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Information);
            var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger("TestLogger");
            logger.LogInformation("⚡⚡⚡ Logger working test from Program.cs");

            // DI DbContext
            builder.Services.AddDbContext<WarehouseManagementDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn"))
            );

            // Zones
            builder.Services.AddScoped<IZonesRepository, ZonesRepository>();
            builder.Services.AddScoped<IZonesService, ZonesService>();

            // Token
            builder.Services.AddScoped<ITokenService, TokenService>();

            //Users
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();

            // Roles
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<IRoleService, RoleService>();

            // Categories
            builder.Services.AddScoped<ICategoriesRepository, CategoriesRepository>();
            builder.Services.AddScoped<ICategoriesService, CategoriesService>();

            // Products
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductService, ProductService>();
            
            // Customer
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

            // Suppliers
            builder.Services.AddScoped<ISupplierService, SupplierService>();
            builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();

            // InternalTransfers
            builder.Services.AddScoped<IInternalTransferService, InternalTransferService>();
            builder.Services.AddScoped<IInternalTransferRepository, InternalTransferRepository>();

            // InternalTransfersItem
            builder.Services.AddScoped<IInternalTransferItemService, InternalTransferItemService>();
            builder.Services.AddScoped<IInternalTransferItemRepository, InternalTransferItemRepository>();

            // InboundOrder
            builder.Services.AddScoped<IInboundOrderService, InboundOrderService>();
            builder.Services.AddScoped<IInboundOrderRepository, InboundOrderRepository>();

            // InboundOrderItem
            builder.Services.AddScoped<IInboundOrderItemService, InboundOrderItemService>();
            builder.Services.AddScoped<IInboundOrderItemRepository, InboundOrderItemRepository>();

            // OutboundOrder
            builder.Services.AddScoped<IOutboundOrderService, OutboundOrderService>();
            builder.Services.AddScoped<IOutboundOrderRepository, OutboundOrderRepository>();

            // OutboundOrderItem
            builder.Services.AddScoped<IOutboundOrderItemService, OutboundOrderItemService>();
            builder.Services.AddScoped<IOutboundOrderItemRepository, OutboundOrderItemRepository>();

            // Product Location
            builder.Services.AddScoped<IProductLocationService, ProductLocationService>();
            builder.Services.AddScoped<IProductLocationRepository, ProductLocationRepository>();

            // Swagger / JWT / AutoMapper
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddCustomSwagger();
            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddAutoMapper(typeof(Program).Assembly);

            // CORS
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

            // Authorization Policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("ManagerOnly", policy => policy.RequireRole("Manager"));
                options.AddPolicy("ManagerOrAdmin", policy => policy.RequireRole("Manager", "Admin"));
                options.AddPolicy("StaffOrManager", policy => policy.RequireRole("Staff", "Manager"));
            });

            // Build app
            var app = builder.Build();

            // Global exception handler
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // Swagger UI in Development/Staging
            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
                    c.RoutePrefix = "swagger";
                });
            }

            // CORS, HTTPS, Static files, Routing, Auth
            app.UseCors();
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
