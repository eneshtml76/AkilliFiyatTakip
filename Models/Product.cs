namespace AkilliFiyatTakip.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public decimal LastPrice { get; set; }                 
    public DateTime LastChecked { get; set; } = DateTime.UtcNow; 
}
