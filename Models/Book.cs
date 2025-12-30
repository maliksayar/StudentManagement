namespace Razor_pages.Models
{
    public class Book
    {
       
        public required int Id { get; set; }
        public required string Title { get; set; }

      
        public required string AuthorName { get; set; }

  
        public required string CategoryName { get; set; }

        public  string ? CoverImageUrl { get; set; }
    }
}
