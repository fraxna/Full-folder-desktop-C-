using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace webPesan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthLogin : ControllerBase
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        [HttpPost("LoginMem")]
        public IActionResult LoginMem([FromBody] LoginRequest request)
        {
            if (!string.IsNullOrEmpty(request.Email) && !string.IsNullOrEmpty(request.Password))
            {

                if (request.Email.Contains("@gmail.com"))
                {

                    string sql = @"SELECT M.MemberID, M.Name, M.Handphone 
                           FROM MsMember AS M 
                           JOIN MemberDetail AS MD ON M.MemberID = MD.MemberID 
                           WHERE M.Email = @a AND MD.Password = @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", request.Email);
                    command.Parameters.AddWithValue("@b", request.Password);
                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();

                    Connection.Open();
                    adapter.Fill(tabel);
                    Connection.Close();

                    if (tabel.Rows.Count > 0)
                    {
                        var row = tabel.Rows[0];

                        LoginAPI.IDMem = row["MemberID"].ToString();
                        LoginAPI.Nama = row["Name"].ToString();

                        return Ok("Selamat Datang, " + row["Name"]);
                    }
                    else
                    {
                        return Unauthorized("Email atau Password salah");
                    }
                }
                else
                {
                    return BadRequest("Email Harus Menggunakan '@gmail.com', Silahkan Coba Lagi");
                }
            }
            else
            {
                return BadRequest("Email dan Password wajib diisi");
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}