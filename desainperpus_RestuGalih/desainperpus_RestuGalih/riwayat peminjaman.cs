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
    public partial class riwayat_peminjaman : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        string nama = Model.name;

        public riwayat_peminjaman()
        {
            InitializeComponent();
        }

        public void tes()
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            showdata();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Connection.Open();

            string sql = "SELECT id_user FROM TB_User WHERE nama LIKE @nama";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@nama", nama);
            reader = command.ExecuteReader();
            reader.Read();
            int id_user = reader.GetInt32(0);
            reader.Close();

            Connection.Close();

            sql = "SELECT p.id_peminjaman, p.id_user, pb.id_buku, b.judul_buku, pb.jml_pinjam, p.tgl_pinjam, p.durasi_pinjam, p.denda " +
                "FROM peminjaman p " +
                "JOIN peminjaman_buku pb ON p.id_peminjaman = pb.id_peminjaman " +
                "JOIN buku b ON pb.id_buku = b.id_buku " +
                "WHERE p.id_user = @b AND ";

            if(int.TryParse(textBox1.Text, out int angka))
            {
                sql += "(p.id_peminjaman = @a OR p.id_user = @a OR pb.id_buku = @a OR pb.jml_pinjam = @a OR p.durasi_pinjam = @a OR p.denda = @a)";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@a", angka);
            }
            else
            {
                if(DateTime.TryParse(textBox1.Text, out DateTime dt))
                {
                    if(dt.Year < 1753)
                    {
                        return;
                    }
                    sql += "(p.tgl_pinjam = @a)";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", dt);
                }
                else
                {
                    sql += "(b.judul_buku LIKE @a)";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", "%" + textBox1.Text + "%");
                }
            } 
            command.Parameters.AddWithValue("@b", id_user);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "ID Peminjaman";
            dataGridView1.Columns[1].HeaderText = "ID User";
            dataGridView1.Columns[2].HeaderText = "ID Buku";
            dataGridView1.Columns[3].HeaderText = "Judul Buku";
            dataGridView1.Columns[4].HeaderText = "Jumlah Pinjam";
            dataGridView1.Columns[5].HeaderText = "Tanggal Peminjaman";
            dataGridView1.Columns[6].HeaderText = "Durasi Pinjam";
            dataGridView1.Columns[7].HeaderText = "Denda";
        }

        private void riwayat_peminjaman_Load(object sender, EventArgs e)
        {

        }

        public void showdata()
        {
            Connection.Open();

            string sql = "SELECT id_user FROM TB_User WHERE nama LIKE @nama";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@nama", nama);
            reader = command.ExecuteReader();
            reader.Read();
            int id_user = reader.GetInt32(0);
            reader.Close();

            Connection.Close();

            sql = "SELECT p.id_peminjaman, p.id_user, pb.id_buku, b.judul_buku, pb.jml_pinjam, p.tgl_pinjam, p.durasi_pinjam, p.denda " +
                "FROM peminjaman p " +
                "JOIN peminjaman_buku pb ON p.id_peminjaman = pb.id_peminjaman " +
                "JOIN buku b ON pb.id_buku = b.id_buku " +
                "WHERE p.id_user = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", id_user);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "ID Peminjaman";
            dataGridView1.Columns[1].HeaderText = "ID User";
            dataGridView1.Columns[2].HeaderText = "ID Buku";
            dataGridView1.Columns[3].HeaderText = "Judul Buku";
            dataGridView1.Columns[4].HeaderText = "Jumlah Pinjam";
            dataGridView1.Columns[5].HeaderText = "Tanggal Peminjaman";
            dataGridView1.Columns[6].HeaderText = "Durasi Pinjam";
            dataGridView1.Columns[7].HeaderText = "Denda";
        }
    }
}
