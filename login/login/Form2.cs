using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void bSimpan_Click(object sender, EventArgs e)
        {
            string Nama = tNama.Text;
            string JK = "";
            if (rLaki.Checked)
            {
                JK = "LAKI-LAKI";
            }
            else if (rPerempuan.Checked)
            {
                JK = "PEREMPUAN";
            }
            string TempatLahir = tTempatLahir.Text;
            string Agama = cmAgama.Text;
            string TglLahir = dtTglLahir.Value.ToString("dd-MM-yyyy");
            string Alamat = rtAlamat.Text;
            string Hobi1 = "" ;
            string Hobi2 = "";
            string Hobi3 = "";
            string Hobi4 = "";

            if (cbMembaca.Checked == true)
            {
                Hobi1 = "Membaca";
            }
            if (cbMaingame.Checked == true)
            {

                Hobi2 = "Main Game";
            }
            if (cbMEnyanyi.Checked == true)
            {
                Hobi3 = "Menyanyi";
            }
            if (cbMemasak.Checked == true)
            {
                Hobi4 = "Memasak";
            }

            string HOBI = Hobi1 + " " + Hobi2 + " " + Hobi3 + " " + Hobi4;

            dGHasil.Rows.Add(Nama, JK, TempatLahir, TglLahir, Alamat, Agama, HOBI);
        }
                private void rLaki_CheckedChanged(object sender, EventArgs e)
                {

                }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dGHasil.SelectedRows)
            {
                dGHasil.Rows.RemoveAt(row.Index);
            }
        }
    }
}
