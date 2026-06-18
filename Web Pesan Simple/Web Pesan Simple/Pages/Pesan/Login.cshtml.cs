using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Web_Pesan_Simple.Pages.Pesan
{
    public class LoginModel : PageModel
    {
        public SqlConnection Connection = new SqlConnection(Koneksi.Conn);
        public SqlDataAdapter adapter;
        public SqlDataReader reader;
        public SqlCommand command;
        public DataTable table;
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string Password { get; set; }

        public IActionResult OnGet()
        {
            if(Member.Pesan != false)
            {
                TempData["Login"] = "Mohon Selesaikan Proses Pemesanan";
                return RedirectToPage("/Pesan/Pesan");
            }
            else
            {
                Member.Cpass = false;
                return Page();
            }
        }

        public IActionResult OnPostLogin()
        {
            if (Email.Contains("@gmail.com"))
            {
                string Login = "SELECT Ms.MemberID, Ms.Name " +
                    "FROM MsMember AS Ms " +
                    "JOIN MemberDetail AS Md ON Ms.MemberID = Md.MemberID " +
                    "WHERE Ms.Email = @a AND Md.Password = @b";
                command = new SqlCommand(Login, Connection);
                command.Parameters.AddWithValue("@a", Email);
                command.Parameters.AddWithValue("@b", Password);
                adapter = new SqlDataAdapter(command);
                table = new DataTable();

                Connection.Open();
                adapter.Fill(table);
                Connection.Close();

                if (table.Rows.Count > 0)
                {
                    return RedirectToPage("/Pesan/Pesan");
                }
                else
                {
                    TempData["Login"] = "Email Atau Password Salah, Login Gagal";
                    return Page();
                }
            }
            else
            {
                TempData["Login"] = "Email Harus Menggunakan @gmail.com, Login Gagal";
                return Page();
            }
        }
    }
}
