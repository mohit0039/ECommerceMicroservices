using System.ComponentModel.DataAnnotations;

namespace InventoryService.DTO
{
    public class ReserveStockRequest
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
