using InventoryManagementApplication.Interfaces;
using InventoryManagementApplication.Services;
using InventoryManagementInfrastructure.Data;
using InventoryManagementDomain.Interfaces;
using InventoryManagementInfrastructure.Repository;
using static InventoryManagementInfrastructure.Data.DbConnectionFactory;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Controllers
builder.Services.AddControllers();

// 2️⃣ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3️⃣ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// 4️⃣ Dependency Injection

// Infrastructure
builder.Services.AddScoped<DbConnectionFactory>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Application
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// 5️⃣ Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();
