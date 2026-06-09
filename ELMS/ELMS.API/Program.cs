using ELMS.Application.Interfaces.Repositories;
using ELMS.Application.Interfaces.Security;
using ELMS.Infrastructure.Authentication;
using ELMS.Infrastructure.Data;
using ELMS.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;


var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "ELMS API",
            Version = "v1",
            Description =
                "Employee Leave Management System API"
        });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Description =
                "Enter JWT Token Example: Bearer eyJhbGc...",

            In = ParameterLocation.Header,

            Type = SecuritySchemeType.Http,

            Scheme = "Bearer",

            BearerFormat = "JWT"
        });

    options.AddSecurityRequirement(
    new OpenApiSecurityRequirement
    {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type =
                                ReferenceType.SecurityScheme,

                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
    });

    builder.Services.AddDbContext<ApplicationDbContext>(
        options =>
            options.UseSqlServer(
                builder.Configuration
                .GetConnectionString("ELMSConnectionStrings")));
    //builder.Services.AddScoped<
    //    ILeaveTypeRepository,
    //    LeaveTypeRepository>();
    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(""));


    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Angular",
            policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
    });
    builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["JwtSettings:Issuer"],

                ValidAudience =
                    builder.Configuration["JwtSettings:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                        builder.Configuration["JwtSettings:SecretKey"]!))
            };
    });
    //builder.Services.AddMediatR(cfg =>
    //{
    //    cfg.RegisterServicesFromAssembly(
    //        typeof(ELMS.Application.DependencyInjection)
    //        .Assembly);
    //});
    //builder.Services.AddMediatR(
    //    typeof(LoginCommandHandler).Assembly);


    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseAuthorization();
    app.UseCors("Angular");
    app.MapControllers();

    app.Run();

}
