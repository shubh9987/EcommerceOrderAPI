using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcommerceOrderAPI.Data;
using EcommerceOrderAPI.DTOs;
using EcommerceOrderAPI.Models;

namespace EcommerceOrderAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public OrderController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public IActionResult CreateOrder(OrderDto dto)
    {
        var order = new Order
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            UserId = 1
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        return Ok(order);
    }

    [Authorize]
    [HttpGet]
    public IActionResult GetOrders()
    {
        return Ok(_context.Orders.ToList());
    }
}