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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace desainperpus_RestuGalih
{
    public partial class caribuku : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int id_buku;

        public caribuku()
        {
            InitializeComponent();
            ShowData();
        }

        public void ShowData()
        {
            try
            {
                string sql = "SELECT buku.id_buku , buku.judul_buku , buku.pengarang , buku.penerbit , buku.tahun_terbit , buku.stok FROM buku";

                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                Connection.Open();
                adapter.Fill(tabel);
                Connection.Close();

                dataGridView2.DataSource = tabel;
                dataGridView2.Columns[0].HeaderText = "ID Buku";
                dataGridView2.Columns[1].HeaderText = "Judul Buku";
                dataGridView2.Columns[2].HeaderText = "Pengarang";
                dataGridView2.Columns[3].HeaderText = "Penerbit";
                dataGridView2.Columns[4].HeaderText = "Tahun Terbit";
                dataGridView2.Columns[5].HeaderText = "Stok";

                Connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.CurrentRow.Selected = true;

            id_buku = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
            string judul_buku = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            string pengarang = dataGridView2.CurrentRow.Cells[2].Value.ToString();
            string penerbit = dataGridView2.CurrentRow.Cells[3].Value.ToString();
            string tahun_terbit = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            string stok = dataGridView2.CurrentRow.Cells[5].Value.ToString();

        }


        public void searchData()
        {
            if (!string.IsNullOrEmpty(search.Text))
            {
                try
                {
                    string sql = "SELECT * FROM buku " +
                                 "WHERE id_buku LIKE @search " +
                                 "OR judul_buku LIKE @search " +
                                 "OR pengarang LIKE @search " +
                                 "OR penerbit LIKE @search " +
                                 "OR tahun_terbit LIKE @search " +
                                 "OR stok LIKE @search";

                    command = new SqlCommand(sql, Connection);

                    command.Parameters.AddWithValue("@search", "%" + search.Text + "%");

                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    adapter.Fill(tabel);

                    dataGridView2.DataSource = tabel;
                    dataGridView2.Columns[0].HeaderText = "ID Buku";
                    dataGridView2.Columns[1].HeaderText = "Judul Buku";
                    dataGridView2.Columns[2].HeaderText = "Pengarang";
                    dataGridView2.Columns[3].HeaderText = "Penerbit";
                    dataGridView2.Columns[4].HeaderText = "Tahun Terbit";
                    dataGridView2.Columns[5].HeaderText = "Stok";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error at: " + ex.Message);
                }
            }
            else
            {
                ShowData();
            }
        }

        private void caribuku_Load(object sender, EventArgs e)
        {

        }

        private void cari_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }
    }
}
