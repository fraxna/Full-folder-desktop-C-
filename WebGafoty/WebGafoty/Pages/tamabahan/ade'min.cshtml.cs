using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using Microsoft.Data.SqlClient;



namespace WebGafoty.Pages.tamabahan
{
    public class ade_minModel : PageModel
    {
        public SqlConnection Connection = new SqlConnection(Koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public string judul_lagu;

        private readonly IConfiguration _config;

        public ade_minModel(IConfiguration config)
        {
            _config = config;
        }

        public List<siswa> Siswas { get; set; } = new();

        public void OnGet()
        {
            Connection.Close();
            Connection.Open();

            string sql = "SELECT * FROM lamguh";
            command = new SqlCommand(sql, Connection);
            reader = command.ExecuteReader();
            while (reader.Read())
            {
                Siswas.Add(new siswa
                {
                    ID_Playlist = reader.GetInt32(0),
                    Absen = reader.GetInt32(1),
                    Nama = reader.GetString(2),
                    Judul = reader.GetString(3),
                    Foto = (byte[])reader["foto"],
                    Lagu = (byte[])reader["lagunya"]
                });
            }
        }

        [BindProperty]public int absen {  get; set; }
        [BindProperty]public string nama { get; set; }
        [BindProperty]public string judul {  get; set; }
        [BindProperty]public IFormFile foto {  get; set; }
        [BindProperty]public IFormFile lagu { get; set; }


        public void showdata()
        {

        }

        public void OnPost()
        {
            try
            {
                if(foto != null)
                {
                    using (var memory = new MemoryStream())
                    {
                        foto.CopyTo(memory);
                        byte[] dataFto = memory.ToArray();

                        if(lagu != null)
                        {
                            using (var memo = new MemoryStream())
                            {
                                try
                                {
                                    Connection.Close();
                                    try
                                    {
                                        Connection.Open();

                                        lagu.CopyTo(memo);
                                        byte[] dataLgu = memo.ToArray();

                                        string sql = "INSERT INTO lamguh (No_Absen, Nama, Judul_Lagu, foto, lagunya) " +
                                                     "VALUES (@a, @b, @c, @d, @e)";
                                        command = new SqlCommand(sql, Connection);
                                        command.Parameters.AddWithValue("@a", absen);
                                        command.Parameters.AddWithValue("@b", nama);
                                        command.Parameters.AddWithValue("@c", judul);
                                        command.Parameters.AddWithValue("@d", dataFto);
                                        command.Parameters.AddWithValue("@e", dataLgu);
                                        command.ExecuteNonQuery();

                                        Connection.Close();
                                        Console.WriteLine("masuk ege");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.ToString());
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.ToString());
                                }
                            }
                        }
                        else
                        {
                            return;
                        }
                    }
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                OnGet();
            }
        }

        public void OnPostEdit()
        {
            Connection.Close();
            Connection.Open();
            string sql = "SELECT * FROM lamguh WHERE ID_Playlist = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", edit.IDPlaylist);
            reader = command.ExecuteReader();
            reader.Read();

            edit.ID_Edit = reader.GetInt32(0);
            edit.Absen_Edit = reader.GetInt32(1);
            edit.Nama_Edit = reader.GetString(2);
            edit.Judul_Edit = reader.GetString(3);
            edit.Foto_edit = (byte[])reader["foto"];
            edit.Lagu_Edit = (byte[])reader["lagunya"];

            Connection.Close();
        }
    }

    public class siswa
    {
        public int ID_Playlist { get; set; }
        public int Absen { get; set; }
        public string Nama { get; set; }
        public string Judul { get; set; }
        public byte[] Foto { get; set; }
        public byte[] Lagu { get; set; }
    }
}
