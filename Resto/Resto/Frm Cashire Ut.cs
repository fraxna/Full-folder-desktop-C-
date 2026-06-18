using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class Frm_Cashire_Ut : Form
    {
        public Frm_Cashire_Ut()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ucChangePass1.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 frm = new Form1();
            frm.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Frm_Cashire_Ut_Load(object sender, EventArgs e)
        {
            ucMenageMember1.BringToFront();
            ucMenageMember1.showdata();
            lNama.Text = Model.name;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Model.cPass == false)
            {
                ucMenageMember1.BringToFront();
                ucMenageMember1.showdata();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Model.cPass == false)
            {
                ucTopUp1.BringToFront();
                ucTopUp1.showdata();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void ucTopUp1_Load(object sender, EventArgs e)
        {

        }
    }
}
