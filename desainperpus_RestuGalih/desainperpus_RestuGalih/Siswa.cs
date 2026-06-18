using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace desainperpus_RestuGalih
{
    public partial class Siswa : Form
    {
        public Siswa()
        {
            InitializeComponent();
            label2.Text = Model.name;
            caribuku1.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            login panggil = new login();
            panggil.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            caribuku1.BringToFront();
            caribuku1.ShowData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            riwayat_peminjaman1.BringToFront();
            riwayat_peminjaman1.showdata();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            riwayat_pengembalian1.BringToFront();
            riwayat_pengembalian1.showdata();
        }

        private void riwayat_pengembalian1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            gambar1.BringToFront();
            gambar1.TambahPanelDenganIsi();
        }
    }
}
