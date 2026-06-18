using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace webPesan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class Cpass : ControllerBase
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        [HttpPost("Cpassword")]

        public IActionResult Cpassword([FromBody] requestCpass request)
        {
            if(!string.IsNullOrEmpty(request.OldPass) && !string.IsNullOrEmpty(request.NewPass) &&
                !string.IsNullOrEmpty(request.ConPass))
            {
                string cek = "SELECT * FROM MemberDetail " +
                    "WHERE MemberID = @a AND  Password = @b";
                command = new SqlCommand(cek, Connection);
                command.Parameters.AddWithValue("@a", LoginAPI.IDMem);
                command.Parameters.AddWithValue("@b", request.OldPass);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                Connection.Open();
                adapter.Fill(tabel);
                Connection.Close();

                if (tabel.Rows.Count > 0)
                {
                    if (request.NewPass == request.ConPass)
                    {
                        string Cpass = "UPDATE MemberDetail SET Password = @a " +
                            "WHERE MemberID = @b";
                        command = new SqlCommand(Cpass, Connection);
                        command.Parameters.AddWithValue("@a", request.ConPass);
                        command.Parameters.AddWithValue("@b", LoginAPI.IDMem);
                        Connection.Open();
                        command.ExecuteNonQuery();
                        Connection.Close();

                        return Ok(new { message = "Password " + LoginAPI.Nama + " Telah Diubah, Mohon Login Ulang" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Password Lama Dan Password Baru Tidak Sama Harap Coba Lagi" });
                    }
                }
                else
                {
                    return Unauthorized(new { message =  "Password Lama Mungkin Salah Silahkan Coba Lagi" });
                }
            }
            else
            {
                return BadRequest(new { message = "Mohon Lengkapi Seluruh Data Yang Dibutuhkan, Dan Coba Lagi" });
            }
        }
    }

    public class requestCpass
    {
        public string OldPass { get; set; }
        public string NewPass { get; set; }
        public string ConPass { get; set; }
    }
}
