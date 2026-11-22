# PriceWatcher API (Automated Price & Stock Tracker)

An automated backend service and RESTful Web API built with **C#** and **.NET** that periodically monitors product URLs, tracks price changes in a **SQLite** database, and triggers alerts when price drops are detected.

---

## Key Features
* **Automated Background Monitoring:** Uses .NET `BackgroundService` (`IHostedService`) to run scheduled price checks continuously without manual intervention.
* **Web Scraping Engine:** Extracts and parses real-time product pricing data from HTML pages using `HttpClient` and `HtmlAgilityPack`.
* **Persistent Data Storage:** Tracks product details, price history, and timestamps using **Entity Framework Core** and **SQLite**.
* **RESTful API Endpoints:** Allows adding new products to the watchlist and retrieving tracked items via clean HTTP endpoints.

---

## Tech Stack
* **Language:** C#
* **Framework:** .NET / ASP.NET Core Web API
* **ORM & Database:** Entity Framework Core, SQLite
* **Background Processing:** `Microsoft.Extensions.Hosting` (`BackgroundService`)
* **HTML Parsing:** `HtmlAgilityPack`

---

## Architecture & Workflow
1. **Add Product (`POST`):** A client submits a product name, target URL, and initial price through the API controller.
2. **Database Persistence:** Entity Framework Core stores the product record inside the local SQLite database.
3. **Scheduled Worker:** `PriceWorker` wakes up on a scheduled interval, fetches all tracked products, and queries the target URLs via `PriceScraperService`.
4. **Price Drop Detection:** If the newly scraped price is lower than the stored `LastPrice`, an alert is logged and the database record is updated.

---

## API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/products` | Retrieves all tracked products and their latest prices. |
| `POST` | `/api/products` | Adds a new product URL to the monitoring watchlist. |

### Example Request (`POST /api/products`)
```json
{
  "name": "Gaming Graphics Card",
  "url": "https://example.com",
  "lastPrice": 15000
}
```

---

## Getting Started

### Prerequisites
* [.NET SDK](https://microsoft.com) installed on your machine.

### Installation & Run
1. **Clone the repository:**
   ```bash
   git clone https://github.com
   cd AkilliFiyatTakip
   ```
2. **Apply database migrations:**
   ```bash
   dotnet ef database update
   ```
3. **Run the application:**
   ```bash
   dotnet run
   ```

---

## Future Improvements
* [ ] Real-time notifications via Telegram Bot / Discord Webhook on price drops.
* [ ] Historical price chart tracking table (`PriceHistory`).
* [ ] Docker containerization for cloud deployment.
