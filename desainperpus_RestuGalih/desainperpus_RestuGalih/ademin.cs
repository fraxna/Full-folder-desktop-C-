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
    public partial class ademin : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public ademin()
        {
            InitializeComponent();
            dashboard1.BringToFront();
            label2.Text = Model.name;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
            login panggil = new login();
            panggil.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dashboard1.BringToFront();
            dashboard1.refreshkocak();
            dashboard1.TampilkanGrafik();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mastersiswa1.BringToFront();
        }

        private void masterbuku1_Load(object sender, EventArgs e)
        {
            dashboard1.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            masterbuku1.BringToFront();
            masterbuku1.ShowData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            peminjamanbuku1.BringToFront();
            peminjamanbuku1.ShowData1();
            peminjamanbuku1.ShowData2();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            pengembalianbuku1.BringToFront();
            pengembalianbuku1.showdatak();
            pengembalianbuku1.ShowData();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}