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
    public partial class ucManageEmployee : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string Nama = string.Empty;
        public string Email = string.Empty;
        public string Posisi = string.Empty;
        public string Handphone = string.Empty;
        public string EmployeeID = string.Empty;

        public ucManageEmployee()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public void showdata()
        {
            string sql = "SELECT * FROM MsEmployee WHERE Position != @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", "Admin");
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Close();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;

            dataGridView1.Columns[0].HeaderText = "Employee ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Email";
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].HeaderText = "Handphone";
            dataGridView1.Columns[5].HeaderText = "Position";
            dataGridView1.Columns[6].Visible = false;
            dataGridView1.Columns[7].Visible = false;
        }

        private void insert()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrWhiteSpace(tHp.Text))
                {
                    if (!Regex.IsMatch(tNama.Text, @"^[a-zA-Z\s]+$"))
                    {
                        MessageBox.Show("Nama Tidak Boleh Mengangdung Angka Mohon Hapus Angka Ini ");
                        return;
                    }
                    else
                    {
                        if (!tEmail.Text.Contains("@gmail.com"))
                        {
                            MessageBox.Show("Pastikan Email Yang Di Masukan Kedalam Form Menggunakan @gmail.com");
                            return;
                        }
                        else
                        {
                            if (tHp.Text.Length >= 10 && tHp.Text.Length <= 12)
                            {
                                if (Int64.TryParse(tHp.Text, out Int64 hp))
                                {
                                    if(int.TryParse(tMax.Text, out int maxHandle))
                                    {
                                        if (maxHandle < 1 && maxHandle > 100)
                                        {
                                            MessageBox.Show("Maksimal Handle Tidak Boleh Kurang Dari 0 Dan Lebih Dari 100");
                                            return;
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(cPosisi.Text))
                                            {
                                                if(cPosisi.Text == "Chef" || cPosisi.Text == "Kurir")
                                                {
                                                    tMax.Enabled = true;
                                                    tMax.ReadOnly = false;

                                                    string sql = "INSERT INTO MsEmployee (Name, Email, Handphone, Password, Position, Handle, MaxHandle) " +
                                                            "VALUES (@a, @b, @c, @d, @e, @f, @g)";
                                                    command = new SqlCommand(sql, Connection);
                                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                                    command.Parameters.AddWithValue("@b", tEmail.Text);
                                                    command.Parameters.AddWithValue("@c", hp);
                                                    command.Parameters.AddWithValue("@d", tNama.Text);
                                                    command.Parameters.AddWithValue("@e", cPosisi.Text);
                                                    command.Parameters.AddWithValue("@f", 0);
                                                    command.Parameters.AddWithValue("@g", tMax.Text);
                                                    command.ExecuteNonQuery();

                                                    MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar");

                                                    ClearTb();
                                                }
                                                else
                                                {
                                                    tMax.Enabled = false;
                                                    tMax.ReadOnly = true;

                                                    string sql = "INSERT INTO MsEmployee (Name, Email, Handphone, Password, Position, Handle, MaxHandle) " +
                                                            "VALUES (@a, @b, @c, @d, @e, @f, @g)";
                                                    command = new SqlCommand(sql, Connection);
                                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                                    command.Parameters.AddWithValue("@b", tEmail.Text);
                                                    command.Parameters.AddWithValue("@c", hp);
                                                    command.Parameters.AddWithValue("@d", tNama.Text);
                                                    command.Parameters.AddWithValue("@e", cPosisi.Text);
                                                    command.Parameters.AddWithValue("@f", 0);
                                                    command.Parameters.AddWithValue("@g", 0);
                                                    command.ExecuteNonQuery();

                                                    MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar");

                                                    ClearTb();
                                                }
                                            }
                                            else
                                            {

                                                MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                                return;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                        return;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                return;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("eror at : " + ex.Message);
                return;
            }
            finally
            {
                Connection.Close();
                showdata();
            }
        }

        private void Delete()
        {
            Connection.Close();
            Connection.Open();

            using (SqlTransaction tran = Connection.BeginTransaction())
            {
                bool success = false;

                try
                {
                    DialogResult result = MessageBox.Show(
                        "Apakah Anda Yakin Ingin Menghapus Data " + Nama + " ?",
                        "Konfirmasi",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes) { return; };

                    string q1 = @"DELETE do
                          FROM DetailOrder AS do
                          JOIN HeaderOrder AS ho ON do.OrderID = ho.OrderID
                          WHERE ho.EmployeeID = @a";

                    command = new SqlCommand(q1, Connection, tran);
                    command.Parameters.AddWithValue("@a", EmployeeID);
                    command.ExecuteNonQuery();

                    q1 = @"DELETE FROM HeaderOrder WHERE EmployeeID = @a";
                    command = new SqlCommand(q1, Connection, tran);
                    command.Parameters.AddWithValue("@a", EmployeeID);
                    command.ExecuteNonQuery();

                    q1 = @"DELETE FROM MsEmployee WHERE EmployeeID = @a";
                    command = new SqlCommand(q1, Connection, tran);
                    command.Parameters.AddWithValue("@a", EmployeeID);
                    command.ExecuteNonQuery();

                    tran.Commit();
                    success = true;

                    MessageBox.Show("Data " + Nama + " Telah Dihapus");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (!success)
                        tran.Rollback();

                    Connection.Close();
                    showdata();
                    ClearTb();
                }
            }

        }

        private void ClearTb()
        {
            tNama.Text = string.Empty;
            tEmail.Text = string.Empty;
            tHp.Text = string.Empty;
            tEmID.Text = string.Empty;
            cPosisi.Text = string.Empty;

            Nama = string.Empty;
            Email = string.Empty;
            EmployeeID = string.Empty;
            Handphone = string.Empty;
            Posisi = string.Empty;
            tMax.Text = string.Empty;
        }

        private void update()
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrWhiteSpace(tHp.Text))
                {
                    DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengubah Data " + Nama + " ? ", "Konfirmasi",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (!Regex.IsMatch(tNama.Text, @"^[a-zA-Z\s]+$"))
                        {
                            MessageBox.Show("Nama Tidak Boleh Mengangdung Angka");
                            return;
                        }
                        else
                        {
                            if (!tEmail.Text.Contains("@gmail.com"))
                            {
                                MessageBox.Show("Pastikan Email Yang Di Masukan Kedalam Form Menggunakan @gmail.com");
                                return;
                            }
                            else
                            {
                                if (tHp.Text.Length >= 10 && tHp.Text.Length <= 12)
                                {
                                    if (Int64.TryParse(tHp.Text, out Int64 hp))
                                    {
                                        if (int.TryParse(tMax.Text, out int maxHandle))
                                        {
                                            if (maxHandle >= 1 && maxHandle <= 100)
                                            {
                                                if (!string.IsNullOrEmpty(cPosisi.Text))
                                                {
                                                    string sql = "UPDATE MsEmployee SET Name = @a, Email = @b, Handphone = @c, Password = @d, Position = @e, Handle = @f, MaxHandle = @g WHERE EmployeeID = @h";
                                                    command = new SqlCommand(sql, Connection);
                                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                                    command.Parameters.AddWithValue("@b", tEmail.Text);
                                                    command.Parameters.AddWithValue("@c", hp);
                                                    command.Parameters.AddWithValue("@d", tNama.Text);
                                                    command.Parameters.AddWithValue("@e", cPosisi.Text);
                                                    command.Parameters.AddWithValue("@f", 0);
                                                    command.Parameters.AddWithValue("@g", tMax.Text);
                                                    command.Parameters.AddWithValue("@h", EmployeeID);
                                                    command.ExecuteNonQuery();

                                                    MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar");

                                                    ClearTb();
                                                }
                                                else
                                                {

                                                    MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                MessageBox.Show("Maksimal Handle Tidak Boleh Kurang Dari 0 Dan Lebih Dari 100");
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                        return;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Mohon Isi Seluruh Data Dengan Benar");
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Mohon Isi Seluruh Data");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("eror at : " + ex.Message);
                return;
            }
            finally
            {
                Connection.Close();
                showdata();
            }
        }

        private void ucManageEmployee_Load(object sender, EventArgs e)
        {
            showdata();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            insert();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                EmployeeID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                Nama = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                Email = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                Handphone = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                Posisi = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                int da = Convert.ToInt32(dataGridView1.CurrentRow.Cells[7].Value);

                tEmID.Text = EmployeeID.ToString();
                tNama.Text = Nama;
                tEmail.Text = Email;
                tHp.Text = Handphone;
                cPosisi.Text = Posisi;
                if(Posisi == "Chef" || Posisi == "Kurir")
                {
                    tMax.Text = da.ToString();
                }
                else
                {
                    tMax.Text = "0";
                }
            }
            else
            {
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            update();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Delete();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cPosisi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
