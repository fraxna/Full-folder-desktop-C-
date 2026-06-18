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
    public partial class FrmMemberNav : Form
    {
        public FrmMemberNav()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmOrder or = new FrmOrder();
            or.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmChangePass cp = new FrmChangePass();
            cp.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 fr = new Form1();
            fr.Show();
        }

        private void FrmMemberNav_Load(object sender, EventArgs e)
        {
            lNama.Text = Model.name;
        }
    }
}
