using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPages.Data;
using Razor_pages.Models;

namespace Razor_pages.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly LibraryDbContext _context;

        public IndexModel(LibraryDbContext context)
        {
            _context = context;
        }

        // ✅ Fix CS8618 by initializing
        public List<Author> Authors { get; set; } = new List<Author>();

        public async Task OnGetAsync()
        {
            Authors = await _context.Authors.ToListAsync();
        }
    }
}
