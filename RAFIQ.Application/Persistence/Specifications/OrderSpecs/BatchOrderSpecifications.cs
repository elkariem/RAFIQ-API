using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.OrderSpecs
{
    public class BatchOrderSpecifications : BaseSpecification<Order>
    {
        public BatchOrderSpecifications(string studentId, int batchId) : base(order => order.StudentId == studentId && order.BatchId == batchId)
        {
            
        }
    }
}
