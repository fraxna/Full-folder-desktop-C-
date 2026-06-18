using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class FrmChangePass : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public bool cPass = false;

        public FrmChangePass()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(tConfirm.Text) && !string.IsNullOrEmpty(tNew.Text) && !string.IsNullOrEmpty(tOld.Text))
            {
                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengganti Password User " + Model.name + " ?", "konfirmasi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                try
                {
                    Connection.Close();
                    Connection.Open();

                    string sql = "SELECT Password FROM MsEmployee WHERE EmployeeID LIKE @a AND Name LIKE @b AND Password LIKE @c";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", Model.id);
                    command.Parameters.AddWithValue("@b", Model.name);
                    command.Parameters.AddWithValue("@c", tOld.Text);
                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    adapter.Fill(tabel);

                    if (tabel.Rows.Count > 0)
                    {
                        if (tNew.Text == tConfirm.Text)
                        {
                            sql = "UPDATE MsEmployee SET password = @d WHERE EmployeeID LIKE @a AND Name LIKE @b AND Password LIKE @c";
                            command = new SqlCommand(sql, Connection);
                            command.Parameters.AddWithValue("@d", tConfirm.Text);
                            command.Parameters.AddWithValue("@a", Model.id);
                            command.Parameters.AddWithValue("@b", Model.name);
                            command.Parameters.AddWithValue("@c", tOld.Text);
                            command.ExecuteNonQuery();

                            MessageBox.Show("Password User " + Model.name + " Telah Diganti");

                            clear();

                            cPass = true;
                        }
                        else
                        {
                            MessageBox.Show("Form New Password Dan Confirm Password Tidak Sama");
                            return;
                        }
                    }
                    else
                    {
                        sql = "SELECT Password FROM MsMemberDetail WHERE MemberID LIKE @a AND Password LIKE @c";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@a", Model.id);
                        command.Parameters.AddWithValue("@c", tOld.Text);
                        adapter = new SqlDataAdapter(command);
                        tabel = new DataTable();
                        adapter.Fill(tabel);

                        if (tabel.Rows.Count > 0)
                        {
                            if (tNew.Text == tConfirm.Text)
                            {
                                sql = "UPDATE MsMemberDetail SET password = @d WHERE MemberID LIKE @a AND Password LIKE @c";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@d", tConfirm.Text);
                                command.Parameters.AddWithValue("@a", Model.id);
                                command.Parameters.AddWithValue("@c", tOld.Text);
                                command.ExecuteNonQuery();

                                MessageBox.Show("Password User " + Model.name + " Telah Diganti");

                                clear();

                                cPass = true;
                            }
                            else
                            {
                                MessageBox.Show("Form New Password Dan Confirm Password Tidak Sama");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Data " + Model.name + " Tidak Ditemukan");
                            return;
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    Connection.Close();
                }
            }
            else
            {
                MessageBox.Show("Anda Belum Mengisi Seluruh Data");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 fLogin = new Form1();
            fLogin.Show();
        }

        private void clear()
        {
            tConfirm.Text = string.Empty;
            tOld.Text = string.Empty;
            tNew.Text = string.Empty;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (cPass == false)
            {
                switch (Model.porole)
                {
                    case "Admin":
                        this.Close();
                        FrmAdminNav aNav = new FrmAdminNav();
                        aNav.Show();
                        break;

                    case "Chef":
                        this.Close();
                        FrmChefNav cNav = new FrmChefNav();
                        cNav.Show();
                        break;

                    case "Cashire":
                        this.Close();
                        FrmCashireNav ChNav = new FrmCashireNav();
                        ChNav.Show();
                        break;

                    case "Member":
                        this.Close();
                        FrmMemberNav mNav = new FrmMemberNav();
                        mNav.Show();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Setelah Mengganti Sandi Anda Tidak Dapat Kembali Lagi Ke Menu Navigasi Sebelumnya, Mohon Untuk Login Kembali", "Konfirmasi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }
    }
}
