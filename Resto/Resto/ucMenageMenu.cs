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

namespace Resto
{
    public partial class ucMenageMenu : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int IDMenu = 0;
        public string Nama = string.Empty;
        public string Price = string.Empty;
        public string Photo = string.Empty;

        public ucMenageMenu()
        {
            InitializeComponent();
        }

        private void insert()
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

                        MessageBox.Show("Menu " + tNama.Text + " Telah Di Tambahkan");

                        clear();
                    }
                    else
                    {
                        MessageBox.Show("Data Yang Anda Masukan Invalid");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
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
                showdata();
            }
        }

        private void update()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tPrice.Text))
                {
                    DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengubah Menu " + Nama + " ? ", "Konfirmasi",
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
                            command.Parameters.AddWithValue("@d", IDMenu);
                            command.ExecuteNonQuery();

                            MessageBox.Show("Menu " + Nama + " Telah Di ubah");

                            clear();

                        }
                        else
                        {
                            MessageBox.Show("Data Yang Anda Isikan Invalid");
                            return;
                        }
                    }
                    else
                    {
                        clear();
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
                showdata();
            }
        }

        private void delete()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Menu " + Nama + " ? ", "KONFIRMASI",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string sql = "DELETE FROM DetailOrder WHERE MenuID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", IDMenu);
                    command.ExecuteNonQuery();

                    sql = "DELETE FROM MsMenu WHERE MenuID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", IDMenu);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Menu " + Nama + " Telah Di Hapus :(");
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
                clear();
                Connection.Close();
                showdata();
            }
        }

        public void showdata()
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
            dataGridView1.Columns[0].HeaderText = "Menu ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Price";
            dataGridView1.Columns[3].Visible = false;
        }

        private void clear()
        {
            tNama.Text = string.Empty;
            tPhoto.Text = string.Empty;
            tMenuID.Text = string.Empty;
            tPrice.Text = string.Empty;

            Nama = string.Empty;
            Price = string.Empty;
            IDMenu = 0;
            Photo = string.Empty;
        }

        private void tMenuID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void ucMenageMenu_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                IDMenu = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                Nama = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                Price = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                Photo = dataGridView1.CurrentRow.Cells[3].Value.ToString();

                tMenuID.Text = IDMenu.ToString();
                tNama.Text = Nama.ToString();
                tPrice.Text = Price.ToString();
                tPhoto.Text = Photo.ToString();

                pMenu.ImageLocation = Photo;
            }
            else
            {
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Pilih Gambar";
            openFileDialog.Filter = "File Gambar|*.jpg;*.jpeg;*.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (openFileDialog.FileName.Contains(".jpg") || openFileDialog.FileName.Contains(".png") ||
                    openFileDialog.FileName.Contains(".jpeg"))
                {
                    tPhoto.Text = openFileDialog.FileName.ToString();

                    pMenu.ImageLocation = openFileDialog.FileName;
                }
                else
                {
                    MessageBox.Show("Hanya Mendukung Format Foto jpg, png, dan jpeg");
                    return;
                }
            }
            else
            {
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            insert();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            update();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            delete();
        }
    }
}
