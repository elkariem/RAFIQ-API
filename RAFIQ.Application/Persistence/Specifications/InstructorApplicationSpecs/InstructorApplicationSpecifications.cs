using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.InstructorApplicationSpecs
{
    public class InstructorApplicationSpecifications : BaseSpecification<InstructorApplication>
    {

        public InstructorApplicationSpecifications()
        {
            AddInclude(app => app.JobRole);
        }

        public InstructorApplicationSpecifications(int id) : base(app => app.Id == id)
        {
            AddInclude(app => app.JobRole);
        }

        public InstructorApplicationSpecifications(string id):base(app => app.UserId == id)
        {
            AddInclude(app => app.JobRole);
        }

        public InstructorApplicationSpecifications(ApplicationStauts applicationStauts):base(app => app.ApplicationStauts == applicationStauts)
        {
            
        }
    }
}
