using System.ComponentModel.DataAnnotations;

namespace PaymentService.DTO
{
    public class CreatePaymentRequest
    {
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal Amount { get; set; }
    }
}
