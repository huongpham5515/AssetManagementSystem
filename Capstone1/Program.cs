using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Capstone.Models;
using Capstone.Services;
using Capstone1.Repositories;
using Capstone1.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IRequestReportRepository, RequestReportRepository>();
builder.Services.AddScoped<IRequestReportService, RequestReportService>();
builder.Services.AddScoped<IAssetMovementRepository, AssetMovementRepository>();
builder.Services.AddScoped<IWarehouseManagerRepository, WarehouseManagerRepository>();
builder.Services.AddScoped<IWorkRepository, WorkRepository>();
builder.Services.AddScoped<IWorkService, WorkService>();
builder.Services.AddScoped<IWorkAssignmentRepository, WorkAssignmentRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IFileRepository, FileRepository>();
builder.Services.AddScoped<IRequestApprovalRepository, RequestApprovalRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddScoped<JwtService>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        Description = "Enter your JWT Access Token",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };
    options.AddSecurityDefinition("Bearer", jwtSecurityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()    // Cho phép mobile app
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<APIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AMSDatabase")));

builder.Services.AddDbContext<StoredDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StoredConnection")));


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{

    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["JwtConfig:Issuer"],
        ValidAudience = builder.Configuration["JwtConfig:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JwtConfig:Key"]!)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        RoleClaimType = ClaimTypes.Role,


        ClockSkew = TimeSpan.FromMinutes(5)
    };
});



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddAuthorization();

var app = builder.Build();



//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Capstone1 API V1");
    c.RoutePrefix = "swagger";
});
//}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});


app.UseCors("AllowAll");

// app.UseHttpsRedirection();  // Đã comment để chạy trên mobile dễ dàng hơn
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// CHẠY TRÊN HTTP CỔNG 5000: Tối ưu cho việc sử dụng Ngrok
app.Run();

//﻿using System.Security.Claims;
//using System.Text;
//using System.Text.Json.Serialization;
//using Capstone.Models;
//using Capstone.Services;
//using Capstone1.Repositories;
//using Capstone1.Services;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using Microsoft.AspNetCore.HttpOverrides; 

//var builder = WebApplication.CreateBuilder(args);


//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<IUserRepository, UserRepository>();
//builder.Services.AddScoped<IAssetService, AssetService>();
//builder.Services.AddScoped<IAssetRepository, AssetRepository>();
//builder.Services.AddScoped<IWarehouseService, WarehouseService>();
//builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
//builder.Services.AddScoped<IRequestReportRepository, RequestReportRepository>();
//builder.Services.AddScoped<IRequestReportService, RequestReportService>();
//builder.Services.AddScoped<IAssetMovementRepository, AssetMovementRepository>();
//builder.Services.AddScoped<IWarehouseManagerRepository, WarehouseManagerRepository>();
//builder.Services.AddScoped<IWorkRepository, WorkRepository>();
//builder.Services.AddScoped<IWorkService, WorkService>();
//builder.Services.AddScoped<IWorkAssignmentRepository, WorkAssignmentRepository>();
//builder.Services.AddScoped<IRoleRepository, RoleRepository>();
//builder.Services.AddScoped<IRoleService, RoleService>();
//builder.Services.AddScoped<IEmailService, EmailService>();
//builder.Services.AddScoped<IFileRepository, FileRepository>();
//builder.Services.AddScoped<IRequestApprovalRepository, RequestApprovalRepository>();
//builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
//builder.Services.AddScoped<INotificationService, NotificationService>();

//builder.Services.AddScoped<JwtService>();


//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(options =>
//{
//    var jwtSecurityScheme = new OpenApiSecurityScheme
//    {
//        BearerFormat = "JWT",
//        Name = "Authorization",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.Http,
//        Scheme = JwtBearerDefaults.AuthenticationScheme,
//        Description = "Enter your JWT Access Token",
//        Reference = new OpenApiReference
//        {
//            Id = JwtBearerDefaults.AuthenticationScheme,
//            Type = ReferenceType.SecurityScheme
//        }
//    };
//    options.AddSecurityDefinition("Bearer", jwtSecurityScheme);
//    options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        { jwtSecurityScheme, Array.Empty<string>() }
//    });
//});


//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy.AllowAnyOrigin()    // Cho phép mobile app
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

//builder.Services.AddDbContext<APIDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("AMSDatabase")));

//builder.Services.AddDbContext<StoredDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("StoredConnection")));


//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//}).AddJwtBearer(options =>
//{

//    options.RequireHttpsMetadata = false;
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidIssuer = builder.Configuration["JwtConfig:Issuer"],
//        ValidAudience = builder.Configuration["JwtConfig:Audience"],
//        IssuerSigningKey = new SymmetricSecurityKey(
//            Encoding.UTF8.GetBytes(builder.Configuration["JwtConfig:Key"]!)),
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        RoleClaimType = ClaimTypes.Role,


//        ClockSkew = TimeSpan.FromMinutes(5)
//    };
//});



//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//    });

//builder.Services.AddAuthorization();

//var app = builder.Build();



//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseForwardedHeaders(new ForwardedHeadersOptions
//{
//    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
//});


//app.UseCors("AllowAll");

//// app.UseHttpsRedirection();  // Đã comment để chạy trên mobile dễ dàng hơn
//app.UseStaticFiles();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//// CHẠY TRÊN HTTP CỔNG 5000: Tối ưu cho việc sử dụng Ngrok
//app.Run("http://0.0.0.0:5000");