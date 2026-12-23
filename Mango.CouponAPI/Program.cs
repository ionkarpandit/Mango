using Mango.CouponAPI.Data;
using Mango.CouponAPI.Models;
using Mango.CouponAPI.Models.Dto;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//// Entity Framework Core with SQL Server: OS
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//// AutoMapper: OS
builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<CouponDto, Coupon>().ReverseMap();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();    //// Add Scalar API reference endpoint: OS
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


//// Downloadeded and installed Packages:
// 1) Microsoft.EntityFrameworkCore.SqlServer -> for SQL Server database provider
// 2) Microsoft.EntityFrameworkCore.Tools -> for Entity Framework Core tools
// 3) Microsoft.EntityFrameworkCore.Design -> for Entity Framework Core design-time functionality
// 4) Scalar.AspNetCore -> for OpenAPI reference endpoint (Swagger)
// 5) AutoMapper -> for mapping between DTOs and Entities