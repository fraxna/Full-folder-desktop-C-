using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using webpin.Data;
using webpin.Models;

namespace webpin.Pages.Book
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext context;

        public IndexModel(AppDbContext context)
        {
            this.context = context;
        }

        public List<Books> Books { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Books = await context.Books.ToListAsync();
        }
    }
}
