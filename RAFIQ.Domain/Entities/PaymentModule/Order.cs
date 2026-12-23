using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.PaymentModule
{
    public class Order : BaseEntity
    {
        public string currency { get; set; } = "EGP";
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus OrderStatus { get; set; } = OrderStatus.PendingPayment;

        public string StudentId { get; set; }
        public int? BatchId { get; set; }
        public int? CourseId { get; set; }
    }
}
