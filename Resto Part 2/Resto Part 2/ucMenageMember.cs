using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Resto_Part_2
{
    public partial class ucMenageMember : UserControl
    {
        public SqlConnection Connection = new SqlConnection(Koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter Adapter;
        public DataTable table;
        public SqlDataReader Reader;

        public ucMenageMember()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void showMember()
        {
            string show = "SELECT * FROM MsMember";
            command = new SqlCommand(show, Connection);
            Adapter = new SqlDataAdapter(command);
            table = new DataTable();
            Connection.Open();
            Adapter.Fill(table);
            Connection.Close();
            dataGridView1.DataSource = table;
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
            tHandphone.Text = string.Empty;
            tEmail.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(tID.Text) && !string.IsNullOrEmpty(tNama.Text) &&
                !string.IsNullOrEmpty(tHandphone.Text) && !string.IsNullOrEmpty(tEmail.Text))
            {
                if(!Regex.IsMatch(tNama.Text, @"[a-zA-Z]\s+$"))
                {
                    if(Int64.TryParse(tHandphone.Text, out Int64 ang))
                    {
                        if(ang.ToString().Length >= 10 && ang.ToString().Length <= 12)
                        {
                            if (tEmail.Text.Contains("@gmail.com"))
                            {
                                string insert = "INSERT INTO MsMember (Name, Email, Handphone, JoinDate) " +
                                    "VALUES (@a, @b, @c, @d)";
                                command = new SqlCommand(insert, Connection);
                                command.Parameters.AddWithValue("@a", tNama.Text);
                                command.Parameters.AddWithValue("@b", tEmail.Text);
                                command.Parameters.AddWithValue("@c", ang);
                                command.Parameters.AddWithValue("@d", DateTime.Now);
                                Connection.Open();
                                command.ExecuteNonQuery();

                                insert = "SELECT TOP 1 * " +
                                    "FROM MsMember " +
                                    "ORDER BY MemberID DESC";
                                command = new SqlCommand (insert, Connection);
                                Reader = command.ExecuteReader();
                                Reader.Read();
                                string IDMem = Reader.GetString(0);
                                Reader.Close();

                                insert = "INSERT INTO MemberDetail (MemberID, Password, Status, OrderID) " +
                                    "VALUES (@a, @b, @c, @d)";
                                command = new SqlCommand(insert, Connection);
                                command.Parameters.AddWithValue("@a", IDMem);
                                command.Parameters.AddWithValue("@b", tNama.Text);
                                command.Parameters.AddWithValue("@c", "First");
                                command.Parameters.AddWithValue("@d", 0123456789);
                                command.ExecuteNonQuery();

                                Connection.Close();
                                MessageBox.Show("Member " + tNama.Text + " Berhasil Ditambahkan", "INSERT BERHASIL!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                showMember();
                                clear();
                            }
                            else
                            {
                                MessageBox.Show("Email Harus Menggunakan '@gmail.com'", "INSERT GAGAL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nomor Hanphone Tidak Boleh Lebih Dari 12 Dan Kurang Dari 10 Digit", "INSERT GAGAL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nomor Hanphone Hanya Boleh Menggunkan Angka", "INSERT GAGAL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Nama Member tidak boleh menggunakan angka", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Mohon Lengkapi Semua Data Dengan Benar", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                tID.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                tNama.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                tEmail.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                tHandphone.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            }
            else
            {
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult update = MessageBox.Show("Apakah Anda Ingin Mengupdate Data Ini?", "UPDATE DATA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (update == DialogResult.Yes)
            {
                if (!string.IsNullOrEmpty(tID.Text) && !string.IsNullOrEmpty(tNama.Text) &&
                    !string.IsNullOrEmpty(tHandphone.Text) && !string.IsNullOrEmpty(tEmail.Text))
                {
                    if (!Regex.IsMatch(tNama.Text, @"[a-zA-Z]\s+$"))
                    {
                        if (Int64.TryParse(tHandphone.Text, out Int64 ang))
                        {
                            if (ang.ToString().Length >= 10 && ang.ToString().Length <= 12)
                            {
                                if (tEmail.Text.Contains("@gmail.com"))
                                {
                                    string insert = "UPDATE MsMember SET Name = @a, Email = @b, Handphone = @c, JoinDate = @d " +
                                        "WHERE MemberID = @1";
                                    command = new SqlCommand(insert, Connection);
                                    command.Parameters.AddWithValue("@1", tID.Text);
                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                    command.Parameters.AddWithValue("@b", tEmail.Text);
                                    command.Parameters.AddWithValue("@c", ang);
                                    command.Parameters.AddWithValue("@d", DateTime.Now);
                                    Connection.Open();
                                    command.ExecuteNonQuery();
                                    Connection.Close();
                                    MessageBox.Show("Member " + tNama.Text + " Berhasil Diupdate", "INSERT BERHASIL!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    showMember();
                                    clear();
                                }
                                else
                                {
                                    MessageBox.Show("Email Harus Menggunakan '@gmail.com'", "INSERT GAGAL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nomor Hanphone Tidak Boleh Lebih Dari 12 Dan Kurang Dari 10 Digit", "INSERT GAGAL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nomor Hanphone Hanya Boleh Menggunkan Angka", "INSERT GAGAL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nama Member tidak boleh menggunakan angka", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Lengkapi Semua Data Dengan Benar", "UPDATE GAGAL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                clear();
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}
