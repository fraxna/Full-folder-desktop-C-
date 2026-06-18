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

namespace desainperpus_RestuGalih
{
    public partial class peminjamanbuku : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int id_peminjaman_book;
        public int id_peminjaman;
        public int id_pinjam_buku;
        public int id_buku_edit;
        public int id_book;
        public int id_pinjam;
        public int id_user;
        bool isEditing = false;
        public int display_id_peminjaman = 0;

        public peminjamanbuku()
        {
            InitializeComponent();
            ShowData1();
            ShowData2();
            muncul();
        }

        public void ShowData1()
        {
            try
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
                Connection.Open();

                string sql1 = "SELECT pb.id_peminjaman_buku, pb.id_peminjaman, pb.id_buku, b.judul_buku, pb.jml_pinjam " +
                    "FROM peminjaman_buku pb " +
                    "JOIN buku b ON pb.id_buku = b.id_buku " +
                    "WHERE pb.id_peminjaman = @idpeminjaman";
                command = new SqlCommand(sql1, Connection);
                command.Parameters.AddWithValue("@idpeminjaman", id_peminjaman);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "ID Peminjaman Buku";
                dataGridView1.Columns[1].HeaderText = "ID Peminjaman";
                dataGridView1.Columns[2].HeaderText = "ID Buku";
                dataGridView1.Columns[3].HeaderText = "Jumlah Pinjam";

                Connection.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at:" + ex);
            }
        }

        public void Clearpak()
        {
            cnis.Text = "";
            cid.Text = "";
            judul.Text = "";
            nama.Text = "";
        }

        public void EditData()
        {

        }

        public void insertk()
        {
            if (cnis.Text != "Pilih--" && !string.IsNullOrEmpty(nama.Text)
                && cid.Text != "Pilih--" && !string.IsNullOrEmpty(judul.Text)
                && !string.IsNullOrEmpty(njumlah.Text) && njumlah.Text != "0")
            {
                int nyelang = Convert.ToInt32(njumlah.Value);
                int id_buku_p = Convert.ToInt32(cid.Text);

                Connection.Close();
                Connection.Open();
                string cek = "SELECT stok FROM buku WHERE id_buku = @id_buku";
                command = new SqlCommand(cek, Connection);
                command.Parameters.AddWithValue("@id_buku", id_buku_p);
                reader = command.ExecuteReader();
                reader.Read();
                int stok = reader.GetInt32(0);
                reader.Close();
                Connection.Close();

                if (stok < nyelang)
                {
                    MessageBox.Show("mohon maaf stok buku ini tidak mencukupi untuk di pinjam 🙏🏻");
                    return;
                }
                try
                {
                    if (!isEditing)
                    {
                        Connection.Close();
                        Connection.Open();

                        string sql = "SELECT TB_User.id_user FROM TB_User INNER JOIN siswa ON TB_User.id_user = siswa.id_user WHERE nis = '" +
                        cnis.Text + "' AND nama = '" + nama.Text + "'";
                        command = new SqlCommand(sql, Connection);

                        reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            int a = reader.GetInt32(0);
                            reader.Close();

                            string tglPinjam = "GETDATE()";
                            string tglKembali = "DATEADD(DAY, 7, GETDATE())";

                            sql = "INSERT INTO peminjaman (id_user, tgl_pinjam, tgl_kembali, durasi_pinjam, denda) " +
                            "VALUES (@id_user, " + tglPinjam + ", " + tglKembali + ", @durasipinjam, @denda) ;" +
                             "SELECT SCOPE_IDENTITY();"; // Ambil id_peminjaman yang baru dimasukkan

                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@id_user", a);
                            command.Parameters.AddWithValue("@durasipinjam", 7);
                            command.Parameters.AddWithValue("@denda", 0);

                            id_peminjaman = Convert.ToInt32(command.ExecuteScalar());
                        }

                        else
                        {
                            MessageBox.Show("User not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        Connection.Close();
                    }

                    // Menambahkan buku yang dipinjam
                    string[] bukuIds = cid.Text.Split(','); // Misalnya buku dipilih lebih dari 1, dan dipisah dengan koma
                    foreach (string bukuId in bukuIds)
                    {
                        Connection.Open();
                        string sql = "INSERT INTO peminjaman_buku (id_peminjaman, id_buku, jml_pinjam) " +
                        "VALUES (@id_peminjaman, @idbuku, @jumlahpinjam)";

                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@id_peminjaman", id_peminjaman);
                        command.Parameters.AddWithValue("@idbuku", bukuId);
                        command.Parameters.AddWithValue("@jumlahpinjam", njumlah.Text);

                        command.ExecuteNonQuery();

                        sql = "UPDATE buku SET stok = stok - @njumlah WHERE id_buku = @id_buku";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@njumlah", nyelang);
                        command.Parameters.AddWithValue("@id_buku", id_buku_p);

                        command.ExecuteNonQuery();
                        Connection.Close();
                    }
                    MessageBox.Show("Successfully inserted!", "Information", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    cnis.Enabled = false;
                    cid.Text = "Pilih--";
                    isEditing = true;
                    judul.Text = "";
                    njumlah.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("eror at : " + ex);
                }
                finally
                {
                    Connection.Close();
                    ShowData1();
                    ShowData2();
                }
            }
            else
            {
                MessageBox.Show("Please fill all data before insert!");
            }
        }

        public void ShowData2()
        {
            Connection.Close();
            string sql = "SELECT peminjaman.id_peminjaman, peminjaman.id_user, u.nama, peminjaman.tgl_pinjam, " +
                "peminjaman.tgl_kembali, peminjaman.durasi_pinjam, peminjaman.denda " +
                "FROM peminjaman peminjaman " +
                "JOIN TB_User u ON peminjaman.id_user = u.id_user";

            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView2.DataSource = tabel;
            dataGridView2.Columns[0].HeaderText = "ID";
            dataGridView2.Columns[1].HeaderText = "ID User";
            dataGridView2.Columns[2].HeaderText = "Nama";
            dataGridView2.Columns[3].HeaderText = "Tanggal Pinjam";
            dataGridView2.Columns[4].HeaderText = "Tanggal Kembali";
            dataGridView2.Columns[5].HeaderText = "Durasi Pinjam";
            dataGridView2.Columns[6].HeaderText = "Denda";
        }
    


        public void delete()
        {
            DialogResult result = MessageBox.Show("ARE YOU SURE TO DELETE?", "confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    Connection.Open();

                    string sql = "DELETE FROM peminjaman_buku WHERE id_peminjaman_buku = @ses";
                    command = new SqlCommand(sql, Connection);
                    MessageBox.Show("id = " + id_peminjaman_book);
                    command.Parameters.AddWithValue("@ses", id_peminjaman_book);
                    command.ExecuteNonQuery();

                    Connection.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    MessageBox.Show("Sukses bosq" + id_peminjaman);
                    ShowData1();
                }
            }
        }


        public void muncul()
        {
            cnis.DataSource = null;
            cnis.Items.Clear();
            cid.DataSource = null;
            cid.Items.Clear();

            string sql = "SELECT siswa.nis FROM siswa";
            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            cnis.DisplayMember = "nis";
            cnis.ValueMember = "nis";
            cnis.DataSource = tabel;

            string sql2 = "SELECT buku.id_buku FROM buku";
            command = new SqlCommand(sql2, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            cid.DisplayMember = "id_buku";
            cid.ValueMember = "id_buku";
            cid.DataSource = tabel;
        }


        public void editData() { 

            if (!string.IsNullOrEmpty(nama.Text) && !string.IsNullOrEmpty(cnis.Text)
                && !string.IsNullOrEmpty(judul.Text) && !string.IsNullOrEmpty(cid.Text))
            
            {
                if (dataGridView1.SelectedRows.Count < 1)
                {
                    MessageBox.Show("mohon pilih data peminjaman buku yang ingin di edit terlebih dahulu 🙏");
                    return;
                }
                else
                {
                    try
                    {
                        Connection.Open();
                        string edit = "SELECT jml_pinjam FROM peminjaman_buku WHERE id_peminjaman_buku = @id_peminjaman_buku";
                        command = new SqlCommand(edit, Connection);
                        command.Parameters.AddWithValue("@id_peminjaman_buku", id_peminjaman_book);
                        MessageBox.Show("ses = " + id_peminjaman_book);
                        reader = command.ExecuteReader();
                        reader.Read();
                        int pinjam = reader.GetInt32(0);
                        reader.Close();

                        MessageBox.Show("anjay = " + pinjam);

                        edit = "SELECT stok FROM buku WHERE id_buku = @id_buku";
                        command = new SqlCommand(edit, Connection);
                        command.Parameters.AddWithValue("@id_buku", id_book);
                        reader = command.ExecuteReader();
                        reader.Read();
                        int stok = reader.GetInt32(0);
                        reader.Close();
                        Connection.Close();

                        MessageBox.Show("wer = " + stok);

                        int nyelang = Convert.ToInt32(njumlah.Value);

                        int stoka = stok + pinjam;

                        if (stoka < nyelang)
                        {
                            MessageBox.Show("stok tidak mecukupi untuk buku ini");
                            return;
                        }
                            Connection.Open();
                            edit = "UPDATE buku SET stok = @stok WHERE id_buku = @id_buku";
                            command = new SqlCommand(edit, Connection);
                            command.Parameters.AddWithValue("stok", stoka);
                            command.Parameters.AddWithValue("@id_buku", id_book);
                            command.ExecuteNonQuery();

                            edit = "UPDATE peminjaman_buku SET jml_pinjam = @jml_pinjam WHERE id_peminjaman_buku = @id_peminjaman_buku";
                            command = new SqlCommand(edit, Connection);
                            command.Parameters.AddWithValue("@jml_pinjam", 0);
                            command.Parameters.AddWithValue("@id_peminjaman_buku", id_peminjaman_book);
                            command.ExecuteNonQuery();

                            int id_bukuh = Convert.ToInt32(cid.Text);

                            edit = "SELECT stok FROM buku WHERE id_buku = @id_buku";
                            command = new SqlCommand(edit, Connection);
                            command.Parameters.AddWithValue("@id_buku", id_bukuh);
                            reader = command.ExecuteReader();
                            reader.Read();
                            int stokakir = reader.GetInt32(0);
                            reader.Close();
                            Connection.Close();

                            MessageBox.Show("tes = " + stokakir);

                            Connection.Open();
                            edit = "UPDATE peminjaman_buku SET id_buku = @id_buku, jml_pinjam = @jml_pinjam WHERE id_peminjaman_buku = @id_peminjaman_buku";
                            command = new SqlCommand(edit, Connection);
                            command.Parameters.AddWithValue("@id_buku", id_bukuh);
                            command.Parameters.AddWithValue("@jml_pinjam", nyelang);
                            command.Parameters.AddWithValue("@id_peminjaman_buku", id_peminjaman_book);
                            command.ExecuteNonQuery();
                            Connection.Close();

                            Connection.Open();
                            edit = "UPDATE buku SET stok = @stok WHERE id_buku = @id_buku";
                            command = new SqlCommand(edit, Connection);
                            command.Parameters.AddWithValue("@stok", stokakir - nyelang);
                            command.Parameters.AddWithValue("@id_buku", id_bukuh);
                            command.ExecuteNonQuery();
                            Connection.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("EROR AT : " + ex);
                    }
                    finally
                    {
                        Connection.Close();
                        ShowData1();
                        ShowData2();
                    }
                }
            }

            }





        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }



        private void cnis_SelectedIndexChanged(object sender, EventArgs e)
        {
            Connection.Close();
            Connection.Open() ;
            string sql = "SELECT nama FROM TB_User INNER JOIN siswa ON TB_User.id_user = siswa.id_user " +
                "WHERE nis LIKE @nis";
            command = new SqlCommand (sql, Connection);
            command.Parameters.AddWithValue("@nis", cnis.Text);
            reader = command.ExecuteReader();
            reader.Read();
            nama.Text = reader.GetString(0);
            reader.Close ();
            Connection.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.CurrentRow.Selected = true;

            if (dataGridView1 != null)
            {
                id_peminjaman_book = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                id_pinjam = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);

                id_book = Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value);
                cid.Text = id_book.ToString();

                Connection.Open();
                string sql = "SELECT judul_buku FROM buku WHERE id_buku = @id_buku";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@id_buku", id_book);
                reader = command.ExecuteReader();
                reader.Read();
                judul.Text = reader.GetString(0);
                reader.Close();
                Connection.Close();

                njumlah.Text = dataGridView1.CurrentRow.Cells[3].ToString();

                Connection.Open();
                sql = "SELECT nis FROM siswa INNER JOIN peminjaman ON siswa.id_user = peminjaman.id_user " +
                    "WHERE id_peminjaman = @id_peminjaman";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@id_peminjaman", dataGridView1.CurrentRow.Cells[1].Value);
                reader = command.ExecuteReader();
                reader.Read();
                string nis_siswa = reader.GetString(0);
                reader.Close();
                Connection.Close();

                cnis.Text = nis_siswa.ToString();

                Connection.Open();
                sql = "SELECT nama FROM TB_User INNER JOIN siswa ON siswa.id_user = TB_User.id_user " +
                    "WHERE nis LIKE @nis";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@nis", nis_siswa);
                reader = command.ExecuteReader();
                reader.Read();
                nama.Text = reader.GetString(0);
                reader.Close();
                Connection.Close();
            }
            else
            {
                return;
            }
        }

        private void tnis_TextChanged(object sender, EventArgs e)
        {

        }

        private void cid_SelectedIndexChanged(object sender, EventArgs e)
        {
            Connection.Close();
            string juduls = "SELECT judul_buku FROM buku WHERE id_buku LIKE @id_buku";
            command1 = new SqlCommand(juduls, Connection);
            command1.Parameters.AddWithValue("@id_buku", cid.Text);
            Connection.Open();
            reader = command1.ExecuteReader();
            reader.Read();
            judul.Text  = reader.GetString(0);
            reader.Close();
        }

        private void tid_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("are you sure to save ?", "confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (dataGridView1.DataSource is DataTable dt)
                    {
                        dt.Clear();
                    }
                    else
                    {
                        dataGridView1.Rows.Clear();
                        MessageBox.Show("GAWENDENG");
                    }

                    isEditing = false;
                    id_peminjaman = 0;
                    cnis.Enabled = true;
                    cnis.Text = "-pilih-";
                    nama.Text = "";
                    judul.Text = "";
                    cid.Text = "-pilih";

                    ShowData1();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"eror : {ex.Message}", "eror", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            delete();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            editData();
        }

        private void njumlah_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            insertk();
            ShowData1();
        }

        private void cnis_TextUpdate(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Connection.Close();
            string sql = "SELECT peminjaman.id_peminjaman, peminjaman.id_user, u.nama, peminjaman.tgl_pinjam, " +
                "peminjaman.tgl_kembali, peminjaman.durasi_pinjam, peminjaman.denda " +
                "FROM peminjaman peminjaman " +
                "JOIN TB_User u ON peminjaman.id_user = u.id_user ";

            if(int.TryParse(textBox1.Text, out int ang))
            {
                sql += "WHERE peminjaman.id_peminjaman = @a OR peminjaman.id_user = @a";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", ang);
            }
            else
            {
                if(DateTime.TryParse(textBox1.Text, out DateTime dt))
                {
                    if (dt.Year < 1753)
                    {
                        return;
                    }

                    sql += "WHERE CONVERT(date, peminjaman.tgl_kembali) = @a OR CONVERT(date, peminjaman.tgl_pinjam) = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", dt.Date);
                }
                else
                {
                    sql += "WHERE u.nama LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", "%" + textBox1.Text + "%");
                }
            }

            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView2.DataSource = tabel;
            dataGridView2.Columns[0].HeaderText = "ID";
            dataGridView2.Columns[1].HeaderText = "ID User";
            dataGridView2.Columns[2].HeaderText = "Nama";
            dataGridView2.Columns[3].HeaderText = "Tanggal Pinjam";
            dataGridView2.Columns[4].HeaderText = "Tanggal Kembali";
            dataGridView2.Columns[5].HeaderText = "Durasi Pinjam";
            dataGridView2.Columns[6].HeaderText = "Denda";
        }

        private void peminjamanbuku_Load(object sender, EventArgs e)
        {

        }
    }
}
