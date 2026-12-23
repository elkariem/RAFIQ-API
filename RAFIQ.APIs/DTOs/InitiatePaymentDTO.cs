using RAFIQ.Domain.Enums;

namespace RAFIQ.APIs.DTOs
{
    public class InitiatePaymentDTO
    {
        public int OrderId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
    }
}
