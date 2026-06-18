using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto_Part_2
{
    public partial class Form1 : Form
    {
        public SqlConnection Connection = new SqlConnection(Koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter Adapter;
        public DataTable table;
        public SqlDataReader Reader;
        public bool cc;
        public string captcha;
        public Timer tmr = new Timer();
        public int tik;

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrEmpty(tPassword.Text))
            {
                if (tEmail.Text.Contains("@gmail.com"))
                {
                    string Login = "SELECT * FROM MsEmployee WHERE Email LIKE @a AND Password LIKE @b";
                    command = new SqlCommand(Login, Connection);
                    command.Parameters.AddWithValue("@a", tEmail.Text);
                    command.Parameters.AddWithValue("@b", tPassword.Text);
                    Adapter = new SqlDataAdapter(command);
                    table = new DataTable();
                    Connection.Close();
                    Connection.Open();
                    Adapter.Fill(table);
                    Connection.Close();

                    if (table.Rows.Count > 0)
                    {
                        foreach (DataRow row in table.Rows)
                        {
                            MessageBox.Show("ANDA LOGIN SEBAGAI " + row["Name"].ToString(), "LOGIN BERHASIL");
                            cc = true;
                            cek();
                            User.Nama = row["Name"].ToString();
                        }

                        tEmail.Text = string.Empty;
                        tPassword.Text = string.Empty;
                    }
                    else
                    {
                        MessageBox.Show("LOGIN INVALID EMAIL ATAU PASSWORD SALAH", "LOGIN GAGAL");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Pastikan Email Menggunakan '@gmail.com'", "LOGIN GAGAL");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan", "LOGIN GAGAL");
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            show();
        }

        private void cek()
        {
            pChapca.Visible = cc;
            pLogin.Visible = !cc;
            if (cc)
            {
                show();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cc = false;
            cek();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah anda yakin ingin kembali ke halaman login?", "KONFIRMASI", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                cc = false;
                cek();
                tmr.Stop();
                tik = 0;
            }
            else
            {
                return;
            }
        }

        private void gene()
        {
            const string chars = "FGIAOLRIEHLQWERTY1234567890";
            Random rand = new Random();
            char[] cc = new char[6];

            for (int i = 0; i < cc.Length; i++)
            {
                cc[i] = chars[rand.Next(chars.Length)];
            }

            captcha = new string(cc);
        }

        private void show()
        {
            timer();
            gene();

            Bitmap bmp = new Bitmap(200, 80);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            Font font = new Font("NOTO SANS JP", 36, FontStyle.Bold);
            g.DrawString(captcha, font, Brushes.Black, 10, 10);

            pCC.Image = bmp;
        }

        private void timer()
        {
            tmr.Stop();
            tik = 0;
            tmr.Start();
            tmr.Interval = 1000;
            tmr.Tick += Tmr_Tick;
        }

        private void Tmr_Tick(object sender, EventArgs e)
        {
            tik++;
            if (tik >= 300)
            {
                show();
                MessageBox.Show("WAKTU CAPTCHA HABIS, CAPTCHA AKAN DI REFRESH", "PEMBERITAHUAN");
            }
        }

        private void tCC_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tCC.Text) && tCC.Text == captcha)
            {
                MessageBox.Show("LOGIN BERHASIL, SELAMAT DATANG DI RESTO CAK TRUBUS", "LOGIN BERHASIL");
                Form_Admin sw = new Form_Admin();
                sw.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("CAPTCHA SALAH, SILAHKAN COBA LAGI", "LOGIN GAGAL");
                show();
                tCC.Clear();
                return;
            }
        }
    }
}
