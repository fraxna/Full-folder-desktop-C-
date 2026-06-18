using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Resto
{
    public partial class ucPayment : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public Int64 kembalian = 0;
        public Int64 Payment = 0;
        public bool Cash = false;

        public ucPayment()
        {
            InitializeComponent();
        }

        public void ShowCB()
        {
            string sql = "SELECT DISTINCT HO.OrderID " +
                "FROM HeaderOrder AS HO " +
                "JOIN DetailOrder AS DO ON HO.OrderID = DO.OrderID " +
                "WHERE DO.Status = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", "Delivery");
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Close();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            cbM.DataSource = null;
            cbM.Items.Clear();

            if (tabel.Rows.Count > 0)
            {
                cbM.DisplayMember = "OrderID";
                cbM.ValueMember = "OrderID";
                cbM.DataSource = tabel;
            }
            else
            {
                MessageBox.Show("Tidak Ada Orderan Untuk Saat Ini");
                return;
            }
        }

        public void show()
        {
            string sql = "SELECT M.Name, DO.Qty, DO.Price, HO.Payment " +
                "FROM DetailOrder AS DO " +
                "JOIN MsMenu AS M ON DO.MenuID = M.MenuID " +
                "JOIN HeaderOrder AS HO ON DO.OrderID = HO.OrderID " +
                "WHERE HO.OrderID = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", cbM.Text);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Close();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close() ;

            if(tabel.Rows.Count > 0)
            {
                dataGridView1.Rows.Clear();
                foreach(DataRow row in tabel.Rows)
                {
                    dataGridView1.Rows.Add(row["Name"], row["Qty"], row["Price"], row["Payment"]);
                    Int64.TryParse((string)row["Payment"], out Int64 ang);
                    Payment = ang;
                    lTotal.Text = Payment.ToString("N0", new CultureInfo("id-ID"));
                }
            }
            else
            {
                dataGridView1.Rows.Clear();
                return;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ucPayment_Load(object sender, EventArgs e)
        {
            cMet.Text = "Card";
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cMet.Text == "Card")
            {
                tKK.Visible = false;
                lKK.Visible = false;
                lB.Visible = true;
                cB.Visible = true;
                lTT.Text = "Card Number";
                Cash = false;
            }
            else
            {
                cB.Visible = false;
                lB.Visible = false;
                tKK.Visible = true;
                lKK.Visible = true;
                lTT.Text = "Pembayaran";
                Cash = true;
            }
        }

        private void tTT_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tTT.Text))
            {
                if (Cash == true)
                {
                    if (Int64.TryParse(tTT.Text, out Int64 ang))
                    {
                        Int64 a = ang;

                        kembalian = a - Payment;

                        tKK.Text = "Rp." + kembalian.ToString("N0", new CultureInfo("id-ID"));
                    }
                    else
                    {
                        MessageBox.Show("Form Pembayaran Hanya Boleh Berisis Angka");
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                if (!string.IsNullOrEmpty(tTT.Text) && !string.IsNullOrEmpty(cMet.Text))
                {
                    if (Int64.TryParse(tTT.Text, out Int64 ang))
                    {
                        if (cMet.Text == "Card")
                        {
                            if (!string.IsNullOrEmpty(cB.Text))
                            {
                                Connection.Close();
                                Connection.Open();

                                string sql = "UPDATE HeaderOrder SET Payment = @a, Bank = @c " +
                                        "WHERE OrderID = @b";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@a", ang.ToString("N0", new CultureInfo("id-ID")));
                                command.Parameters.AddWithValue("@b", cbM.Text);
                                command.Parameters.AddWithValue("@c", cB.Text.ToString());
                                command.ExecuteNonQuery();

                                sql = "UPDATE DetailOrder SET Status = @b " +
                                    "WHERE OrderID = @a";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@a", cbM.Text);
                                command.Parameters.AddWithValue("@b", "Pay");
                                command.ExecuteNonQuery();

                                Connection.Close();
                                ShowCB();
                                show();
                                clear();
                            }
                            else
                            {
                                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                                return;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(tKK.Text))
                            {
                                if (kembalian >= 0)
                                {
                                    Connection.Close();
                                    Connection.Open();

                                    string sql = "UPDATE HeaderOrder SET Payment = @a, Bank = @c " +
                                            "WHERE OrderID = @b";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@a", ang.ToString("N0", new CultureInfo("id-ID")));
                                    command.Parameters.AddWithValue("@b", cbM.Text);
                                    command.Parameters.AddWithValue("@c", cMet.Text.ToString());
                                    command.ExecuteNonQuery();

                                    sql = "UPDATE DetailOrder SET Status = @b " +
                                        "WHERE OrderID = @a";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@a", cbM.Text);
                                    command.Parameters.AddWithValue("@b", "Pay");
                                    command.ExecuteNonQuery();

                                    Connection.Close();
                                    ShowCB();
                                    show();
                                    clear();
                                }
                                else
                                {
                                    MessageBox.Show("Pembayaran Kurang " + kembalian.ToString("N0", new CultureInfo("id-ID")).Substring(1));
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Mohon Isi Seluruh Data Terlebih Dahulu");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Form Pembayaran Hanya Boleh Diisi Angka");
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
                ShowCB();
                show();
            }
        }

        private void clear()
        {
            tTT.Text = string.Empty;
            cB.Text = string.Empty;
            cMet.Text = string.Empty;
            tKK.Text = string.Empty;

            kembalian = 0;
            Payment = 0;
        }

        private void cbM_SelectedIndexChanged(object sender, EventArgs e)
        {
            show();
        }
    }
}
