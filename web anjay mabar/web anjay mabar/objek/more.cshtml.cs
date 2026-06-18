using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace web_anjay_mabar.objek
{
    public class moreModel : PageModel
    {
        private readonly MyDbContext _context;

        [BindProperty]

        public Player NewPlayer { get; set; }

        public moreModel(MyDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            _context.more.Add(NewPlayer);

            _context.SaveChanges();

            return RedirectToPage(); 
        }
    }
}
