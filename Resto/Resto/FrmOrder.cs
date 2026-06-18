using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;

namespace Resto
{
    public partial class FrmOrder : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string idChef = string.Empty;
        public string idOrder = string.Empty;
        public int price = 0;
        public int qty = 0;
        public int total = 0;
        public int idMenu = 0;
        public bool Added = false;
        public string fotoMenu = string.Empty;
        public string orderDelete = string.Empty;
        public int idDelete = 0;
        public string menuDelete = string.Empty;


        public FrmOrder()
        {
            InitializeComponent();
        }

        private void FrmOrder_Load(object sender, EventArgs e)
        {
            ShowData();
            showdata2();
            tQty.Text = 1.ToString();
            idOrder = string.Empty;
        }

        private void ShowData()
        {
            string sql = "SELECT * FROM MsMenu";
            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Close();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Menu";
            dataGridView1.Columns[2].HeaderText = "Price";
            dataGridView1.Columns[3].Visible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            idOrder = string.Empty;

            Added = false;

            showdata2();
        }

        private void tQty_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tQty.Text))
            {
                if (int.TryParse(tQty.Text, out qty))
                {
                    total = qty * price;
                    tPrice.Text = "Rp." + total.ToString("N0", new CultureInfo("id-ID"));
                }
                else
                {
                    MessageBox.Show("Qty Hanya Boleh Meggunkan Angka Saja");
                    return;
                }
            }
            else
            {
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Added == true)
            {
                DialogResult result = MessageBox.Show("Jika Anda Kembali Saat Proses Pemesanan, Mungkin Data Pemesanan Anda Akan Terhapus. Apakah Anda Ingin Kembali ? ", "Konfirmasi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        Connection.Close();
                        Connection.Open();

                        string sql = "DELETE FROM DetailOrder WHERE OrderID LIKE @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", idOrder);
                        command.ExecuteNonQuery();

                        sql = "DELETE FROM HeaderOrder WHERE OrderID LIKE @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", idOrder);
                        command.ExecuteNonQuery();

                        MessageBox.Show("Data Order " + idOrder + " Telah Terhapus :(");

                        orderDelete = string.Empty;

                        this.Close();
                        FrmMemberNav nav = new FrmMemberNav();
                        nav.Show();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                        return;
                    }
                    finally
                    {
                        Connection.Close();
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                this.Close();
                FrmMemberNav nav = new FrmMemberNav();
                nav.Show();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count >0)
            {
                tNama.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                idMenu = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                fotoMenu = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                price = Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value);

                tQty_TextChanged(sender, e);

                pMenu.ImageLocation = fotoMenu;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Open();

                if(!string.IsNullOrEmpty(tPrice.Text) && !string.IsNullOrEmpty(tQty.Text) && !string.IsNullOrEmpty(tNama.Text))
                {
                    if(int.TryParse(tQty.Text, out int qty))
                    {
                        if (Added == false)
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
                            command.Parameters.AddWithValue("@c", DateTime.Now.ToString("d"));
                            command.Parameters.AddWithValue("@d", 0);
                            command.Parameters.AddWithValue("@e", "Pending");
                            command.ExecuteNonQuery();

                            sql = "SELECT TOP 1 " +
                                "OrderID FROM HeaderOrder " +
                                "ORDER BY OrderID DESC";
                            command = new SqlCommand(sql, Connection);
                            reader = command.ExecuteReader();
                            reader.Read();
                            idOrder = reader.GetString(0);
                            reader.Close();

                            sql = "SELECT Payment FROM HeaderOrder WHERE OrderID LIKE @a";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", idOrder);
                            reader = command.ExecuteReader();
                            reader.Read();
                            string bpayment = reader.GetString(0);
                            reader.Close();

                            int payment = Convert.ToInt32(bpayment);

                            sql = "UPDATE HeaderOrder SET Payment = @a WHERE OrderID LIKE @b";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", (payment + total).ToString());
                            command.Parameters.AddWithValue("@b", idOrder);
                            command.ExecuteNonQuery();

                            sql = "INSERT DetailOrder (OrderID, MenuID, Qty, Price, Status) " +
                                "VALUES (@a, @b, @c, @d, @e)";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", idOrder);
                            command.Parameters.AddWithValue("@b", idMenu);
                            command.Parameters.AddWithValue("@c", qty);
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

                            MessageBox.Show("Menu " + tNama.Text + " Telah Di Tambahkan Ke Keranjang");

                            Added = true;

                            clear();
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

                            sql = "SELECT TOP 1 " +
                                "OrderID FROM HeaderOrder " +
                                "ORDER BY OrderID DESC";
                            command = new SqlCommand(sql, Connection);
                            reader = command.ExecuteReader();
                            reader.Read();
                            idOrder = reader.GetString(0);
                            reader.Close();

                            sql = "SELECT Payment FROM HeaderOrder WHERE OrderID LIKE @a";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", idOrder);
                            reader = command.ExecuteReader();
                            reader.Read();
                            string bpayment = reader.GetString(0);
                            reader.Close();

                            int payment = Convert.ToInt32(bpayment);

                            sql = "UPDATE HeaderOrder SET Payment = @a WHERE OrderID LIKE @b";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", (payment + total).ToString());
                            command.Parameters.AddWithValue("@b", idOrder);
                            command.ExecuteNonQuery();

                            sql = "INSERT DetailOrder (OrderID, MenuID, Qty, Price, Status) " +
                                "VALUES (@a, @b, @c, @d, @e)";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", idOrder);
                            command.Parameters.AddWithValue("@b", idMenu);
                            command.Parameters.AddWithValue("@c", qty);
                            command.Parameters.AddWithValue("@d", total.ToString());
                            command.Parameters.AddWithValue("@e", "Pending");
                            command.ExecuteNonQuery();

                            MessageBox.Show("Menu " + tNama.Text + " Telah Di Tambahkan Ke Keranjang");

                            clear();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Form Qty Hanya Boleh Diisi Dengan Angka :)");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data Yang Dibutuhkan");
                    tQty.Text = 1.ToString();
                    return;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                string sql = "SELECT Payment FROM HeaderOrder WHERE OrderID = @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", idOrder.ToString());
                reader = command.ExecuteReader();
                reader.Read();
                int tt = Convert.ToInt32(reader.GetString(0));
                reader.Close();

                lTotal.Text = "Rp." + tt.ToString("N0", new CultureInfo("id-ID"));

                Connection.Close();
                showdata2();
            }
        }


        private void showdata2()
        {
            try
            {
                Connection.Close();
                Connection.Open();
                
               string sql = "SELECT dO.DetailID, dO.OrderID, dO.MenuID, m.Name, dO.Qty, dO.Price, hO.Payment " +
                    "FROM DetailOrder AS dO " +
                    "JOIN HeaderOrder AS hO ON dO.OrderID = hO.OrderID " +
                    "JOIN MsMenu AS m ON dO.MenuID = m.MenuID " +
                    "WHERE dO.OrderID LIKE @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", idOrder);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                adapter.Fill(tabel);
                if (tabel.Rows.Count > 0)
                {
                    dataGridView2.DataSource = tabel;
                    dataGridView2.Columns[0].Visible = false;
                    dataGridView2.Columns[1].Visible = false;
                    dataGridView2.Columns[2].Visible = false;
                    dataGridView2.Columns[3].HeaderText = "Menu";
                    dataGridView2.Columns[4].HeaderText = "Qty";
                    dataGridView2.Columns[5].HeaderText = "Price";
                    dataGridView2.Columns[6].HeaderText = "Total";
                }
                else
                {
                    tabel = new DataTable();
                    tabel.Columns.Add("DetailID");
                    tabel.Columns.Add("OrderID");
                    tabel.Columns.Add("MenuID");
                    tabel.Columns.Add("Menu");
                    tabel.Columns.Add("Qty");
                    tabel.Columns.Add("Price");
                    tabel.Columns.Add("Total");

                    dataGridView2.DataSource = tabel;

                    dataGridView2.Columns[0].Visible = false;
                    dataGridView2.Columns[1].Visible = false;
                    dataGridView2.Columns[2].Visible = false;
                    dataGridView2.Columns[3].HeaderText = "Menu";
                    dataGridView2.Columns[4].HeaderText = "Qty";
                    dataGridView2.Columns[5].HeaderText = "Price";
                    dataGridView2.Columns[6].HeaderText = "Total";
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally 
            {
                Connection.Close(); 
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Menu " + menuDelete + " ?", "KONFIRMASI",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sql = "SELECT Payment FROM HeaderOrder WHERE OrderID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", orderDelete);
                    reader = command.ExecuteReader();
                    reader.Read();
                    string t1 = reader.GetString(0);
                    reader.Close();

                    sql = "SELECT Price FROM DetailOrder WHERE DetailID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", idDelete);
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
                    command.Parameters.AddWithValue("@b", orderDelete);
                    command.ExecuteNonQuery();

                    sql = "DELETE FROM DetailOrder WHERE DetailID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", idDelete);
                    command.ExecuteNonQuery();
                }
                else
                {
                    return;
                }
                }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                if (idOrder != "")
                {
                    string sql = "SELECT Payment FROM HeaderOrder WHERE OrderID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", idOrder.ToString());
                    reader = command.ExecuteReader();
                    reader.Read();
                    int tt = Convert.ToInt32(reader.GetString(0));
                    reader.Close();

                    lTotal.Text = "Rp." + tt.ToString("N0", new CultureInfo("id-ID"));
                }

                clear();

                Connection.Close();
                showdata2();
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView2.SelectedRows != null)
            {
                idDelete = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
                orderDelete = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                menuDelete = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                tNama.Text = menuDelete;
                tQty.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
                tPrice.Text = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            }
            else
            {
                return;
            }
        }

        private void clear()
        {
            tNama.Text = string.Empty;
            tQty.Text = string.Empty;
            tPrice.Text = string.Empty;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
