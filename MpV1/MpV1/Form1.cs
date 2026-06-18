using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MpV1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            panel4.Visible = true;
            Ac1.Visible = false;
            Ac2.Visible = false;
            Ac3.Visible = false;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            float newSize = this.Width / 80f;
            Home.Font = new Font("Noto Sans", newSize, FontStyle.Bold);
            Absen.Font = new Font("Noto Sans", newSize, FontStyle.Bold);
            Jadwal.Font = new Font("Noto Sans", newSize, FontStyle.Bold);
            LogOut.Font = new Font("Noto Sans", newSize, FontStyle.Bold);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            Ac1.Visible = false;
            Ac2.Visible = false;
            Ac3.Visible = true;

            DialogResult lo = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(lo == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Jadwal_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            Ac1.Visible = false;
            Ac2.Visible = true;
            Ac3.Visible = false;
        }

        private void Absen_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            Ac1.Visible = true;
            Ac2.Visible = false;
            Ac3.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel4.Visible = true;
            Ac1.Visible = false;
            Ac2.Visible = false;
            Ac3.Visible = false;
        }
    }
}
