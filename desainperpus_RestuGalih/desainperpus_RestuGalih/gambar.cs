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

namespace desainperpus_RestuGalih
{
    public partial class gambar : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command, command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;


        public gambar()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void gambar_Load(object sender, EventArgs e)
        {

        }

        public void TambahPanelDenganIsi()
        {
            Connection.Open();
            string sql = "SELECT id_buku FROM data_gambar";
            command = new SqlCommand(sql, Connection);
            reader = command.ExecuteReader();

            List<int> listpinjam = new List<int>();
            while (reader.Read())
            {
                listpinjam.Add(reader.GetInt32(0));
            }
            reader.Close();

            reader.Close();
            sql = "SELECT gambar FROM data_gambar WHERE id_buku = @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", listpinjam);
            SqlDataReader reader2 = command.ExecuteReader();

            if (reader2.Read())
            {
                byte[] imgbtye = (byte[])reader2["gambar"];

                PictureBox picture = new PictureBox();

                using (MemoryStream ms = new MemoryStream(imgbtye))
                {
                    Image img = Image.FromStream(ms);
                    picture.Image = img;
                }
            }
            reader2.Close();
            Connection.Close();
        }
    }
}
