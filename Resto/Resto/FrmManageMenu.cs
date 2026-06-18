using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class FrmManageMenu : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string lokasiFoto;
        public string id;
        public string namaEdit;

        public FrmManageMenu()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Pilih Gambar";
            openFileDialog.Filter = "File Gambar|*.jpg;*.jpeg;*.png";

            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                tPhoto.Text = openFileDialog.FileName.ToString();
                
                pMenu.ImageLocation = openFileDialog.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tPrice.Text))
                {
                    if (Int32.TryParse(tPrice.Text, out Int32 price))
                    {
                        string sql = "INSERT INTO MsMenu (Name, Price, Photo) " +
                            "VALUES (@a, @b, @c)";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", tNama.Text);
                        command.Parameters.AddWithValue("@b", price);
                        command.Parameters.AddWithValue("@c", tPhoto.Text);
                        command.ExecuteNonQuery();

                        MessageBox.Show("Menu Baru Telah Di Tambahkan");

                        Clear();
                    }
                    else
                    {
                        MessageBox.Show("Form Price Hanya Boleh Menggunakan Angka Saja");
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Connection.Close();
                ShowData();
            }
        }

        public void ShowData()
        {
            string sql = "SELECT * FROM MsMenu";
            command = new SqlCommand (sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "ID Menu";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Harga Menu";
            dataGridView1.Columns[3].Visible = false;

            pMenu.ImageLocation = lokasiFoto;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows != null)
            {
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                namaEdit = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                tPrice.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                lokasiFoto = dataGridView1.CurrentRow.Cells[3].Value.ToString();

                tNama.Text = namaEdit;
                tPhoto.Text = lokasiFoto;
                pMenu.ImageLocation = lokasiFoto;
                tMenuID.Text = id.ToString();
            }
            else
            {
                return;
            }
        }

        private void FrmManageMenu_Load(object sender, EventArgs e)
        {
            ShowData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAdminNav show = new FrmAdminNav();
            show.Show();
        }

        private void Clear()
        {
            lokasiFoto = string.Empty;
            tNama.Text = string.Empty;
            tPhoto.Text = string.Empty;
            tPrice.Text = string.Empty;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tPrice.Text))
                {
                    DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengubah Menu " + namaEdit + " ? ", "Konfirmasi", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (Int32.TryParse(tPrice.Text, out Int32 price))
                        {
                            string sql = "UPDATE MsMenu SET Name = @a, Price = @b, Photo = @c WHERE MenuID LIKE @d";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", tNama.Text);
                            command.Parameters.AddWithValue("@b", price);
                            command.Parameters.AddWithValue("@c", tPhoto.Text);
                            command.Parameters.AddWithValue("@d", id);
                            command.ExecuteNonQuery();

                            MessageBox.Show("Menu " + namaEdit + " Telah Di ubah");

                            Clear();

                        }
                        else
                        {
                            MessageBox.Show("Form Price Hanya Boleh Menggunakan Angka Saja");
                        }
                    }
                    else
                    {
                        Clear();
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Connection.Close();
                ShowData();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Menu " + namaEdit + " ? ", "KONFIRMASI",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string sql = "DELETE FROM MsMenu WHERE MenuID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", id);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Menu " + namaEdit + " Telah Di Hapus :(");
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Clear();
                Connection.Close();
                ShowData();
            }
        }
    }
}
