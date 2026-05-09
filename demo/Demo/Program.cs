using Demo.Data;
using Demo.Services.Product;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services
    .AddOpenApi()
    .AddDbContext<StoreDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")))
    .AddScoped<IProductService, ProductService>()
    .AddControllers();

var app = builder.Build();
var cancellationToken = app.Lifetime.ApplicationStopping;

using (var scope = app.Services.CreateScope())
{
    var data = scope
        .ServiceProvider
        .GetRequiredService<StoreDbContext>();

    await data
        .Database
        .MigrateAsync(cancellationToken);

    await DbSeeder.Seed(
        data,
        cancellationToken);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

await app.RunAsync(cancellationToken);
