using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Xml.Linq;

namespace webPesan.Pages.order
{
    public class NavModel : PageModel
    {
        public SqlConnection Connection = new SqlConnection(koneksi.DefaultConnection);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string idChef = string.Empty;

        public readonly IConfiguration _config;

        public NavModel (IConfiguration config)
        {
            _config = config;
        }

        [BindProperty] public int ID_Dipilih { get; set; }
        [BindProperty] public int ID_Menu {  get; set; }
        [BindProperty] public int Qty { get; set; }
        [BindProperty] public int total {  get; set; }
        [BindProperty] public string namaPiliH {  get; set; }
        [BindProperty] public int ID_DELETE_REAL { get; set; }

        public List<Menu> menus { get; set; } = new();
        public List<PilihMenu> pilihMenus { get; set; } = new();
        public List<showPilih> showPilihs { get; set; } = new();
        public string namaMem { get; set; }

        public void OnPostPesan()
        {
            Model.Added = false;
            Model.ORDERID = "";
            OnGet();
        }

        public void OnGet()
        {
            Connection.Close();
            Connection.Open();
            string sql = "SELECT * FROM MsMenu";
            command = new SqlCommand (sql, Connection);
            reader = command.ExecuteReader();

            while (reader.Read())
            {
                menus.Add(new Menu
                {
                    ID_Menu = reader.GetInt32(0),
                    Nama = reader.GetString(1),
                    Price = reader.GetInt32(2),
                    Foto = reader.GetString(3)
                });
            }
            reader.Close();

            sql = "SELECT dO.DetailID, dO.OrderID, dO.MenuID, m.Name, dO.Qty, dO.Price, hO.Payment " +
                            "FROM DetailOrder AS dO " +
                            "JOIN HeaderOrder AS hO ON dO.OrderID = hO.OrderID " +
                            "JOIN MsMenu AS m ON dO.MenuID = m.MenuID " +
                            "WHERE dO.OrderID LIKE @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", Model.ORDERID);
            reader = command.ExecuteReader();
            while (reader.Read())
            {
                showPilihs.Add(new showPilih
                {
                    ID_Detail_Pilih = reader.GetInt32(0),
                    OrderID_Pilih = reader.GetString(1),
                    IDMenu_Pilih = reader.GetInt32(2),
                    NamaMenu_Pilih = reader.GetString(3),
                    Qty_Pilih = reader.GetInt32(4),
                    Price_Pilih = reader.GetInt32(5),
                    Total_Pilih = reader.GetString(6)
                });
            }
            reader.Close();


            Connection.Close();

            namaMem = Model.nama;
        }

        public void OnPostPilih()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                string sql = "SELECT * FROM MsMenu WHERE MenuID = @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", ID_Dipilih);
                reader = command.ExecuteReader();

                while (reader.Read())
                {

                    pilihMenus.Add(new PilihMenu
                    {
                        MenuIDPilih = reader.GetInt32(0),
                        NamaPilih = reader.GetString(1),
                        PricePilih = reader.GetInt32(2),
                        FotoPilih = reader.GetString(3)
                    });
                }
                reader.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                string sql = "SELECT * FROM MsMenu";
                command = new SqlCommand(sql, Connection);
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    menus.Add(new Menu
                    {
                        ID_Menu = reader.GetInt32(0),
                        Nama = reader.GetString(1),
                        Price = reader.GetInt32(2),
                        Foto = reader.GetString(3)
                    });
                }
                reader.Close();
                Connection.Close();
            }
        }

        public void OnPostInsert()
        {
            try
            {
                Connection.Open();

                if (total != 0 && Qty != 0 && ID_Menu != 0)
                {
                    if (Model.Added == false)
                    {
                        string sql = "SELECT TOP 1 " +
                            "mE.EmployeeID " +
                            "FROM MsEmployee AS mE " +
                            "JOIN MsChef AS c ON mE.EmployeeID = c.EmployeeID " +
                            "WHERE c.Handle < @a " +
                            "ORDER BY mE.EmployeeID DESC";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", 20);
                        reader = command.ExecuteReader();
                        reader.Read();
                        idChef = reader.GetString(0);
                        reader.Close();

                        sql = "INSERT INTO HeaderOrder (EmployeeID, MemberID, Date, Payment, Bank) " +
                            "VALUES (@a, @b, @c, @d, @e)";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", idChef);
                        command.Parameters.AddWithValue("@b", Model.id);
                        command.Parameters.AddWithValue("@c", DateTime.Now.ToString("d", new CultureInfo("en-US")));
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
                        command.Parameters.AddWithValue("@e", "Pending");
                        command.ExecuteNonQuery();

                        sql = "SELECT Handle FROM MsChef WHERE EmployeeID LIKE @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", idChef);
                        reader = command.ExecuteReader();
                        reader.Read();
                        int Handle = reader.GetInt32(0);
                        reader.Close();

                        sql = "UPDATE MsChef SET Handle = @a WHERE EmployeeID LIKE @b";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", Handle + 1);
                        command.Parameters.AddWithValue("@b", idChef.ToString());
                        command.ExecuteNonQuery();

                        TempData["mm"] = "Menu " + namaPiliH + " Telah Di Tambahkan Ke Keranjang";

                        Model.Added = true;
                        OnGet();
                    }
                    else
                    {
                        string sql = "SELECT TOP 1 " +
                            "mE.EmployeeID " +
                            "FROM MsEmployee AS mE " +
                            "JOIN MsChef AS c ON mE.EmployeeID = c.EmployeeID " +
                            "WHERE c.Handle < @a " +
                            "ORDER BY mE.EmployeeID DESC";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", 20);
                        reader = command.ExecuteReader();
                        reader.Read();
                        idChef = reader.GetString(0);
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
                        command.Parameters.AddWithValue("@e", "Pending");
                        command.ExecuteNonQuery();

                        TempData["mm"] = "Menu " + namaPiliH + " Telah Di Tambahkan Ke Keranjang";
                        OnGet();
                    }
                }
                else
                {
                    TempData["mm"] = "Mohon Isi Seluruh Data";
                    OnGet();
                    return;
                }
            }
            catch (Exception ex)
            {
                return;
            }
            finally
            {
                Connection.Close();
            }
        }

        public void OnPostDelete()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                string sql = "SELECT Payment FROM HeaderOrder WHERE OrderID LIKE @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", Model.ORDERID);
                reader = command.ExecuteReader();
                reader.Read();
                string t1 = reader.GetString(0);
                reader.Close();

                sql = "SELECT Price FROM DetailOrder WHERE DetailID = @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", ID_DELETE_REAL);
                reader = command.ExecuteReader();
                reader.Read();
                int t2 = reader.GetInt32(0);
                reader.Close();

                int t3 = Convert.ToInt32(t1);
                int tt = t3 - t2;

                sql = "UPDATE HeaderOrder SET Payment = @a " +
                    "WHERE OrderID LIKE @b";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", tt);
                command.Parameters.AddWithValue("@b", Model.ORDERID);
                command.ExecuteNonQuery();

                sql = "DELETE FROM DetailOrder WHERE DetailID = @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", ID_DELETE_REAL);
                command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                TempData["mm"] = ex.Message;
                return;
            }
            finally
            {
                if (Model.ORDERID != "")
                {
                    string sql = "SELECT Payment FROM HeaderOrder WHERE OrderID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Model.ORDERID.ToString());
                    reader = command.ExecuteReader();
                    reader.Read();
                    int tt = Convert.ToInt32(reader.GetString(0));
                    reader.Close();
                }

                Connection.Close();

                OnGet();
            }
        }

        public IActionResult OnPostLogout()
        {
            if (Model.cpass == false)
            {
                return RedirectToPage("login");
            }
            else
            {
                return Page();
            }
        }
        
    }

    public class showPilih
    {
        public int ID_Detail_Pilih { get; set; }
        public string OrderID_Pilih { get; set; }
        public int IDMenu_Pilih { get; set; }
        public string NamaMenu_Pilih { get; set; }
        public int Qty_Pilih { get; set; }
        public int Price_Pilih { get; set; }
        public string Total_Pilih { get; set; }
    }

    public class Menu
    {
        public int ID_Menu { get; set; }
        public string Nama { get; set; }
        public int Price { get; set; }
        public string Foto { get; set; }
    }

    public class PilihMenu
    {
        public int MenuIDPilih { get; set; }
        public string NamaPilih { get; set; }
        public int PricePilih { get; set; }
        public string FotoPilih { get; set; }
    }

    public class member
    {
        public string nama { get; set; }
    }
}
