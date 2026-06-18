using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class Form1 : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string chapc = "";
        public Timer tmr = new Timer();
        public int timer = 0;
        public bool generet = false;
        public bool kosong = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cek()
        {
            if(string.IsNullOrEmpty(tPassword.Text) || string.IsNullOrEmpty(tEmail.Text))
            {
                pChap.Image = null;
                timer = 0;
                tmr.Stop();
            }
            else
            {
                if (generet == false)
                {
                    if (!string.IsNullOrEmpty(tPassword.Text) && !string.IsNullOrEmpty(tEmail.Text))
                    {
                        stat();
                        generet = true;
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
        }

        private void stat()
        {
            timer = 0;
            tmr.Start();
            tmr.Interval = 1000;
            tmr.Tick += klik;
            createC();
        }

        private void klik(object sender, EventArgs args)
        {
            timer += 1;
            if(timer >= 300)
            {
                MessageBox.Show("Chapcha Telah Kadaluarsa :)");
                tmr.Stop();
                timer = 0;
                stat();
                generet = false;
            }
        }

        private void createC()
        {
            Random rnd = new Random();
            string ang = "1234567890qwertyabcdefLg";
            string ha = new string(Enumerable.Repeat(ang, 4)
                .Select(i => i[rnd.Next(i.Length)]).ToArray());
            chapc = ha.ToString();
            Image img = new Bitmap(67, 174);
            Graphics g = Graphics.FromImage(img);
            g.DrawString(chapc, new Font("Cursive", 12, FontStyle.Bold), Brushes.DarkViolet, 23, 25);
            pChap.Image = img;
            g.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (chapc == tCapcha.Text)
                {
                    if (!string.IsNullOrEmpty(tPassword.Text) && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrEmpty(tCapcha.Text))
                    {
                        if (tEmail.Text.Contains("@gmail.com"))
                        {
                            string sql = "SELECT TOP 1 * " +
                                "FROM MsEmployee " +
                                "WHERE Email = @a AND Password = @b " +
                                "ORDER BY EmployeeID DESC";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@a", tEmail.Text);
                            command.Parameters.AddWithValue("@b", tPassword.Text);
                            adapter = new SqlDataAdapter(command);
                            tabel = new DataTable();
                            adapter.Fill(tabel);

                            if (tabel.Rows.Count > 0)
                            {
                                foreach (DataRow row in tabel.Rows)
                                {
                                    Model.name = row["Name"].ToString();
                                    Model.id = row["EmployeeID"].ToString();
                                    Model.porole = row["Position"].ToString();
                                    pChap.Image = null;
                                    generet = false;
                                    clear();
                                    this.Hide();

                                    switch (row["Position"].ToString())
                                    {
                                        case "Admin":
                                            FrmAdmin ademine = new FrmAdmin();
                                            ademine.Show();
                                            break;
                                        case "Chef":
                                            FrmChef Chep = new FrmChef();
                                            Chep.Show();
                                            break;
                                        case "Officer":
                                            Frm_Cashire_Ut cshr = new Frm_Cashire_Ut();
                                            cshr.Show();
                                            break;
                                        default:
                                            return;
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                member();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Pastikan Email Menggunkan @gmail.com");
                            tEmail.Text = string.Empty;
                            tCapcha.Text = string.Empty;
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Mohon Isi Semua Data");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Capcha Salah");
                    tCapcha.Text = string.Empty;
                    stat();
                    return;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally 
            {
                Connection.Close();
                Model.cPass = false;
            }
        }

        private void member()
        {
            string sql = "SELECT Mm.MemberID, Mm.Name, MmD.Role " +
                "FROM MsMember AS Mm " +
                "JOIN MsMemberDetail AS MmD ON Mm.MemberID = MmD.MemberID " +
                "WHERE Mm.Email LIKE @a AND MmD.Password LIKE @b";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", tEmail.Text);
            command.Parameters.AddWithValue("@b", tPassword.Text);

            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            adapter.Fill(tabel);

            if (tabel.Rows.Count > 0)
            {
                DataRow row = tabel.Rows[0];
                Model.id = row["MemberID"].ToString();
                Model.name = row["Name"].ToString();
                Model.porole = row["Role"].ToString();

                this.Hide();
                FrmPembeli pem = new FrmPembeli();
                pem.Show();

                pChap.Image = null;
                generet = false;
                clear();
            }
            else
            {
                MessageBox.Show("Email Atau Password Salah");
                clear();
                return;
            }
        }

        private void clear()
        {
            tCapcha.Text = string.Empty;
            tEmail.Text = string.Empty;
            tPassword.Text = string.Empty;
        }

        private void tEmail_TextChanged(object sender, EventArgs e)
        {
            cek();
            if (string.IsNullOrEmpty(tEmail.Text))
            {
                generet = false;
            }
        }

        private void tPassword_TextChanged(object sender, EventArgs e)
        {
            cek();
            if (string.IsNullOrEmpty(tPassword.Text))
            {
                generet = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmOrder t = new FrmOrder();
            t.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
