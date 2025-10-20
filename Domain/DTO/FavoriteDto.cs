using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class FavoriteDto
    {
        public string Key { get; set; } = "";
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
    }

}
