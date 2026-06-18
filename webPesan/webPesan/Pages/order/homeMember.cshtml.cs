using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Globalization;

namespace webPesan.Pages.order
{
    public class homeMemberModel : PageModel
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public string pathFoto = string.Empty;
        public string p = string.Empty;
        public string K = string.Empty;
        public string H = string.Empty;
        [BindProperty]public int ID_DELETE_REAL { get; set; }
        [BindProperty]public int total {  get; set; }
        [BindProperty]public int Qty { get; set; }
        [BindProperty]public int ID_Menu { get; set; }
        [BindProperty]public string namaPilih { get; set; }
        [BindProperty] public int PRICE_DELETE_REAL { get; set; }
        [BindProperty]public int OH_DELETE_REAL { get; set; }
        [BindProperty]public string ODR_DELETE_REAL { get; set; }
        [BindProperty]public string Alamat { get; set; }
        [BindProperty] public string NoTelp { get; set; }

        public List<User> users { get; set; } = new();
        public List<displayMenu> displayMenus { get; set; } = new();
        public List<displayFoto> displayFotos { get; set; } = new();
        public List<pilih> pilihs { get; set; } = new();
        public List<keranjang> keranjangs { get; set; } = new();

        public readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public homeMemberModel(IConfiguration config, IWebHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        public IActionResult OnGet()
        {
            if (Model.cpass == false)
            {
                if (Model.Added == false)
                {
                    LoadU();
                }
                else
                {
                    LoadS();
                }
                return Page();
            }
            else
            {
                TempData["mm"] = "Setelah Mengganti Password Harap Log-Out Terlebih Dahulu";
                return RedirectToPage("/order/cpass");
            }
        }

        public void LoadU()
        {
            Pilih();
            Model.Added = false;
            Model.ORDERID = "";
        }
        public void LoadS()
        {
            Pilih();
        }

        public void Pilih()
        {
            showPilih();
            DeleteFoto();
            loadGambar();
        }

        public void OnPostBack()
        {
            Pilihhhhh.IDPilih = Pilihhhhh.IDPilih - 1;
            Pilih();
        }
        public void OnPostNext()
        {
            Pilihhhhh.IDPilih = Pilihhhhh.IDPilih + 1;
            Pilih();
        }

        public void showPilih()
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

            pilihs.Add(new pilih
            {
                MenuID = Pilihhhhh.IDPilih,
                NamaMenu = Pilihhhhh.Nama,
                priceMenu = Pilihhhhh.Price,
            });
            pathFoto = Pilihhhhh.Photo;

            Connection.Close();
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

                displayFotos.Add(new displayFoto
                {
                    fotoMenu = "/images/" + fileName,
                });
            }
            else
            {
                return;
            }
        }

        public void OnPostAdd()
        {
            insert();
            Pilih();
        }

        public void showKeranjang()
        {
            Connection.Close();
            Connection.Open();

            string sql = "SELECT dO.DetailID, dO.OrderID, dO.MenuID, m.Name, dO.Qty, dO.Price, hO.Payment " +
                            "FROM DetailOrder AS dO " +
                            "JOIN HeaderOrder AS hO ON dO.OrderID = hO.OrderID " +
                            "JOIN MsMenu AS m ON dO.MenuID = m.MenuID " +
                            "WHERE dO.OrderID LIKE @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", Model.ORDERID);
            reader = command.ExecuteReader();
            if (reader.Read())
            {
                keranjangs.Add(new keranjang
                {
                    ID = reader.GetInt32(0),
                    OrderID = reader.GetString(1),
                    Menu = reader.GetString(3),
                    Qty = reader.GetInt32(4),
                    Price = reader.GetInt32(5),
                    Total = reader.GetString(6),
                });
            }
            else
            {
                return;
            }

            reader.Close();
        }

        public void insert()
        {
            try
            {
                Connection.Open();

                if (Model.Added == false)
                {
                    string sql = "SELECT TOP 1 " +
                        "Ms.EmployeeID " +
                        "FROM MsEmployee AS Ms " +
                        "JOIN KID AS K ON Ms.EmployeeID = K.EmployeeID " +
                        "JOIN PID AS P ON K.PID = P.PID " +
                        "WHERE K.Handle != P.MaxHandle " +
                        "AND Ms.Position = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", "Cashire");
                    reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        p = reader.GetString(0);
                    }
                    else
                    {
                        TempData["mm"] = "Maaf, Saat Ini Sistem Mengalami Overload. Silahkan Coba Beberapa Saat Lagi.";
                        return;
                    }
                    reader.Close();

                    sql = "INSERT INTO HeaderOrder (EmployeeID, MemberID, Date, Payment, Bank) " +
                        "VALUES (@a, @b, @c, @d, @e)";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", p);
                    command.Parameters.AddWithValue("@b", Model.id);
                    command.Parameters.AddWithValue("@c", DateTime.Now);
                    command.Parameters.AddWithValue("@d", 0);
                    command.Parameters.AddWithValue("@e", "Pending");
                    command.ExecuteNonQuery();

                    sql = "SELECT TOP 1 " +
                        "OrderID FROM HeaderOrder " +
                        "ORDER BY OrderID DESC";
                    command = new SqlCommand(sql, Connection);
                    reader = command.ExecuteReader();
                    reader.Read();
                    Model.ORDERID = reader.GetString(0);
                    reader.Close();

                    sql = "SELECT Payment FROM HeaderOrder WHERE OrderID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Model.ORDERID);
                    reader = command.ExecuteReader();
                    reader.Read();
                    string bpayment = reader.GetString(0);
                    reader.Close();

                    int payment = Convert.ToInt32(bpayment);

                    sql = "UPDATE HeaderOrder SET Payment = @a WHERE OrderID LIKE @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", (payment + total).ToString());
                    command.Parameters.AddWithValue("@b", Model.ORDERID);
                    command.ExecuteNonQuery();

                    sql = "INSERT DetailOrder (OrderID, MenuID, Qty, Price, Status) " +
                        "VALUES (@a, @b, @c, @d, @e)";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Model.ORDERID);
                    command.Parameters.AddWithValue("@b", ID_Menu);
                    command.Parameters.AddWithValue("@c", Qty);
                    command.Parameters.AddWithValue("@d", total.ToString());
                    command.Parameters.AddWithValue("@e", "Pay");
                    command.ExecuteNonQuery();

                    sql = "SELECT Handle FROM KID WHERE EmployeeID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", p);
                    reader = command.ExecuteReader();
                    reader.Read();
                    int Handle = reader.GetInt32(0);
                    reader.Close();

                    sql = "UPDATE KID SET Handle = @a WHERE EmployeeID LIKE @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Handle + 1);
                    command.Parameters.AddWithValue("@b", p.ToString());
                    command.ExecuteNonQuery();

                    Model.Added = true;

                }
                else
                {
                    string sql = "SELECT Payment FROM HeaderOrder WHERE OrderID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Model.ORDERID);
                    reader = command.ExecuteReader();
                    reader.Read();
                    string bpayment = reader.GetString(0);
                    reader.Close();

                    int payment = Convert.ToInt32(bpayment);

                    sql = "UPDATE HeaderOrder SET Payment = @a WHERE OrderID LIKE @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", (payment + total).ToString());
                    command.Parameters.AddWithValue("@b", Model.ORDERID);
                    command.ExecuteNonQuery();

                    sql = "INSERT DetailOrder (OrderID, MenuID, Qty, Price, Status) " +
                        "VALUES (@a, @b, @c, @d, @e)";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Model.ORDERID);
                    command.Parameters.AddWithValue("@b", ID_Menu);
                    command.Parameters.AddWithValue("@c", Qty);
                    command.Parameters.AddWithValue("@d", total.ToString());
                    command.Parameters.AddWithValue("@e", "Pending");
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                TempData["mm"] = "Eror at : " + ex.Message;
                return;
            }
            finally
            {
                Connection.Close();
            }
        }

        public void OnPostPesan()
        {
            if(Model.Added == true)
            {
                Model.ORDERID = "";
                Pilih();
            }
            else
            {
                TempData["mm"] = "Silahkan Tambahkan Menu Pada Keranjang Terlebih Dahulu";
                Pilih();
            }
        }

        public void OnPostCancel()
        {
            Connection.Close();
            Connection.Open();

            string sql = "DELETE FROM DetailOrder WHERE OrderID = @a";
            command = new SqlCommand (sql, Connection);
            command.Parameters.AddWithValue("@a", Model.ORDERID);
            command.ExecuteNonQuery();

            sql = "DELETE FROM HeaderOrder WHERE OrderID = @a";
            command = new SqlCommand (sql, Connection);
            command.Parameters.AddWithValue("@a", Model.ORDERID);
            command.ExecuteNonQuery();

            Connection.Close();
            LoadU();
        }

        public void OnPostDelete()
        {
            DeleteKeranjang();
            showKeranjang();
            Pilih();
        }

        public void DeleteKeranjang()
        {
            Connection.Close();
            Connection.Open();
            string sql = "DELETE FROM DetailOrder WHERE DetailID = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", ID_DELETE_REAL);
            command.ExecuteNonQuery();

            sql = "UPDATE HeaderOrder SET Payment = @a WHERE OrderID = @b";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", OH_DELETE_REAL - PRICE_DELETE_REAL);
            command.Parameters.AddWithValue("@b", ODR_DELETE_REAL);
            command.ExecuteNonQuery();

            Connection.Close();
        }

    }
    public class User
    {
        public string Name { get; set; }
        public int total {  get; set; }
        public string Nohp { get; set; }
    }

    public class displayMenu
    {
        public int MenuID { get; set; }
        public string NamaMenu { get; set; }
        public int priceMenu { get; set; }
        public string fotoMenu {  get; set; }
    }

    public class pilih
    {
        public int MenuID { get; set; }
        public string NamaMenu { get; set; }
        public int priceMenu { get; set; }
    }

    public class displayFoto
    {
        public string fotoMenu { get; set; }
    }

    public class keranjang
    {
        public int ID { get; set; }
        public string OrderID { get; set; }
        public string Menu {  get; set; }
        public int Qty {  get; set; }
        public int Price { get; set; }
        public string Total { get; set; }
    }
}
