using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class ucViewOrder : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int DetailIDOrder = 0;

        public ucViewOrder()
        {
            InitializeComponent();
        }

        private void ucViewOrder_Load(object sender, EventArgs e)
        {

        }

        public void ShowCB()
        {

            comboBox1.DataSource = null;
            comboBox1.Items.Clear();

            string sql = "SELECT DISTINCT HO.OrderID " +
                "FROM HeaderOrder AS HO " +
                "JOIN DetailOrder AS DO ON HO.OrderID = DO.OrderID " +
                "WHERE DO.Status = @a OR DO.Status = @b AND EmployeeID = @c";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", "Pending");
            command.Parameters.AddWithValue("@b", "Cooking");
            command.Parameters.AddWithValue("@c", Model.id);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            comboBox1.DisplayMember = string.Empty;
            comboBox1.ValueMember = string.Empty;
            comboBox1.Text = string.Empty;
            comboBox1.DataSource = null;

            if (tabel.Rows.Count > 0)
            {
                comboBox1.DisplayMember = "OrderID";
                comboBox1.ValueMember = "OrderID";
                comboBox1.Text = "OrderID";
                comboBox1.DataSource = tabel;
            }
            else
            {
                MessageBox.Show("Tidak Ada Orderan Untuk Saat Ini");
                return;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            showdata();
        }

        private void showdata()
        {
            string sql = "SELECT dO.DetailID, dO.OrderID, dO.MenuID, m.Name, dO.Qty, dO.Price, dO.Status " +
                "FROM DetailOrder AS dO " +
                "JOIN MsMenu AS m ON dO.MenuID = m.MenuID " +
                "JOIN HeaderOrder AS hO ON dO.OrderID = hO.OrderID " +
                    "WHERE hO.OrderID LIKE @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", comboBox1.Text);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.Rows.Clear();
            foreach (DataRow row in tabel.Rows)
            {
                dataGridView1.Rows.Add(row["DetailID"], row["Name"], row["Qty"], row["Status"]);
            }
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox cb = (ComboBox)(e.Control);
            cb.SelectedIndexChanged -= cbEvent;
            cb.SelectedIndexChanged += cbEvent;
            DetailIDOrder = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
        }

        private void cbEvent(object sender, EventArgs e)
        {
            try
            {
                ComboBox cb = (ComboBox)sender;

                if (DetailIDOrder == 0)
                {
                    return;
                }
                else
                {
                    if (cb.Text == "Pending")
                    {
                        Connection.Open();
                        string upd = "UPDATE DetailOrder SET Status = @a WHERE DetailID = @b";
                        command = new SqlCommand(upd, Connection);
                        command.Parameters.AddWithValue("@a", "Pending");
                        command.Parameters.AddWithValue("@b", DetailIDOrder);
                        command.ExecuteNonQuery();
                        Connection.Close();
                        DetailIDOrder = 0;

                        this.BeginInvoke(new Action(() =>
                        {
                            showdata();
                        }));
                    }
                    else
                    {
                        if (cb.Text == "Cooking")
                        {
                            Connection.Open();
                            string upd = "UPDATE DetailOrder SET Status = @a WHERE DetailID = @b";
                            command = new SqlCommand(upd, Connection);
                            command.Parameters.AddWithValue("@a", "Cooking");
                            command.Parameters.AddWithValue("@b", DetailIDOrder);
                            command.ExecuteNonQuery();
                            Connection.Close();
                            DetailIDOrder = 0;

                            this.BeginInvoke(new Action(() =>
                            {
                                showdata();
                            }));
                        }
                        else
                        {
                            if (cb.Text == "Delivery")
                            {
                                Connection.Open();
                                string upd = "UPDATE DetailOrder SET Status = @a WHERE DetailID = @b";
                                command = new SqlCommand(upd, Connection);
                                command.Parameters.AddWithValue("@a", "Delivery");
                                command.Parameters.AddWithValue("@b", DetailIDOrder);
                                command.ExecuteNonQuery();
                                Connection.Close();
                                DetailIDOrder = 0;

                                this.BeginInvoke(new Action(() =>
                                {
                                    showdata();
                                }));
                            }
                            else
                            {
                                DetailIDOrder = 0;

                                this.BeginInvoke(new Action(() =>
                                {
                                    showdata();
                                }));

                                return;
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();
                string sql = "SELECT MC.Handle " +
                    "FROM DetailOrder AS DO " +
                    "JOIN HeaderOrder AS HO ON DO.OrderID = HO.OrderID " +
                    "JOIN MsChef AS MC ON HO.EmployeeID = MC.EmployeeID " +
                    "WHERE DO.Status = @a AND DO.OrderID = @b";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", "Delivery");
                command.Parameters.AddWithValue("@b", comboBox1.Text);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                adapter.Fill(tabel);

                if (tabel.Rows.Count > 0)
                {
                    reader = command.ExecuteReader();
                    reader.Read();
                    int Handel = reader.GetInt32(0);
                    reader.Close();

                    int ak = Handel - 1;

                    sql = "UPDATE MsChef SET Handle = @a WHERE EmployeeID = @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ak);
                    command.Parameters.AddWithValue("@b", Model.id);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Pesanan " + comboBox1.Text + " Telah Selesai");
                    Connection.Close();

                    ShowCB();
                    showdata();
                }
                else
                {
                    sql = "SELECT M.Name " +
                        "FROM MsMenu AS M " +
                        "JOIN DetailOrder AS DO ON M.MenuID = DO.MenuID " +
                        "WHERE DO.Status != @a AND DO.OrderID = @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", "Delivery");
                    command.Parameters.AddWithValue("@b", comboBox1.Text);
                    reader = command.ExecuteReader();
                    reader.Read();
                    string NamaMenu = reader.GetString(0);
                    reader.Close();

                    MessageBox.Show("Menu " + NamaMenu + " Belum Terdelivery Silahkan Cek Lagi");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
