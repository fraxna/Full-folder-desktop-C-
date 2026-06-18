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
    public partial class FrmPembeli : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public FrmPembeli()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(Model.cPass == false)
            {
                ucOrder1.BringToFront();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Model.cPass == false)
            {
                if (Order.Added == true)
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
                            command.Parameters.AddWithValue("@a", Order.idOrder);
                            command.ExecuteNonQuery();

                            sql = "DELETE FROM HeaderOrder WHERE OrderID LIKE @a";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", Order.idOrder);
                            command.ExecuteNonQuery();

                            MessageBox.Show("Data Order " + Order.idOrder + " Telah Terhapus :(");

                            Order.orderDelete = string.Empty;

                            ucChangePass1.BringToFront();
                            Order.Added = false;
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
                    ucChangePass1.BringToFront();
                }
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (Model.cPass == false)
            {
                if (Model.cPass == false)
                {
                    if (Order.Added == true)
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
                                command.Parameters.AddWithValue("@a", Order.idOrder);
                                command.ExecuteNonQuery();

                                sql = "DELETE FROM HeaderOrder WHERE OrderID LIKE @a";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@a", Order.idOrder);
                                command.ExecuteNonQuery();

                                MessageBox.Show("Data Order " + Order.idOrder + " Telah Terhapus :(");

                                Order.orderDelete = string.Empty;
                                Order.Added = false;

                                this.Close();
                                Form1 f1 = new Form1();
                                f1.Show();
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
                        Form1 f1 = new Form1();
                        f1.Show();
                    }
                }
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void FrmPembeli_Load(object sender, EventArgs e)
        {
            lNama.Text = Model.name;
            ucOrder1.BringToFront();
        }
    }
}
