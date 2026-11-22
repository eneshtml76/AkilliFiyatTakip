using Microsoft.EntityFrameworkCore;
using AkilliFiyatTakip.Data;
using AkilliFiyatTakip.Services; // <-- 1. YENİ: Robotlarımızın bulunduğu oda

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Veritabanı sandığımız:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=fiyatlar.db"));

// <-- 2. YENİ: İki robotumuzu da sisteme tanıtıp fişe takıyoruz:
builder.Services.AddSingleton<PriceScraperService>(); // Fiyat okuma robotu
builder.Services.AddHostedService<PriceWorker>();        // Arka planda sürekli çalışan gece bekçisi

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
