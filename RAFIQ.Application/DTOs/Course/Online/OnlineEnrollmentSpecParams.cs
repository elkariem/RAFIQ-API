using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Online
{
    public class OnlineEnrollmentSpecParams
    {
        // Pagination
        private const int MaxPageSize = 10;

        private int pageSize = 5;

        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxPageSize ? MaxPageSize : value; }
        }

        public int PageIndex { get; set; } = 1;

        // Sorting
        public string? Sort { get; set; }

        // Filteration
        public int? OnlineCourseId { get; set; }

    }
}
