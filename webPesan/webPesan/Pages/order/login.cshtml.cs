using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using Microsoft.Data.SqlClient;

namespace webPesan.order
{
    public class loginModel : PageModel
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public IActionResult OnGet()
        {
            if (Model.Added == false)
            {
                Model.cpass = false;
                return Page();
            }
            else
            {
                TempData["mm"] = "Mohon Selesaikan Proses Transaksi Anda";
                return RedirectToPage("/order/homeMember");
            }
        }

        [BindProperty] public string Email { get; set; }
        [BindProperty] public string Password { get; set; }

        public IActionResult OnPostLogin()
        {
            if (!string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Password))
            {
                string sql = "SELECT M.MemberID, M.Name, Handphone " +
                    "FROM MsMember AS M " +
                    "JOIN MemberDetail AS MD ON M.MemberID = MD.MemberID " +
                    "WHERE M.Email = @a AND MD.Password = @b";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", Email);
                command.Parameters.AddWithValue("@b", Password);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                Connection.Close();
                Connection.Open();
                adapter.Fill(tabel);
                Connection.Close();

                if (tabel.Rows.Count > 0)
                {
                    foreach (DataRow row in tabel.Rows)
                    {
                        Model.id = row["MemberID"].ToString();
                        Model.nama = row["Name"].ToString();
                        Model.Nohp = row["Handphone"].ToString();
                    }
                    Pilihhhhh.IDPilih = 0;
                    HttpContext.Session.SetString("Nama", "Welcome, " + Model.nama);
                    return RedirectToPage("homeMember");
                }
                else
                {
                    TempData["Kosong"] = "Email atau Password salah!";
                    return Page();
                }
            }
            else
            {
                TempData["Kosong"] = "Mohon Isi Seluruh Data Terlebih Dahulu";
                return Page();
            }
        }
}
}
