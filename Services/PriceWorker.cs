using Microsoft.EntityFrameworkCore;
using AkilliFiyatTakip.Data;

namespace AkilliFiyatTakip.Services;

public class PriceWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly PriceScraperService _scraper;

    public PriceWorker(IServiceProvider serviceProvider, PriceScraperService scraper)
    {
        _serviceProvider = serviceProvider;
        _scraper = scraper;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine($"[{DateTime.Now}] Fiyat kontrolleri basliyor...");

            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var products = await db.Products.ToListAsync(stoppingToken);

                foreach (var product in products)
                {
                    var newPrice = await _scraper.GetPriceAsync(product.Url, "//span[@class='price']");

                    if (newPrice != null && newPrice < product.LastPrice)
                    {
                        Console.WriteLine($"ALARM! {product.Name} fiyati dustu! Eski: {product.LastPrice} -> Yeni: {newPrice}");
                    }

                    if (newPrice != null)
                    {
                        product.LastPrice = newPrice.Value;
                        product.LastChecked = DateTime.UtcNow;
                    }
                }

                await db.SaveChangesAsync(stoppingToken);
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
