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
    public partial class Hitung_luas_persegi : Form
    {
        public Hitung_luas_persegi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(int.TryParse(tSisi.Text, out int val))
            {
                int hasil = val * val;

                lHasil.Text = hasil.ToString() + "Cm2";
            }
            else
            {
                MessageBox.Show("Inputan harus berupa angka");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }
    }
}
