using InventoryService.Data;
using InventoryService.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public InventoryController(InventoryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetInventory()
        {
            var products = await _context.Products
            .AsNoTracking()
            .ToListAsync();

            return Ok(products);
        }

        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveStock(
        [FromBody] ReserveStockRequest request)
        {

            if(request.Quantity <= 0)
            {
                return BadRequest("Quantity must be greater than zero.");
            }

            var affectedRows = await _context.Products
                .Where(p =>
                    p.Id == request.ProductId &&
                    p.AvailableQuantity >= request.Quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        p => p.AvailableQuantity,
                        p => p.AvailableQuantity - request.Quantity));

            if (affectedRows == 0)
            {
                var productExists = await _context.Products
                    .AnyAsync(p => p.Id == request.ProductId);

                if (!productExists)
                {
                    return NotFound("Product not found.");
                }

                return Conflict("Insufficient stock available.");
            }

            return Ok(new
            {
                Message = "Stock reserved successfully.",
                request.ProductId,
                request.Quantity
            });
        }

        [HttpPost("products/lookup")]
        public async Task<IActionResult> GetProducts([FromBody] ProductLookupRequest request, 
            CancellationToken cancellationToken)
        {
            if (request.ProductIds.Any(id => id <= 0))
            {
                return BadRequest("Invalid Product IDs.");
            }

            var productIds = request.ProductIds.Distinct().ToList();

            var products = await _context.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.UnitPrice,
                    p.AvailableQuantity
                })
                .ToListAsync(cancellationToken);

            return Ok(products);
        }
    }
}
