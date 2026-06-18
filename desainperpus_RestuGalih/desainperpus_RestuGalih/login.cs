using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace desainperpus_RestuGalih
{
    public partial class login : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        Timer tmr;
        bool oleh = false;
        private int time = 0;
        string captchagene = " ";

        public login()
        {
            InitializeComponent();
        }

        private void cek()
        {
            if (oleh == false)
            {
                if (!string.IsNullOrEmpty(tUsername.Text) && !string.IsNullOrEmpty(tPassword.Text))
                {
                    tCaptcha.Clear();
                    refresh();
                    oleh = true;
                }
            }
            else
            {
                return;
            }
        }

        private void refresh() 
        {
            tmr = new Timer();
            tmr.Stop();
            tmr.Interval = 300;
            tmr.Tick += tmr_tick;
            tmr.Start();
            getCapcha();
        }

        private void tmr_tick(object sender, EventArgs e)
        {
            time += 1;
            if(time >= 300)
            {
                getCapcha();
                tmr.Stop();
                time = 0;
                MessageBox.Show("captcha telah kadaluarsa");
            }
        }

        void getCapcha()
        {
            Random rdm2 = new Random();
            string chars = "qewrtyupkjhgfdsaxzcvbnABCDEFG123456789";
            string chapchat = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[rdm2.Next(s.Length)]).ToArray());
            captchagene = chapchat.ToString();
            Image image = new Bitmap(126, 67);
            Graphics g = Graphics.FromImage(image);
            g.DrawString(captchagene, new Font("Tahoma", 18, FontStyle.Bold), Brushes.BlueViolet, 25, 20);
            pcCaptcha.Image = image;
            g.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tCaptcha.Text == captchagene)
            {
                Connection.Close();
                Connection.Open();
                string sql = "SELECT * FROM TB_User WHERE username = '" + tUsername.Text + "'AND password = '" + tPassword.Text + "'";
                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);
                Connection.Close();

                Connection.Open();
                if (tabel.Rows.Count > 0)
                {
                    foreach (DataRow dr in tabel.Rows)
                    {
                        if (dr["role"].ToString() == "admin")
                        {
                            reader = command.ExecuteReader();
                            reader.Read();
                            Model.name = reader.GetString(1);

                            this.Hide();
                            ademin panggil = new ademin();
                            panggil.Show();
                        }
                        else if (dr["role"].ToString() == "siswa")
                        {
                            reader = command.ExecuteReader();
                            reader.Read();
                            Model.name = reader.GetString(1);

                            this.Hide();
                            Siswa panggil = new Siswa();
                            panggil.Show();
                        }
                        tmr.Stop();
                        time = 0;
                    }
                    Connection.Close();
                }
                else
                {
                    MessageBox.Show("Invalid Login Please Check Username And Password");
                }
            }
            else
            {
                time = 0;
                tmr.Stop();
                if (!string.IsNullOrEmpty(tCaptcha.Text))
                {
                    tCaptcha.Clear();
                    refresh();
                    MessageBox.Show("CAPTCHA INVALID MOHON DI CEK LAGI !");
                }
                else
                {
                    MessageBox.Show("ANDA BELUM MEMASUKAN CAPTCHA");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void tUsername_TextChanged(object sender, EventArgs e)
        {
            cek();
            if (string.IsNullOrEmpty(tUsername.Text))
            {
                oleh = false;
            }
        }

        private void tPassword_TextChanged(object sender, EventArgs e)
        {
            cek();
            if (string.IsNullOrEmpty(tPassword.Text))
            {
                oleh = false;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
    

