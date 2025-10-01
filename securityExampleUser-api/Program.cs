using Microsoft.EntityFrameworkCore;
using FluentMigrator.Runner;
using securityExampleStudent_api.Data;
using securityExampleStudent_api.Students.Repository;
using securityExampleStudent_api.Admins.Service;
using securityExampleStudent_api.Students.Serivce;
using securityExampleStudent_api.Books.Repository;
using securityExampleStudent_api.Books.Service;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using securityExampleUser_api.Books.Service;
using securityExampleUser_api.Auth.Service;
using securityExampleUser_api.Auth.Models;
using securityExampleStudent_api.Admins.Repository;

public class Program
{

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "securityExampleStudent API",
                Version = "v1",
                Description = "API documentation for securityExampleStudent. Use the Authorize button to enter a Bearer token."
            });

            // Schema JWT pentru Swagger
            var jwtSecurityScheme = new OpenApiSecurityScheme
            {
                Scheme = "bearer",
                BearerFormat = "JWT",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Description = "Enter 'Bearer {your JWT token}'. Example: Bearer eyJhbGciOiJIUzI1NiIs...",
                Reference = new OpenApiReference
                {
                    Id = JwtBearerDefaults.AuthenticationScheme,
                    Type = ReferenceType.SecurityScheme
                }
            };

            // adaugă definiția în Swagger
            options.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

            // spune Swagger ului că toate endpoint urile pot cere JWT
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
        });

        builder.Services.AddCors(options =>

         options.AddPolicy("securityExampleUser-api", domain =>
         domain.WithOrigins("")
         .AllowAnyHeader()
         .AllowAnyMethod()));

        var jwtSection = builder.Configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSection["Key"] ?? "");

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSection["Issuer"],
                    ValidAudience = jwtSection["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Read", policy => policy.RequireClaim("permission", "read"));
            options.AddPolicy("Write", policy => policy.RequireClaim("permission", "write"));

        });

        builder.Services.AddDbContext<AppDbContext>(options =>

        options.UseMySql(builder.Configuration.GetConnectionString("Default")!,
        new MySqlServerVersion(new Version(8, 0, 21))));

        builder.Services.AddScoped<IStudentRepo, StudentRepo>();
        builder.Services.AddScoped<ICommandServiceStudent, CommandSerivceStudent>();
        builder.Services.AddScoped<IQueryServiceStudent, QueryServiceStudent>();

        builder.Services.AddScoped<IAdminRepo, AdminRepo>();
        builder.Services.AddScoped<ICommandServiceAdmin, CommandServiceAdmin>();
        builder.Services.AddScoped<IQueryServiceAdmin, QueryServiceAdmin>();

        builder.Services.AddScoped<IBookRepo, BookRepo>();
        builder.Services.AddScoped<ICommandServiceBook, CommandServiceBook>();
        builder.Services.AddScoped<IQueryServiceBook, QueryServiceBook>();

        builder.Services.AddScoped<IUserAuthentificator, UserAuthentificator>();
        builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        builder.Services.AddScoped<IRolePermissionResolver, RolePermissionResolver>();

        builder.Services.Configure<JwtOptions>(
            builder.Configuration.GetSection("jwt"));

        builder.Services.AddFluentMigratorCore()
            .ConfigureRunner(rb => rb.AddMySql5()
            .WithGlobalConnectionString(builder.Configuration.GetConnectionString("Default"))
            .ScanIn(typeof(Program).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole());

        builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.MapControllers();

        }

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        using (var scope = app.Services.CreateScope())
        {

            try
            {
                var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();

                runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
                runner.MigrateUp();
                Console.WriteLine("Migrare cu succes");

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erroare migrare");

            }

        }

        app.UseCors("securityExampleUser-api");
        app.Run();
    }
}