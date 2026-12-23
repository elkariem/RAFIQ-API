using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.OrderSpecs
{
    public class OnlineOrderSpecifications : BaseSpecification<Order>
    {
        public OnlineOrderSpecifications(string studentId, int courseId) : base(order => order.StudentId == studentId && order.CourseId == courseId)
        {
            
        }
    }
}
