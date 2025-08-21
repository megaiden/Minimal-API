using ItemsInventory.Endpoints; // or ItemsInventory.Enpoints if you kept the old namespace
using ItemsInventory.Repositories;
using Microsoft.OpenApi.Models; // <-- needed for OpenApiInfo

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IItemsRepository, ItemsRepository>();

// OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ItemsInventory API",
        Version = "v1",
        Description = "Minimal API for managing items"
    });
});

var app = builder.Build();

// Swagger middleware
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ItemsInventory API v1");
    c.RoutePrefix = "swagger"; // browse at /swagger
});

app.MapItemsEndpoints();

app.Run();
