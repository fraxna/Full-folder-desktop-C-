using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Burger_ngger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            sidePanel.Height = button5.Height;
            sidePanel.Top = button5.Top;
            home1.BringToFront();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            sidePanel.Height = button1.Height;
            sidePanel.Top = button1.Top;
            yz651.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            sidePanel.Height = button2.Height;
            sidePanel.Top = button2.Top;
            yz851.BringToFront();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            sidePanel.Height = button3.Height;
            sidePanel.Top = button3.Top;
            yz1251.BringToFront();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            sidePanel.Height = button4.Height;
            sidePanel.Top = button4.Top;
            yz2501.BringToFront();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            sidePanel.Height = button5.Height;
            sidePanel.Top = button5.Top;
            home1.BringToFront();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            about1.BringToFront();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            about1.BringToFront();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            about1.BringToFront();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            about1.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ig1.BringToFront();
        }

        private void home1_Load(object sender, EventArgs e)
        {
        }

        private void home1_Load_1(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
