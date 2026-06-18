using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class FrmMember : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int ID_DetailEdit = 0;
        public string ID = "";
        public string namaEdit = "";

        public FrmMember()
        {
            InitializeComponent();
            ShowData();
        }

        public void ShowData()
        {
            string sql = "SELECT MemberID, Name, Email, JoinDate FROM MsMember";
            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "Member ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Email";
            dataGridView1.Columns[3].HeaderText = "Join Date";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text)
                    && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrEmpty(tHp.Text))
                {
                    if(Regex.IsMatch(tNama.Text, @"^[a-zA-Z\s]+$"))
                    {
                        if (tEmail.Text.Contains("@gmail.com"))
                        {

                            if(Int64.TryParse(tHp.Text, out Int64 angHP))
                            {
                                string sql = "INSERT INTO MsMember (Name, Email, Handphone, JoinDate) " +
                                        "VALUES (@a, @b, @c, @d) ";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@a", tNama.Text);
                                command.Parameters.AddWithValue("@b", tEmail.Text);
                                command.Parameters.AddWithValue("@c", angHP.ToString());
                                command.Parameters.AddWithValue("@d", DateTime.Now.ToString("d"));
                                command.ExecuteNonQuery();

                                sql = "SELECT TOP 1 * FROM MsMember ORDER BY MemberID DESC";
                                command = new SqlCommand(sql, Connection);
                                reader = command.ExecuteReader();
                                reader.Read();
                                string lastID = reader.GetString(0);
                                reader.Close();

                                sql = "INSERT INTO MsMemberDetail (MemberID, Password, Role) " +
                                    "VALUES (@a, @b, @c)";
                                command = new SqlCommand(sql, Connection);
                                command.Parameters.AddWithValue("@a", lastID);
                                command.Parameters.AddWithValue("@b", tNama.Text);
                                command.Parameters.AddWithValue("@c", "Member");
                                command.ExecuteNonQuery();

                                clear();

                                MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar Sebagai Member");
                            }
                            else
                            {
                                MessageBox.Show("Nomor Hp Hanya Boleh Menggunakan Angka");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Pastikan Email Menggunakan @gmail.com");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nama Tidak Boleh Menggunakan Angka");
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); return;
            }
            finally
            {
                Connection.Close();
                ShowData();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengupdate Data " + namaEdit + " ? ", "Konfirmasi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {

                    if (!string.IsNullOrEmpty(tNama.Text)
                        && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrEmpty(tHp.Text))
                    {
                        if (Regex.IsMatch(tNama.Text, @"^[a-zA-Z\s]+$"))
                        {
                            if (tEmail.Text.Contains("@gmail.com"))
                            {

                                if (Int64.TryParse(tHp.Text, out Int64 angHP))
                                {
                                    string sql = "UPDATE MsMember SET Name = @a, Email = @b, Handphone = @c " +
                                        "WHERE MemberID LIKE @d";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                    command.Parameters.AddWithValue("@b", tEmail.Text);
                                    command.Parameters.AddWithValue("@c", tHp.Text);
                                    command.Parameters.AddWithValue("@d", ID);
                                    command.ExecuteNonQuery();

                                    sql = "UPDATE MsMemberDetail SET Password = @a " +
                                        "WHERE MemberID LIKE @b AND MemberID_Detail = @c";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                    command.Parameters.AddWithValue("@b", ID.ToString());
                                    command.Parameters.AddWithValue("@c", ID_DetailEdit);
                                    command.ExecuteNonQuery();

                                    MessageBox.Show("Selamat Data " + namaEdit + " Telah Terupdate");

                                    ID = string.Empty;
                                    ID_DetailEdit = 0;
                                    namaEdit = string.Empty;

                                    clear();

                                }
                                else
                                {
                                    MessageBox.Show("Nomor Hp Hanya Boleh Menggunakan Angka");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Pastikan Email Menggunakan @gmail.com");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nama Tidak Boleh Menggunakan Angka");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                        return;
                    }
                }
                else
                {
                    clear();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                Connection.Close();
                ShowData();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Data " + namaEdit + " ? ", "KONFIRMASI",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {

                    string sql = "DELETE FROM MsMemberDetail WHERE MemberID LIKE @a AND MemberID_Detail = @b";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ID);
                    command.Parameters.AddWithValue("@b", ID_DetailEdit);
                    command.ExecuteNonQuery();

                    sql = "DELETE FROM MsMember WHERE MemberID Like @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ID);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Data " + namaEdit + " Telah Dihapus");

                    namaEdit = string.Empty;
                    ID_DetailEdit = 0;
                    ID = string.Empty;
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                Connection.Close();
                ShowData();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAdminNav show = new FrmAdminNav();
            show.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void clear()
        {
            tID.Text = string.Empty;
            tNama.Text = string.Empty;
            tEmail.Text = string.Empty;
            tHp.Text = string.Empty;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();
                string NoHP;
                tNama.Text = namaEdit;

                if (dataGridView1.SelectedRows.Count > 0)
                {
                    ID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                    namaEdit = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                    tEmail.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                    tID.Text = ID.ToString();
                    tNama.Text = namaEdit;

                    string sql = "SELECT Handphone FROM MsMember WHERE MemberID = @a " +
                        "SELECT MemberID_Detail FROM MsMemberDetail WHERE MemberID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ID);
                    reader = command.ExecuteReader();
                    if(reader.Read())
                    {
                        NoHP = reader.GetString(0);
                        reader.Close();
                    }
                    else
                    {
                        tHp.Text = string.Empty;
                        return;
                    }

                    sql = "SELECT MemberID_Detail FROM MsMemberDetail WHERE MemberID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", ID);
                    reader = command.ExecuteReader();
                    reader.Read();
                    ID_DetailEdit = reader.GetInt32(0);
                    reader.Close();

                    tHp.Text = NoHP;
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                reader.Close();
                Connection.Close();
            }
        }
    }
}
