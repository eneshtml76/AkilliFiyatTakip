namespace AkilliFiyatTakip.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public decimal LastPrice { get; set; }                  // <-- Bu satır eksikse CS1061 verir!
    public DateTime LastChecked { get; set; } = DateTime.UtcNow; // <-- Bu satır eksikse CS1061 verir!
}
