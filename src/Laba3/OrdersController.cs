using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ShopApi;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Customers
            .Select(c => new CustomerResponse(c.Id, c.Name, c.Email))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();

        return Ok(new CustomerResponse(c.Id, c.Name, c.Email));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CustomerDto dto)
    {
        var c = new Customer { Name = dto.Name, Email = dto.Email };
        _db.Customers.Add(c);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = c.Id }, new CustomerResponse(c.Id, c.Name, c.Email));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CustomerDto dto)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();

        c.Name = dto.Name;
        c.Email = dto.Email;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();

        _db.Customers.Remove(c);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Orders
            .Include(o => o.Customer)
            .Select(o => new OrderResponse(o.Id, o.Customer.Name, o.ProductName, o.Quantity, o.TotalPrice, o.CreatedAt))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var o = await _db.Orders.Include(o => o.Customer).FirstOrDefaultAsync(o => o.Id == id);
        if (o is null) return NotFound();

        return Ok(new OrderResponse(o.Id, o.Customer.Name, o.ProductName, o.Quantity, o.TotalPrice, o.CreatedAt));
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderDto dto)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId);
        if (!customerExists) return BadRequest("Покупатель не найден.");

        var o = new Order
        {
            CustomerId = dto.CustomerId,
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            TotalPrice = dto.TotalPrice,
            CreatedAt = DateTime.UtcNow
        };

        _db.Orders.Add(o);
        await _db.SaveChangesAsync();
        await _db.Entry(o).Reference(x => x.Customer).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = o.Id },
            new OrderResponse(o.Id, o.Customer.Name, o.ProductName, o.Quantity, o.TotalPrice, o.CreatedAt));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, OrderDto dto)
    {
        var o = await _db.Orders.FindAsync(id);
        if (o is null) return NotFound();

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId);
        if (!customerExists) return BadRequest("Покупатель не найден.");

        o.CustomerId = dto.CustomerId;
        o.ProductName = dto.ProductName;
        o.Quantity = dto.Quantity;
        o.TotalPrice = dto.TotalPrice;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var o = await _db.Orders.FindAsync(id);
        if (o is null) return NotFound();

        _db.Orders.Remove(o);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
