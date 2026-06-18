using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Resto
{
    public partial class ucMenageMember : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public DateTime exp;
        public string MemberID = string.Empty;
        public string Nama = string.Empty;
        public string Email = string.Empty;
        public string Handphone = string.Empty;
        public string Join = string.Empty;
        public int HargaPaket = 0;

        public ucMenageMember()
        {
            InitializeComponent();
        }

        public void showdata()
        {
            string sql = "SELECT * FROM MsMember";
            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Close();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "Member ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Email";
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].HeaderText = "Join Date";
        }

        private void clear()
        {
            tID.Text = string.Empty;
            tNama.Text = string.Empty;
            tHp.Text = string.Empty;
            tEmail.Text = string.Empty;

            MemberID = string.Empty;
            Nama = string.Empty;
            Email = string.Empty;
            Handphone = string.Empty;
            Join = string.Empty;
        }

        private void insert()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text)
                    && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrEmpty(tHp.Text))
                {
                    if (Regex.IsMatch(tNama.Text, @"^[a-zA-Z\s]+$"))
                    {
                        if (tEmail.Text.Contains("@gmail.com"))
                        {
                            if (tHp.Text.Length >= 10 && tHp.Text.Length <= 12)
                            {
                                if (Int64.TryParse(tHp.Text, out Int64 angHP))
                                {
                                    DateTime join = DateTime.Now;
                                    exp = join.AddMonths(1);
                                    DateTime tenggang = exp.AddMonths(1);

                                    string sql = "INSERT INTO MsMember (Name, Email, Handphone, JoinDate, Exp, Tenggang, Poin, TipeLangganan) " +
                                            "VALUES (@1, @2, @3, @4, @5, @6, @7, @8)";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@1", tNama.Text);
                                    command.Parameters.AddWithValue("@2", tEmail.Text);
                                    command.Parameters.AddWithValue("@3", angHP.ToString());
                                    command.Parameters.AddWithValue("@4", join);
                                    command.Parameters.AddWithValue("@5", exp);
                                    command.Parameters.AddWithValue("@6", tenggang);
                                    command.Parameters.AddWithValue("@7", 0);
                                    command.Parameters.AddWithValue("@8", "Bulanan");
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

                                    MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar Sebagai Member");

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
                                MessageBox.Show("Nomor Handphone Tidak Boleh Kurang Dari 10 digit Dan Lebih Dari 12 digit");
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
                MessageBox.Show(ex.Message);
                Console.WriteLine(ex.ToString());
                return;
            }
            finally
            {
                Connection.Close();
                showdata();
            }
        }

        private void update()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengupdate Data " + Nama + " ? ", "Konfirmasi",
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
                                if (tHp.Text.Length >= 10 && tHp.Text.Length <= 12)
                                {
                                    if (Int64.TryParse(tHp.Text, out Int64 angHP))
                                    {
                                        string sql = "UPDATE MsMember SET Name = @a, Email = @b, Handphone = @c " +
                                            "WHERE MemberID LIKE @e";
                                        command = new SqlCommand(sql, Connection);
                                        command.Parameters.AddWithValue("@a", tNama.Text);
                                        command.Parameters.AddWithValue("@b", tEmail.Text);
                                        command.Parameters.AddWithValue("@c", tHp.Text);
                                        command.Parameters.AddWithValue("@e", MemberID);
                                        command.ExecuteNonQuery();

                                        sql = "UPDATE MsMemberDetail SET Password = @a " +
                                            "WHERE MemberID LIKE @b";
                                        command = new SqlCommand(sql, Connection);
                                        command.Parameters.AddWithValue("@a", tNama.Text);
                                        command.Parameters.AddWithValue("@b", MemberID);
                                        command.ExecuteNonQuery();

                                        MessageBox.Show("Selamat Data " + Nama + " Telah Terupdate");

                                        MemberID = string.Empty;
                                        Nama = string.Empty;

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
                                    MessageBox.Show("Nomor Handphone Tidak Boleh Kurang Dari 10 digit Dan Lebih Dari 12 digit");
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
                showdata();
            }
        }

        private void delete()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Data " + Nama + " ? ", "KONFIRMASI",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {

                    string sql = "DELETE FROM MsMemberDetail WHERE MemberID LIKE @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", MemberID);
                    command.ExecuteNonQuery();

                    sql = "DELETE FROM MsMember WHERE MemberID Like @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", MemberID);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Data " + Nama + " Telah Dihapus");

                    clear();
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
                showdata();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void ucMenageMember_Load(object sender, EventArgs e)
        {
            showdata();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                MemberID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                Nama = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                Email = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                Handphone = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                Join = dataGridView1.CurrentRow.Cells[4].Value.ToString();

                tID.Text = MemberID.ToString();
                tNama.Text = Nama.ToString();
                tEmail.Text = Email.ToString();
                tHp.Text = Handphone.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            insert();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            update();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            delete();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
