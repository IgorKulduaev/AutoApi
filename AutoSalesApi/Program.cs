using AutoSalesApi.Models.Data;
using AutoSalesApi.Models.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    {
        // Навигационные свойства scaffold-сущностей не должны считаться обязательными в запросах.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IMemoryCache>(new MemoryCache(new MemoryCacheOptions
{
    TrackStatistics = true,
    SizeLimit = 50
}));

builder.Services.AddDbContext<AutoSalesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ProducerService>();
builder.Services.AddScoped<ModelService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<PriceListService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<ReportService>();

builder.Services.AddCors();
builder.Services.AddResponseCaching();

var app = builder.Build();

// Если база пустая (например, только создана), создаём схему по модели.
// При запуске с docker-compose схема и демо-данные уже созданы скриптами из db/init.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AutoSalesDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseResponseCaching();
app.MapControllers();

app.Run();
