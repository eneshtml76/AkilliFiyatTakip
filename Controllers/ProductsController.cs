using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AkilliFiyatTakip.Data;
using AkilliFiyatTakip.Models;

namespace AkilliFiyatTakip.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _db.Products.ToListAsync();
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(Product newProduct)
    {
        _db.Products.Add(newProduct);
        await _db.SaveChangesAsync();
        return Ok(newProduct);
    }
}
