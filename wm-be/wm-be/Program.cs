using Microsoft.EntityFrameworkCore;
using wm_be.Configurations;
using wm_be.Databases.Models;
using wm_be.Mappings;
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
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn"))
            );

            // Add DI Service & Repository
            // Token
            builder.Services.AddScoped<ITokenService, TokenService>();

            // Service
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IWarehouseService, WarehouseService>();

            // Repository
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();

            // Add Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddCustomSwagger();

            // Add Jwt
            builder.Services.AddJwtAuthentication(builder.Configuration);

            // Mapper: Dùng để map giữa DTO - Entity
            builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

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

            // Configure the HTTP request pipeline.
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
