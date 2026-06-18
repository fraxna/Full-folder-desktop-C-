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

namespace Resto_Part_2
{
    public partial class ucManageEmployee : UserControl
    {
        public SqlConnection Connection = new SqlConnection(Koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter Adapter;
        public DataTable table;
        public SqlDataReader Reader;
        public string ID;

        public ucManageEmployee()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ucManageEmployee_Load(object sender, EventArgs e)
        {

        }

        public void showEm()
        {
            string show = "SELECT * FROM MsEmployee";
            command = new SqlCommand(show, Connection);
            Adapter = new SqlDataAdapter(command);
            table = new DataTable();

            Connection.Close();
            Connection.Open();
            Adapter.Fill(table);
            Connection.Close();

            dataGridView1.DataSource = table;
            dataGridView1.Columns[0].HeaderText = "Employee ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Email";
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].HeaderText = "Handphone";
            dataGridView1.Columns[5].HeaderText = "Position";
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            string search = "SELECT * FROM MsEmployee WHERE Name LIKE @a OR EmployeeID LIKE @b OR Name LIKE @c OR Handphone LIKE @d";
            command = new SqlCommand(search, Connection);
            command.Parameters.AddWithValue("@a", "%" + tSearch.Text + "%");
            command.Parameters.AddWithValue("@b", "%" + tSearch.Text + "%");
            command.Parameters.AddWithValue("@c", "%" + tSearch.Text + "%");
            command.Parameters.AddWithValue("@d", "%" + tSearch.Text + "%");
            Adapter = new SqlDataAdapter(command);
            table = new DataTable();

            Connection.Close();
            Connection.Open();
            Adapter.Fill(table);
            Connection.Close();

            dataGridView1.DataSource = table;
            dataGridView1.Columns[0].HeaderText = "Employee ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Email";
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].HeaderText = "Handphone";
            dataGridView1.Columns[5].HeaderText = "Position";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void reset()
        {
            tID.Text = string.Empty;
            tNama.Text = string.Empty;
            tEmail.Text = string.Empty;
            tHandphone.Text = string.Empty;
            cPosisi.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tEmail.Text) &&
                !string.IsNullOrEmpty(tHandphone.Text) && !string.IsNullOrEmpty(cPosisi.Text))
            {
                if(!Regex.IsMatch(tNama.Text, @"[a-zA-Z]\s+$"))
                {
                    if (tEmail.Text.Contains("@gmail.com"))
                    {
                        if (Int64.TryParse(tHandphone.Text, out Int64 nigga))
                        {
                            if (tHandphone.Text.Length >= 10 && tHandphone.Text.Length <= 12)
                            {
                                Connection.Close();
                                Connection.Open();

                                string insert = "INSERT INTO MsEmployee (Name, Email, Password, Handphone, Position) " +
                                    "VALUES (@a,@b, @c, @d, @e)";
                                command = new SqlCommand(insert, Connection);
                                command.Parameters.AddWithValue("@a", tNama.Text);
                                command.Parameters.AddWithValue("@b", tEmail.Text);
                                command.Parameters.AddWithValue("@c", tNama.Text);
                                command.Parameters.AddWithValue("@d", tHandphone.Text);
                                command.Parameters.AddWithValue("@e", cPosisi.Text);
                                command.ExecuteNonQuery();

                                insert = "SELECT TOP 1 EmployeeID " +
                                    "FROM MsEmployee " +
                                    "ORDER BY EmployeeID DESC";
                                command = new SqlCommand(insert, Connection);
                                Reader = command.ExecuteReader();
                                Reader.Read();
                                string emID = Reader.GetString(0);
                                Reader.Close();

                                insert = "SELECT PID FROM PID " +
                                    "WHERE Position = @a";
                                command = new SqlCommand(insert, Connection);
                                command.Parameters.AddWithValue("@a", cPosisi.Text);
                                Reader = command.ExecuteReader();
                                Reader.Read();
                                int PID = Reader.GetInt32(0);
                                Reader.Close();

                                insert = "INSERT INTO KID (EmployeeID, Handle, PID) " +
                                    "VALUES (@a, @b, @c)";
                                command = new SqlCommand(insert, Connection);
                                command.Parameters.AddWithValue("@a", emID);
                                command.Parameters.AddWithValue("@b", 0);
                                command.Parameters.AddWithValue("@c", PID);
                                command.ExecuteNonQuery();

                                Connection.Close();
                                MessageBox.Show("Selamat Data " + tNama.Text + " Telah Terdaftar", "Insert Berhasil");
                                reset();
                                showEm();
                            }
                            else
                            {
                                MessageBox.Show("Nomor Hanphone Tidak Boleh Kurang Dari 10 Atau Lebih Dari 12", "Insert Gagal");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nomor Handphone Hanya Boleh Berisi Angka Saja", "Insert Gagal");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Email Harus Menggunakan gmail.com", "Insert Gagal");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Nama Hanya Boleh Menggunakan Huruf", "Insert Gagal");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan", "Insert Gagal");
                return;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                ID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                tID.Text = ID;

                tNama.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                tEmail.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                tHandphone.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                cPosisi.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            }
            else
            {
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tID.Text) && !string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tEmail.Text) && 
                !string.IsNullOrEmpty(tHandphone.Text) && !string.IsNullOrEmpty(cPosisi.Text))
            {
                if (!Regex.IsMatch(tNama.Text, @"[a-zA-Z]\s+$"))
                {
                    if (tEmail.Text.Contains("@gmail.com"))
                    {
                        if (Int64.TryParse(tHandphone.Text, out Int64 nigga))
                        {
                            if (tHandphone.Text.Length >= 10 && tHandphone.Text.Length <= 12)
                            {
                                Connection.Close();
                                Connection.Open();

                                string Update = "UPDATE MsEmployee SET Name = @a, Email = @b, Handphone = @c, Position = @d " +
                                    "WHERE EmployeeID = @e";
                                command = new SqlCommand(Update, Connection);
                                command.Parameters.AddWithValue("@a", tNama.Text);
                                command.Parameters.AddWithValue("@b", tEmail.Text);
                                command.Parameters.AddWithValue("@c", tHandphone.Text);
                                command.Parameters.AddWithValue("@d", cPosisi.Text);
                                command.Parameters.AddWithValue("@e", ID);
                                command.ExecuteNonQuery();

                                Update = "SELECT PID FROM PID " +
                                    "WHERE Position = @a";
                                command = new SqlCommand(Update, Connection);
                                command.Parameters.AddWithValue("@a", cPosisi.Text);
                                Reader = command.ExecuteReader();
                                Reader.Read();
                                int PID = Reader.GetInt32(0);
                                Reader.Close();

                                Update = "UPDATE KID SET Handle = @a, PID = @b " +
                                    "WHERE EmployeeID = @c";
                                command = new SqlCommand(Update, Connection);
                                command.Parameters.AddWithValue("@a", 0);
                                command.Parameters.AddWithValue("@b", PID);
                                command.Parameters.AddWithValue("@c", ID);
                                command.ExecuteNonQuery();

                                Connection.Close();
                                MessageBox.Show("Selamat Data " + tNama.Text + " Telah Diupdate", "Update Berhasil");
                                reset();
                                showEm();
                            }
                            else
                            {
                                MessageBox.Show("Nomor Hanphone Tidak Boleh Kurang Dari 10 Atau Lebih Dari 12", "Update Gagal");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nomor Handphone Hanya Boleh Berisi Angka Saja", "Update Gagal");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Email Harus Menggunakan gmail.com", "Update Gagal");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Nama Hanya Boleh Menggunakan Huruf", "Update Gagal");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan", "Update Gagal");
                return;
            }
        }
    }
}
