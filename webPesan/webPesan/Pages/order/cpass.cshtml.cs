using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace webPesan.Pages.order
{
    public class cpassModel : PageModel
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        [BindProperty] public string pOld {  get; set; }
        [BindProperty] public string pNew { get; set; }
        [BindProperty] public string pConfirm { get; set; }

        public IActionResult OnGet()
        {
            if(Model.Added == false)
            {
                return Page();
            }
            else
            {
                TempData["mm"] = "Mohon Selesaikan Proses Transaksi Anda";
                return RedirectToPage("/order/homeMember");
            }
        }

        public void OnPostCpasss()
        {
            Connection.Close();
            Connection.Open();

            string sql = "SELECT * FROM MsMemberDetail WHERE MemberID = @a AND Password = @b";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", Model.id);
            command.Parameters.AddWithValue("@b", pOld);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            adapter.Fill(tabel);

            if(tabel.Rows.Count > 0)
            {
                if(pNew == pConfirm)
                {
                    sql = "UPDATE MsMemberDetail SET Password = @a WHERE MemberID = @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", pConfirm);
                    command.Parameters.AddWithValue("@b", Model.id);
                    command.ExecuteNonQuery();
                    
                    Model.cpass = true;
                }
                else
                {
                    TempData["mm"] = "Password Baru Invalid, Mohon Cek Form Password New Dan Password Confirm";
                    return;
                }
            }
            else
            {
                TempData["mm"] = "Password Lama Invalid";
                return;
            }
        }
    }
}
