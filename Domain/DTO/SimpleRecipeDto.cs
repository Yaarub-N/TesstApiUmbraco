using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class SimpleRecipeDto
    {
        public string Title { get; set; } = "";
        public string? ImageUrl { get; set; }
        public string? Text { get; set; }
    }
}
