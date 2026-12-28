using System.Text.Json.Serialization;
using CyberClubMenu.Api.Data;
using CyberClubMenu.Api.Infrastructure;
using CyberClubMenu.Api.Options;
using CyberClubMenu.Api.Services;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// --- Конфигурация ---
builder.Services.Configure<ClubInfoOptions>(builder.Configuration.GetSection("Club"));

// --- Данные: SQLite + EF Core ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=cyberclubmenu.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// --- Сервисы (прямой доступ к AppDbContext, без Repository) ---
builder.Services.AddScoped<IProductCategoryService, ProductCategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();

// --- Обработка ошибок: ProblemDetails + глобальный обработчик ---
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// --- Контроллеры (API) + Razor Pages (витрина) ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });
builder.Services.AddRazorPages();

// Передаём ValidationProblemDetails в формате ProblemDetails (application/problem+json)
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

// --- Swagger / OpenAPI ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "CyberClubMenu.Api — NetLounge",
        Description = "RESTful API для управления меню бара и витриной товаров компьютерного клуба NetLounge (Озёры). Категории, товары, игровые пакеты.",
        Contact = new OpenApiContact
        {
            Name = "NetLounge",
            Url = new Uri("https://vk.com/netlounge")
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Однократное применение миграций: создаёт БД, накладывает схему и Seed Data (HasData).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// Глобальная обработка исключений -> ProblemDetails
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CyberClubMenu.Api v1");
        options.DocumentTitle = "NetLounge • CyberClubMenu API";
        options.InjectStylesheet("/swagger/theme.css");
    });
}

app.UseStaticFiles();

app.MapControllers();
app.MapRazorPages();

app.Run();
