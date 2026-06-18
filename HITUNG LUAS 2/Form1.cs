using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HITUNG_LUAS_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Hitung_persegi_panjang h2 = new Hitung_persegi_panjang();
            h2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Hitung_luas_persegi h1 = new Hitung_luas_persegi();
            h1.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
