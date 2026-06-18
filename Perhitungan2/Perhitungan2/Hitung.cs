using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perhitungan2
{
    public partial class Hitung : Form
    {
        public Hitung()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(int.TryParse(Nilai_1.Text, out int nilai1) && int.TryParse(Nilai_2.Text, out int nilai2))
            {
                int NA = nilai1 + nilai2;
                Hasil.Text = NA.ToString();
            }
            else
            {
                MessageBox.Show("Isi angka saja");
            }
        }
    }
}
