using System.ComponentModel.DataAnnotations;

namespace Razor_pages.Models
{
    public class Author
    {
        public int Id { get; set; }

    
        public required string Name { get; set; }

        public string ? Bio { get; set; }

        public  string? PhotoUrl { get; set; }
    }
}
