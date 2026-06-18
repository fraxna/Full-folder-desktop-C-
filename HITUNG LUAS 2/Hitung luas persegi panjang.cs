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
    public partial class Hitung_persegi_panjang : Form
    {
        public Hitung_persegi_panjang()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(int.TryParse(tLebar.Text, out int Lebar) && int.TryParse(tPanjang.Text, out int Panjang))
            {
                int Hasil = Lebar * Panjang;
                lHasil.Text = Hasil.ToString() + "Cm2";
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
            Form1 F1 = new Form1();
            F1.Show();
        }
    }
}
