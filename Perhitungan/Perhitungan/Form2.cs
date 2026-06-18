using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perhitungan
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int nilai1 = int.Parse(tNilai1.Text);
            int nilai2 = int.Parse(tNilai2.Text);
            double hasil = (double) nilai1 + nilai2;
            tHasil.Text= hasil.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int nilai1 = int.Parse(tNilai1.Text);
            int nilai2 = int.Parse(tNilai2.Text);
            double hasil = (double) nilai1 - nilai2;
            tHasil.Text = hasil.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int nilai1 = int.Parse(tNilai1.Text);
            int nilai2 = int.Parse(tNilai2.Text);
            double hasil = (double) nilai1 * nilai2;
            tHasil.Text = hasil.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int nilai1 = int.Parse(tNilai1.Text);
            int nilai2 = int.Parse(tNilai2.Text);
            double hasil = (double) nilai1 / nilai2;
            tHasil.Text = hasil.ToString();
        }
    }
}
