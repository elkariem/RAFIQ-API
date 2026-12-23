using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Profile
{
    public class ProfilePictureSnapshot
    {
        public Stream ProfilePicture { get; set; }
        public string Name { get; set; }
        public long Length { get; set; }
    }
}
