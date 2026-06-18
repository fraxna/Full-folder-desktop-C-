using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace webPesan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CekPesan : ControllerBase
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlDataAdapter adapter;
        public SqlDataReader reader;
        public DataTable table;
        public SqlCommand command;

        [HttpPost("cekPesan")]
        public IActionResult cekPesan()
        {
            Connection.Close();
            Connection.Open();

            string cek = "SELECT COUNT(DetailID) FROM DetailOrder WHERE OrderID = @a";
            command = new SqlCommand(cek, Connection);
            command.Parameters.AddWithValue("@a", Tumbas.OrderID);
            adapter = new SqlDataAdapter(command);
            table = new DataTable();

            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                Connection.Close();
                var row = table.Rows[0];
                return Ok(row["DetailID"].ToString());
            }
            else
            {
                Connection.Close();
                return Ok("0");
            }
        }
    }
}
