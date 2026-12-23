using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Fav
{
    public class Wishlist 
    {
        public string Id { get; set; }
        public List<FavCourse> FavCourses { get; set; } = new List<FavCourse>();

    }
}
