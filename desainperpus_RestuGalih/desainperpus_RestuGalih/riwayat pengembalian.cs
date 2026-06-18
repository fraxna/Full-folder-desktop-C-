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
    public partial class riwayat_pengembalian : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        string nama = Model.name;

        public riwayat_pengembalian()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text != null)
            {
                Connection.Close();
                Connection.Open();

                string nama = Model.name;

                string sql = "SELECT id_user FROM TB_User WHERE nama LIKE @nama";
                command = new SqlCommand(sql, Connection);
                command.Parameters.AddWithValue("@nama", nama);
                reader = command.ExecuteReader();
                reader.Read();
                int id_user = reader.GetInt32(0);
                reader.Close();

                sql = "SELECT p.id_pengembalian, p.id_peminjaman, p.id_buku, b.judul_buku, p.tgl_kembali, p.denda " +
                    "FROM pengembalian p " +
                    "JOIN buku b ON p.id_buku = b.id_buku " +
                    "WHERE ";

                if (int.TryParse(textBox1.Text, out int ang))
                {
                    sql += "p.id_pengembalian = @a OR p.id_peminjaman = @a OR p.id_buku = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ang);
                }
                else
                {
                    if (DateTime.TryParse(textBox1.Text, out DateTime dt))
                    {
                        if (dt.Year < 1753)
                        {
                            return;
                        }

                        sql += "p.tgl_kembali = @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", dt);
                    }
                    else
                    {
                        sql += "b.judul_buku LIKE @a OR p.denda LIKE @a";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", "%" + textBox1.Text + "%");
                    }
                }

                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                adapter.Fill(tabel);
                Connection.Close();

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "ID Pengembalian";
                dataGridView1.Columns[1].HeaderText = "ID Peminjaman";
                dataGridView1.Columns[2].HeaderText = "ID buku";
                dataGridView1.Columns[3].HeaderText = "Judul";
                dataGridView1.Columns[4].HeaderText = "Tanggal Kembali";
                dataGridView1.Columns[5].HeaderText = "Denda";
                Connection.Close();
            }
            else
            {
                showdata();
            }
        }

        private void riwayat_pengembalian_Load(object sender, EventArgs e)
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


            sql = "SELECT id_peminjaman FROM peminjaman WHERE id_user = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", id_user);
            reader = command.ExecuteReader();

            List<int> listpinjam = new List<int>();
            while (reader.Read())
            {
                listpinjam.Add(reader.GetInt32(0));
            }
            reader.Close();

            string tes = string.Join(",", listpinjam);



            sql = "SELECT p.id_pengembalian, p.id_peminjaman, p.id_buku, b.judul_buku, p.tgl_kembali, p.denda " +
                "FROM pengembalian p " +
                "JOIN buku b ON p.id_buku = b.id_buku " +
                "WHERE p.id_peminjaman IN (" + tes + ")";
            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "ID Pengembalian";
            dataGridView1.Columns[1].HeaderText = "ID Peminjaman";
            dataGridView1.Columns[2].HeaderText = "ID buku";
            dataGridView1.Columns[3].HeaderText = "Judul";
            dataGridView1.Columns[4].HeaderText = "Tanggal Kembali";
            dataGridView1.Columns[5].HeaderText = "Denda";
            Connection.Close();
        }
    }
}
