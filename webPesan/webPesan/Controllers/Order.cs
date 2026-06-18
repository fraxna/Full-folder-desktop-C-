using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using webPesan.Pages.order;

namespace webPesan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class Order : ControllerBase
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string pathFoto;
        public string fotoMenu;

        private readonly IWebHostEnvironment _env;

        public Order(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult showPilih()
        {
            Connection.Close();
            Connection.Open();

            string sql = "SELECT * FROM MsMenu WHERE MenuID = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", Pilihhhhh.IDPilih);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            adapter.Fill(tabel);

            if (tabel.Rows.Count > 0)
            {
                reader = command.ExecuteReader();
                reader.Read();
                Pilihhhhh.Nama = reader.GetString(1);
                Pilihhhhh.Price = reader.GetInt32(2);
                Pilihhhhh.Photo = reader.GetString(3);
                reader.Close();
            }
            else
            {
                sql = "SELECT TOP 1 * FROM MsMenu " +
                    "ORDER BY MenuID DESC";
                command = new SqlCommand(sql, Connection);
                reader = command.ExecuteReader();
                reader.Read();
                Pilihhhhh.IDPilih = reader.GetInt32(0);
                Pilihhhhh.Nama = reader.GetString(1);
                Pilihhhhh.Price = reader.GetInt32(2);
                Pilihhhhh.Photo = reader.GetString(3);
                reader.Close();
            }

            pathFoto = Pilihhhhh.Photo;

            Connection.Close();

            return Ok(new
            {
                MenuID = Pilihhhhh.IDPilih,
                Name = Pilihhhhh.Nama,
                Harga = Pilihhhhh.Price,
                Foto = fotoMenu
            });
        }

        public void DeleteFoto()
        {
            string folder = Path.Combine(_env.WebRootPath, "images");

            if (Directory.Exists(folder))
            {
                string[] files = Directory.GetFiles(folder);

                foreach (var file in files)
                {
                    System.IO.File.Delete(file);
                }
            }
        }


        public void loadGambar()
        {
            if (!string.IsNullOrEmpty(pathFoto))
            {
                string pathDB = pathFoto;
                string fileName = Path.GetFileName(pathDB);

                string targetFolder = Path.Combine(_env.WebRootPath, "images");
                string targetPath = Path.Combine(targetFolder, fileName);

                if (!Directory.Exists(targetFolder))
                    Directory.CreateDirectory(targetFolder);

                if (!System.IO.File.Exists(targetPath))
                {
                    System.IO.File.Copy(pathDB, targetPath, true);
                }

                fotoMenu = "http://192.168.137.1:5000/images/" + fileName;
            }
            else
            {
                return;
            }
        }

    }
}
