using HtmlAgilityPack;

namespace AkilliFiyatTakip.Services;

public class PriceScraperService
{
    private readonly HttpClient _httpClient;

    public PriceScraperService()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
    }

    public async Task<decimal?> GetPriceAsync(string url, string xpath)
    {
        try
        {
            var html = await _httpClient.GetStringAsync(url);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var node = doc.DocumentNode.SelectSingleNode(xpath);
            if (node == null) return null;

            var cleanText = new string(node.InnerText.Where(c => char.IsDigit(c) || c == ',').ToArray());
            
            if (decimal.TryParse(cleanText, out decimal price))
            {
                return price;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}
