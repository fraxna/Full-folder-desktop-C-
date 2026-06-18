using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace desainperpus_RestuGalih
{
    public partial class masterbuku : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int id_buku;
        byte[] imagedata;

        public masterbuku()
        {
            InitializeComponent();
            ShowData();
        }

        public void SearchData()
        {
            if (!string.IsNullOrEmpty(search.Text))
            {
                try
                {
                    string sql = "SELECT * FROM buku WHERE buku.id_buku LIKE @search OR buku.judul_buku LIKE @search" +
                        " OR buku.pengarang LIKE @search OR buku.penerbit LIKE @search OR buku.tahun_terbit LIKE @search" +
                        " OR buku.stok LIKE @search";


                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@search", "%" + search.Text + "%");
                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    adapter.Fill(tabel);


                    dataGridView1.DataSource = tabel;
                    dataGridView1.Columns[0].HeaderText = "ID Buku";
                    dataGridView1.Columns[1].HeaderText = "Judul";
                    dataGridView1.Columns[2].HeaderText = "Pengarang";
                    dataGridView1.Columns[3].HeaderText = "Penerbit";
                    dataGridView1.Columns[4].HeaderText = "Tahun Terbit";
                    dataGridView1.Columns[5].HeaderText = "Stok";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("eror at: " + ex.Message);
                }
            }
            else
            {
                ShowData();
            }
        }

        public void ShowData()
        {
            try
            {
                string sql = "SELECT buku.id_buku, buku.judul_buku, buku.pengarang, buku.penerbit , " +
                     "buku.tahun_terbit,  buku.stok FROM buku";

                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                Connection.Open();
                adapter.Fill(tabel);
                Connection.Close();

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "ID Buku";
                dataGridView1.Columns[1].HeaderText = "Judul";
                dataGridView1.Columns[2].HeaderText = "Pengarang";
                dataGridView1.Columns[3].HeaderText = "Penerbit";
                dataGridView1.Columns[4].HeaderText = "Tahun Terbit";
                dataGridView1.Columns[5].HeaderText = "Stok";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Eror at: " + ex.Message);
            }
        }

        public void insertData()
        {
            if (!string.IsNullOrEmpty(tJudulbuku.Text) &&
                !string.IsNullOrEmpty(tPengarang.Text) &&
                !string.IsNullOrEmpty(tPenerbit.Text) &&
                !string.IsNullOrEmpty(tTahunterbit.Text) &&
                !string.IsNullOrEmpty(tStok.Text))
            {
                if (int.TryParse(tStok.Text, out int stokValue) == false)
                {
                    MessageBox.Show("Stok Harus Menggunakan Angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                {
                    if (int.TryParse(tTahunterbit.Text, out int tahunValue) == false)
                    {
                        MessageBox.Show("Tahun Terbit Harus Menggunakan Angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        try
                        {
                            if (Connection.State == ConnectionState.Closed) { Connection.Open(); }

                            string sql = "INSERT INTO [buku] (judul_buku, pengarang, penerbit, tahun_terbit, stok) " +
                                         "VALUES (@judul_buku, @pengarang, @penerbit, @tahun_terbit ,@stok) ";

                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@judul_buku", tJudulbuku.Text);
                            command.Parameters.AddWithValue("@pengarang", tPengarang.Text);
                            command.Parameters.AddWithValue("@penerbit", tPenerbit.Text);
                            command.Parameters.AddWithValue("@tahun_terbit", tTahunterbit.Text);
                            command.Parameters.AddWithValue("@stok", tStok.Text);
                            command.ExecuteNonQuery();


                            MessageBox.Show("Successfully inserted", "Information", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            Clear();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error at: " + ex.Message);
                        }
                        finally
                        {
                            Connection.Close();
                            ShowData();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please fill in all data before insert");
            }
        }


        public void DeleteData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                if (!string.IsNullOrEmpty(tJudulbuku.Text) &&
                !string.IsNullOrEmpty(tPengarang.Text) &&
                !string.IsNullOrEmpty(tPenerbit.Text) &&
                !string.IsNullOrEmpty(tTahunterbit.Text) &&
                !string.IsNullOrEmpty(tStok.Text))
                {
                    DialogResult result = MessageBox.Show("Are you sure to delete", "Confirmation",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            Connection.Open();

                            string sql1 = "DELETE FROM peminjaman_buku WHERE id_buku = @id";
                            SqlCommand cmd1 = new SqlCommand(sql1, Connection);
                            cmd1.Parameters.AddWithValue("@id", id_buku);
                            cmd1.ExecuteNonQuery();

                            string sql2 = "DELETE FROM pengembalian WHERE id_buku = @id";
                            SqlCommand cmd2 = new SqlCommand(sql2, Connection);
                            cmd2.Parameters.AddWithValue("@id", id_buku);
                            cmd2.ExecuteNonQuery();

                            string sql3 = "DELETE FROM buku WHERE id_buku = @id";
                            SqlCommand cmd3 = new SqlCommand(sql3, Connection);
                            cmd3.Parameters.AddWithValue("@id", id_buku);
                            cmd3.ExecuteNonQuery();

                            MessageBox.Show("Buku berhasil dihapus", "Success");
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
                    else
                    {
                        MessageBox.Show("Please fill in all data");
                    }
                }
                else
                {
                    MessageBox.Show("Please select the data!", "Eror", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void editData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                if (!string.IsNullOrEmpty(tJudulbuku.Text) &&
                !string.IsNullOrEmpty(tPengarang.Text) &&
                !string.IsNullOrEmpty(tPenerbit.Text) &&
                !string.IsNullOrEmpty(tTahunterbit.Text) &&
                !string.IsNullOrEmpty(tStok.Text))
                {
                    if(int.TryParse(tStok.Text, out int stokValue) == false)
                    {
                        MessageBox.Show("Stok Harus Menggunakan Angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    {
                        if(int.TryParse(tTahunterbit.Text, out int tahunValue) == false)
                        {
                            MessageBox.Show("Tahun Terbit Harus Menggunakan Angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            try
                            {
                                Connection.Close();
                                Connection.Open();
                                string sql = "UPDATE [buku] SET judul_buku = @judul, pengarang = @pengarang, " +
                                             "penerbit = @penerbit, tahun_terbit  = @tahunterbit , stok = @stok WHERE id_buku = @id_buku ";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@judul", tJudulbuku.Text);
                                command.Parameters.AddWithValue("@pengarang", tPengarang.Text);
                                command.Parameters.AddWithValue("@penerbit", tPenerbit.Text);
                                command.Parameters.AddWithValue("@tahunterbit", tTahunterbit.Text);
                                command.Parameters.AddWithValue("@stok", tStok.Text);
                                command.Parameters.AddWithValue("id_buku", id_buku);
                                command.ExecuteNonQuery();
                                MessageBox.Show("Succesfully updated", "information", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                                Clear();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error at: " + ex);
                            }
                            finally
                            {
                                Connection.Close();
                                ShowData();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please fill in all data!");
                }
            }
            else
            {
                MessageBox.Show("Please select the data!", "eror", MessageBoxButtons.OK,
                       MessageBoxIcon.Error);
            }
        }


        public void Clear()
        {
            tJudulbuku.Text = "";
            tPengarang.Text = "";
            tPenerbit.Text = "";
            tTahunterbit.Text = "";
            tStok.Text = "";
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            insertData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            editData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DeleteData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.CurrentRow.Selected = true;

            id_buku = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            tJudulbuku.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            tPengarang.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            tPenerbit.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            tTahunterbit.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            tStok.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            SearchData();
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void tStok_TextChanged(object sender, EventArgs e)
        {

        }

        private void masterbuku_Load(object sender, EventArgs e)
        {

        }
    }
}
