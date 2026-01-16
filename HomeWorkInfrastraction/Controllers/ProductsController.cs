using HomeWorkInfrastraction.BaseDb;
using HomeWorkInfrastraction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeWorkInfrastraction.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var all = await _context.Products.ToListAsync();
        return Ok(all);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var byid = await _context.Products.FirstOrDefaultAsync(i => i.Id == id);
        if (byid == null) return NotFound();
        return Ok(byid);
    }

    [HttpPost]
    public async Task<IActionResult> AddProducts(Product product)
    {
        var add = _context.Add(product);
        await _context.SaveChangesAsync();
        return Ok(add);
    }
}