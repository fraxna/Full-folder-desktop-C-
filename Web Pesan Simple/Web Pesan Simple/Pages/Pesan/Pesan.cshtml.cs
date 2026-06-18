using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_Pesan_Simple.Pages.Pesan
{
    public class PesanModel : PageModel
    {
        public void OnGet()
        {
            Member.Pesan = true;
        }
    }
}
