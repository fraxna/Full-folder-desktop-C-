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
using System.Text.RegularExpressions;

namespace Resto_Part_2
{
    public partial class ucManageMenu : UserControl
    {
        public SqlConnection Connection = new SqlConnection(Koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter Adapter;
        public DataTable table;
        public SqlDataReader Reader;

        public ucManageMenu()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files (*.jpg;*.jpeg;*.png;)|*.jpg;*.jpeg;*.png;";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (dlg.FileName.Contains(".jpg") || dlg.FileName.Contains(".jpeg") || dlg.FileName.Contains(".png"))
                {
                    tPhoto.Text = dlg.FileName;
                    pcMenu.ImageLocation = dlg.FileName;
                }
                else
                {
                    MessageBox.Show("Mohon Pilih File Dengan Format jpg, jpeg, atau png Saja", "File Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                return;
            }
        }

        public void showMenu()
        {
            string show = "SELECT * FROM MsMenu";
            command = new SqlCommand(show, Connection);
            Adapter = new SqlDataAdapter(command);
            table = new DataTable();

            Connection.Open();
            Adapter.Fill(table);
            Connection.Close();

            dataGridView1.DataSource = table;
            dataGridView1.Columns[0].HeaderText = "Menu ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Price";
            dataGridView1.Columns[3].Visible = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                tID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                tNama.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                tPrice.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                tPhoto.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                pcMenu.ImageLocation = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            }
            else
            {
                return;
            }
        }

        private void clear()
        {
            tNama.Text = string.Empty;
            tID.Text = string.Empty;
            tPrice.Text = string.Empty;
            tPhoto.Text = string.Empty;
            pcMenu.ImageLocation = string.Empty;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(tID.Text) && !string.IsNullOrEmpty(tNama.Text) && 
                !string.IsNullOrEmpty(tPrice.Text) && !string.IsNullOrEmpty(tPhoto.Text))
            {
                if(!Regex.IsMatch(tNama.Text, @"[a-zA-Z]\s+$"))
                {
                    if(int.TryParse(tPrice.Text, out int price))
                    {
                        string insert = "INSERT INTO MsMenu (Name, Price, Photo) VALUES (@Name, @Price, @Photo)";
                        command = new SqlCommand(insert, Connection);
                        command.Parameters.AddWithValue("@Name", tNama.Text);
                        command.Parameters.AddWithValue("@Price", price);
                        command.Parameters.AddWithValue("@Photo", tPhoto.Text);
                        Connection.Open();
                        command.ExecuteNonQuery();
                        Connection.Close();
                        MessageBox.Show("Menu " + tNama.Text + " Berhasil Ditambahkan", "INSERT BERHASIL!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        showMenu();
                        clear();
                    }
                    else
                    {
                        MessageBox.Show("Harga harus berupa angka", "INSERT GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Nama Menu tidak boleh menggunakan angka", "INSERT GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Mohon Lengkapi Semua Data Dengan Benar", "INSERT GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda Yakin Mengupdate Menu Ini?", "Konfirmasi Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (!string.IsNullOrEmpty(tID.Text) && !string.IsNullOrEmpty(tNama.Text) &&
                    !string.IsNullOrEmpty(tPrice.Text) && !string.IsNullOrEmpty(tPhoto.Text))
                {
                    if (!Regex.IsMatch(tNama.Text, @"[a-zA-Z]\s+$"))
                    {
                        if (int.TryParse(tPrice.Text, out int price))
                        {
                            string insert = "UPDATE MsMenu SET Name = @Name, Price = @Price, Photo = @Photo " +
                                "WHERE MenuID = @a";
                            command = new SqlCommand(insert, Connection);
                            command.Parameters.AddWithValue("@a", tID.Text);
                            command.Parameters.AddWithValue("@Name", tNama.Text);
                            command.Parameters.AddWithValue("@Price", price);
                            command.Parameters.AddWithValue("@Photo", tPhoto.Text);
                            Connection.Open();
                            command.ExecuteNonQuery();
                            Connection.Close();
                            MessageBox.Show("Menu " + tNama.Text + " Berhasil DiUpdate", "UPDATE BERHASIL!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            showMenu();
                            clear();
                        }
                        else
                        {
                            MessageBox.Show("Harga harus berupa angka", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nama Menu tidak boleh menggunakan angka", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Lengkapi Semua Data Dengan Benar", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                clear();
                return;
            }
        }
    }
}
