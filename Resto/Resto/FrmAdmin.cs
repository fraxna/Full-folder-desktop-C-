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
    public partial class FrmAdmin : Form
    {
        public FrmAdmin()
        {
            InitializeComponent();
        }

        private void logout()
        {
            this.Close();
            Form1 lot = new Form1();
            lot.Show();
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
            ucManageEmployee1.BringToFront();
            lNama.Text = Model.name;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            logout();  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Model.cPass == false)
            {
                ucManageEmployee1.BringToFront();
                ucManageEmployee1.showdata();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ucChangePass1.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(Model.cPass == false)
            {

            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(Model.cPass == false)
            {
                ucMenageMenu1.BringToFront();
                ucMenageMenu1.showdata();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if(Model.cPass == false)
            {
                ucREport1.BringToFront();
            }
            else
            {
                MessageBox.Show("Sehabis Mengganti Password Harap Log-Out Terlebih Dahulu");
                return;
            }
        }
    }
}
