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
    public partial class FrmChef : Form
    {
        public FrmChef()
        {
            InitializeComponent();
        }

        private void FrmChef_Load(object sender, EventArgs e)
        {
            lNama.Text = Model.name;
            ucViewOrder1.BringToFront();
            ucViewOrder1.ShowCB();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ucChangePass1.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Model.cPass == false)
            {
                ucViewOrder1.BringToFront();
                ucViewOrder1.ShowCB();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 frm = new Form1();
            frm.Show();
        }
    }
}
