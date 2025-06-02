using Microsoft.EntityFrameworkCore;
using wm_be.Configurations;
using wm_be.Databases.Models;
using wm_be.Mappings;
using wm_be.Repositories;
using wm_be.Repositories.Implementations;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Implementations;
using wm_be.Services.Interfaces;

namespace wm_be
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // DI DbContext
            builder.Services.AddDbContext<WarehouseManagementDbContext>(options =>
                 options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn")));

            // Add DI Service & Repository

            // Token
            builder.Services.AddScoped<ITokenService, TokenService>();

            // User
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
          
            // Product
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductService, ProductService>();

            // Customer
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<CustomerService>();

            // Supplier
            builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
            builder.Services.AddScoped<SupplierService>();

            // Add Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddCustomSwagger();

            // Add Jwt
            builder.Services.AddJwtAuthentication(builder.Configuration);

            // Mapper: Dùng để map giữa DTO - Entity
            builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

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

            // Build App
            var app = builder.Build();

            // Build Env Swagger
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

            // Map Controller
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
