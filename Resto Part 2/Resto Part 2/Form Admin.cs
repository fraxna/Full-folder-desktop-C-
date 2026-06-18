using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto_Part_2
{
    public partial class Form_Admin : Form
    {
        public Form_Admin()
        {
            InitializeComponent();
        }

        private void Form_Admin_Load(object sender, EventArgs e)
        {
            shownama();
            ucManageEmployee1.BringToFront();
            ucManageEmployee1.showEm();
        }

        private void shownama()
        {
            lNama.Text = User.Nama;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ucManageEmployee1.BringToFront();
            ucManageEmployee1.showEm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ucManageMenu1.BringToFront();
            ucManageMenu1.showMenu();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ucMenageMember1.BringToFront();
            ucMenageMember1.showMember();
        }
    }
}
