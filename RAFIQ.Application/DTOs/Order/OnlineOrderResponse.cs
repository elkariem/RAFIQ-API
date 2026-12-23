using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Order
{
    public class OnlineOrderResponse
    {
        public int Id { get; set; }
        public string currency { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public int CourseId { get; set; }
        public string StudentId { get; set; }
    }
}
