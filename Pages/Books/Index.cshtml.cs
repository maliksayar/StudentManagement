using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPages.Pages.Books
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
            // Normally you'd load books from a database here
            // For now it's just a static page, so nothing needed
        }
    }
}
