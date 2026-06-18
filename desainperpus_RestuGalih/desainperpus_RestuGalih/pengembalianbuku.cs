using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace desainperpus_RestuGalih
{
    public partial class pengembalianbuku : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int id_peminjaman;

        public pengembalianbuku()
        {
            InitializeComponent();
            ShowData();
            showdatak();
        }

        private void pengembalianbuku_Load(object sender, EventArgs e)
        {

        }


        public void showdatak()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                string sql = "SELECT pb.id_pengembalian, pb.id_peminjaman, p.id_user, u.nama, pb.id_buku, b.judul_buku, pb.tgl_kembali, pb.denda " +
                    "FROM pengembalian pb " +
                    "JOIN peminjaman p ON pb.id_peminjaman = p.id_peminjaman " +
                    "JOIN TB_User u ON p.id_user = u.id_user " +
                    "JOIN buku b ON pb.id_buku = b.id_buku";
                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "ID Pengembalian";
                dataGridView1.Columns[1].HeaderText = "ID Peminjaman";
                dataGridView1.Columns[2].HeaderText = "ID User";
                dataGridView1.Columns[3].HeaderText = "Nama";
                dataGridView1.Columns[4].HeaderText = "ID buku";
                dataGridView1.Columns[5].HeaderText = "Judul Buku";
                dataGridView1.Columns[6].HeaderText = "Tanggal Kembali";
                dataGridView1.Columns[7].HeaderText = "Denda";

                Connection.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at:" + ex);
            }
        }


        public void ShowData()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                string sql = "SELECT p.id_peminjaman, p.id_user, pb.id_peminjaman_buku, u.nama, pb.id_buku, b.judul_buku, p.tgl_pinjam " +
                    "FROM peminjaman p " +
                    "JOIN peminjaman_buku pb ON p.id_peminjaman = pb.id_peminjaman " +
                    "JOIN TB_User u ON p.id_user = u.id_user " +
                    "JOIN buku b ON pb.id_buku = b.id_buku";
                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView2.DataSource = tabel;
                dataGridView2.Columns[0].HeaderText = "ID Peminjaman";
                dataGridView2.Columns[1].HeaderText = "ID User";
                dataGridView2.Columns[2].HeaderText = "ID Peminjaman Buku";
                dataGridView2.Columns[3].HeaderText = "Nama";
                dataGridView2.Columns[4].HeaderText = "ID Buku";
                dataGridView2.Columns[5].HeaderText = "Judul Buku";
                dataGridView2.Columns[6].HeaderText = "Tanggal Peminjaman";

                Connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("eror at : " + ex);
            }
        }

        public void kembali()
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {

                    if (!string.IsNullOrEmpty(njumlah.Text) && !string.IsNullOrEmpty(tdenda.Text))
                    {

                        int kembali = Convert.ToInt32(njumlah.Value);

                        if (kembali > 0)
                        {
                            Connection.Open();

                            int id_buku = Convert.ToInt32(cid.Text);

                            string pinjam = "SELECT jml_pinjam FROM peminjaman_buku WHERE id_peminjaman LIKE @a AND id_buku LIKE @b";
                            command = new SqlCommand(pinjam, Connection);
                            command.Parameters.AddWithValue("@a", id_peminjaman);
                            command.Parameters.AddWithValue("@b", id_buku);
                            reader = command.ExecuteReader();
                            reader.Read();
                            int jmlPinjam = reader.GetInt32(0);
                            reader.Close();
                            Connection.Close();

                            if (jmlPinjam == 0)
                            {
                                MessageBox.Show("buku ini telah di kembalikan");
                                return;
                            }

                            if (jmlPinjam < kembali)
                            {
                                MessageBox.Show("mohon maaf jumlah pengembalian tidak sesuai dengan jumlah peminjaman");
                                return;
                            }
                            else
                            {
                                Connection.Close();
                                try
                                {
                                    Connection.Close();
                                    Connection.Open();

                                    DateTime apla = Convert.ToDateTime(dateTimePicker1.Text);

                                    string sql = "INSERT INTO pengembalian (id_peminjaman, id_buku, tgl_kembali, denda) " +
                                        "VALUES (@id_peminjaman, @id_buku, @tgl_kembali, @denda)";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@id_peminjaman", id_peminjaman);
                                    command.Parameters.AddWithValue("@id_buku", id_buku);
                                    command.Parameters.AddWithValue("@tgl_kembali", apla);
                                    command.Parameters.AddWithValue("@denda", tdenda.Text);
                                    command.ExecuteNonQuery();


                                    string update = "UPDATE buku SET stok = stok + @kembali WHERE id_buku = @idbuku";
                                    command = new SqlCommand(update, Connection);
                                    command.Parameters.AddWithValue("@kembali", kembali);
                                    command.Parameters.AddWithValue("@idbuku", id_buku);
                                    command.ExecuteNonQuery();


                                    update = "UPDATE peminjaman_buku SET jml_pinjam = jml_pinjam - @kembali WHERE id_peminjaman = @a AND id_buku = @b";
                                    command = new SqlCommand(update, Connection);
                                    command.Parameters.AddWithValue("@kembali", kembali);
                                    command.Parameters.AddWithValue("@a", id_peminjaman);
                                    command.Parameters.AddWithValue("@b", id_buku);
                                    command.ExecuteNonQuery();

                                    showdatak();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Error at:" + ex);
                                }
                                finally
                                {
                                    Connection.Close();

                                    Connection.Open();
                                    string cek = "SELECT jml_pinjam FROM peminjaman_buku WHERE id_peminjaman = @a AND id_buku = @b";
                                    command = new SqlCommand(cek, Connection);
                                    command.Parameters.AddWithValue("@a", id_peminjaman);
                                    command.Parameters.AddWithValue("@b", id_buku);
                                    reader = command.ExecuteReader();
                                    reader.Read();
                                    int jmlAkhir = reader.GetInt32(0);
                                    reader.Close();
                                    Connection.Close();

                                    if (jmlAkhir == 0)
                                    {
                                        MessageBox.Show("selamat buku yang anda pinjam telah kembali seutuhnya :)");
                                    }

                                    cleart();
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("mohon isi data jumlah pengembalian");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please fill all data before insert!");
                    }

                }
                else
                {
                    MessageBox.Show("Please select a valid row from the table.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cleart()
        {
            cid.Text = string.Empty;
            tjudul.Text = string.Empty;
            njumlah.Text = string.Empty;
            tdenda.Text = string.Empty;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            kembali();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cnis_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                id_peminjaman = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);


                if (dataGridView2.CurrentRow != null)
                {

                    string sql2 = "SELECT id_buku FROM peminjaman_buku WHERE id_peminjaman = @ses";
                    command = new SqlCommand(sql2, Connection);
                    command.Parameters.AddWithValue("@ses", id_peminjaman);
                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    Connection.Open();
                    adapter.Fill(tabel);
                    Connection.Close();

                    cid.DisplayMember = "id_buku";
                    cid.ValueMember = "id_buku";
                    cid.DataSource = tabel;
                }
                else
                {
                    MessageBox.Show("mohon klik data peminjaman yang sesuai");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cid_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int cidi = Convert.ToInt32(cid.Text);
                Connection.Open();
                string sql = "SELECT judul_buku FROM buku WHERE id_buku = @id";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@id", cidi);
                reader = command.ExecuteReader();
                reader.Read();
                tjudul.Text = reader.GetString(0);
                reader.Close();

                sql = "SELECT jml_pinjam FROM peminjaman_buku WHERE id_buku = @a AND id_peminjaman = @f";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", cidi);
                command.Parameters.AddWithValue("@f", id_peminjaman);
                reader = command.ExecuteReader();
                reader.Read();
                njumlah.Value = reader.GetInt32(0);
                reader.Close();

                Connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("eror at : " + ex);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

                string sql = "SELECT tgl_pinjam FROM peminjaman WHERE id_peminjaman = @ses";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@ses", id_peminjaman);
                Connection.Open();
                object result = command.ExecuteScalar();
                Connection.Close();

                if (result != null)
                {
                    DateTime tgl_pinjam = (DateTime)result;
                    DateTime tgl_kembali = dateTimePicker1.Value;

                    TimeSpan gap = tgl_kembali - tgl_pinjam;
                    int dayslate = gap.Days;

                    if (dayslate > 7)
                    {
                        int fine = (dayslate - 7) * 1000;

                        tdenda.Text = "Rp. " + fine;
                    }
                    else
                    {
                        tdenda.Text = "0";
                    }

                    if (tgl_kembali < tgl_pinjam)
                    {
                        MessageBox.Show("tanggal kembali invalid, tolong cek data anda lagi");
                        dateTimePicker1.Text = tgl_pinjam.ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Failed to retrieve the borrowed date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tSearch.Text))
            {
                try
                {
                    Connection.Close();
                    Connection.Open();

                    string sql = "SELECT p.id_peminjaman, p.id_user, pb.id_peminjaman_buku, u.nama, pb.id_buku, b.judul_buku, p.tgl_pinjam, pb.jml_pinjam " +
                        "FROM peminjaman p " +
                        "JOIN peminjaman_buku pb ON p.id_peminjaman = pb.id_peminjaman " +
                        "JOIN TB_User u ON p.id_user = u.id_user " +
                        "JOIN buku b ON pb.id_buku = b.id_buku " ;

                    if(int.TryParse(tSearch.Text, out int angk))
                    {
                        sql += "WHERE p.id_peminjaman = @a OR p.id_user = @a OR pb.id_peminjaman_buku = @a OR pb.id_buku = @a OR pb.jml_pinjam = @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", angk);
                    }
                    else
                    {
                        if(DateTime.TryParse(tSearch.Text, out DateTime dt))
                        {
                            if (dt.Year < 1753)
                            {
                                return;
                            }

                            sql += "WHERE CONVERT(date, pb.tgl_pinjam) = @a";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", dt.Date);
                        }
                        else
                        {
                            sql += "WHERE u.nama LIKE @a OR b.judul_buku LIKE @a";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", "%" + tSearch.Text + "%");
                        }
                    }

                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    adapter.Fill(tabel);

                    dataGridView2.DataSource = tabel;
                    dataGridView2.Columns[0].HeaderText = "ID Peminjaman";
                    dataGridView2.Columns[1].HeaderText = "ID User";
                    dataGridView2.Columns[2].HeaderText = "ID Peminjaman Buku";
                    dataGridView2.Columns[3].HeaderText = "Nama";
                    dataGridView2.Columns[4].HeaderText = "ID Buku";
                    dataGridView2.Columns[5].HeaderText = "Judul Buku";
                    dataGridView2.Columns[6].HeaderText = "Tanggal Peminjaman";
                    dataGridView2.Columns[7].HeaderText = "Jumlah Pinjam";

                    Connection.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("eror at : " + ex);
                }
            }
            else
            {
                ShowData();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                string sql = "SELECT pb.id_pengembalian, pb.id_peminjaman, p.id_user, u.nama, pb.id_buku, b.judul_buku, pb.tgl_kembali, pb.denda " +
                    "FROM pengembalian pb " +
                    "JOIN peminjaman p ON pb.id_peminjaman = p.id_peminjaman " +
                    "JOIN TB_User u ON p.id_user = u.id_user " +
                    "JOIN buku b ON pb.id_buku = b.id_buku ";

                if(int.TryParse(textBox3.Text, out int ang))
                {
                    sql += "WHERE pb.id_pengembalian = @a OR pb.id_peminjaman = @a OR p.id_user = @a OR pb.id_buku = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ang);
                }
                else
                {
                    if(DateTime.TryParse(textBox3.Text, out DateTime dt))
                    {
                        if (dt.Year < 1753)
                        {
                            return;
                        }

                        sql += "WHERE CONVERT(date, pb.tgl_kembali) = @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", dt.Date);
                    }
                    else
                    {
                        sql += "WHERE u.nama LIKE @a OR b.judul_buku LIKE @a OR pb.denda LIKE @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", "%" + textBox3.Text + "%");
                    }
                }

                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "ID Pengembalian";
                dataGridView1.Columns[1].HeaderText = "ID Peminjaman";
                dataGridView1.Columns[2].HeaderText = "ID User";
                dataGridView1.Columns[3].HeaderText = "Nama";
                dataGridView1.Columns[4].HeaderText = "ID buku";
                dataGridView1.Columns[5].HeaderText = "Judul Buku";
                dataGridView1.Columns[6].HeaderText = "Tanggal Kembali";
                dataGridView1.Columns[7].HeaderText = "Denda";

                Connection.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at:" + ex);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
