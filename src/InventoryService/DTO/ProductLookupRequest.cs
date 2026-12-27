using System.ComponentModel.DataAnnotations;

namespace InventoryService.DTO
{
    public class ProductLookupRequest
    {
        [Required]
        [MinLength(1)]
        public List<int> ProductIds { get; set; } = [];
    }
}
