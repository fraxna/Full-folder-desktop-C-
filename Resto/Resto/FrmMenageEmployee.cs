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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Resto
{
    public partial class FrmMenageEmployee : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string idEdit = "";
        public string namaEdit;

        public FrmMenageEmployee()
        {
            InitializeComponent();
        }

        private void FrmMenageEmployee_Load(object sender, EventArgs e)
        {
            ShowData();
        }

        public void ShowData()
        {
            try
            {
                string sql = "SELECT * FROM MsEmployee";
                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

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
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if(!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrWhiteSpace(tHp.Text))
                {
                    if(!Regex.IsMatch(tNama.Text, @"^[a-zA-Z\s]+$"))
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
                            if (Int64.TryParse(tHp.Text, out Int64 hp))
                            {
                                if (!string.IsNullOrEmpty(cPosisi.Text))
                                {
                                    string sql = "INSERT INTO MsEmployee (Name, Email, Handphone, Password, Position) " +
                                                "VALUES (@a, @b, @c, @d, @e)";
                                    command = new SqlCommand(sql, Connection);
                                    command.Parameters.AddWithValue("@a", tNama.Text);
                                    command.Parameters.AddWithValue("@b", tEmail.Text);
                                    command.Parameters.AddWithValue("@c", hp);
                                    command.Parameters.AddWithValue("@d", tNama.Text);
                                    command.Parameters.AddWithValue("@e", cPosisi.Text);
                                    command.ExecuteNonQuery();

                                    sql = "SELECT TOP 1 EmployeeID FROM MsEmployee";
                                    command = new SqlCommand(sql, Connection);
                                    reader = command.ExecuteReader();
                                    reader.Read();
                                    string id = reader.GetString(0);
                                    reader.Close();


                                    if (cPosisi.Text == "Chef")
                                    {
                                        sql = "INSERT INTO MsChef (EmployeeID, Handle) " +
                                            "VALUES (@a, @b)";
                                        command = new SqlCommand(sql, Connection);
                                        command.Parameters.AddWithValue("@a", id);
                                        command.Parameters.AddWithValue("@b", 0);
                                        command.ExecuteNonQuery();

                                        MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar");

                                        ClearTb();
                                    }
                                    else
                                    {
                                        ClearTb();

                                        MessageBox.Show("Selamat " + tNama.Text + " Telah Terdaftar");
                                    }
                                }
                                else
                                {

                                    MessageBox.Show("Mohon Isi Form Posisi");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nomor Handphone Hanya Boleh Berisi Angka");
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
            catch(Exception ex)
            {
                MessageBox.Show("eror at : " +  ex.Message);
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
            this.Close();
            FrmAdminNav back = new FrmAdminNav();
            back.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();

                if (!string.IsNullOrEmpty(tNama.Text) && !string.IsNullOrEmpty(tEmail.Text) && !string.IsNullOrWhiteSpace(tHp.Text))
                {
                    DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Mengubah Data " + namaEdit + " ? ", "Konfirmasi", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if(result == DialogResult.Yes)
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
                                if (Int64.TryParse(tHp.Text, out Int64 hp))
                                {
                                    if (!string.IsNullOrEmpty(cPosisi.Text))
                                    {
                                        string sql = "UPDATE MsEmployee SET Name = @a, Email = @b, Handphone = @c, Password = @d, Position = @e " +
                                            "WHERE EmployeeID LIKE @f";
                                        command = new SqlCommand(sql, Connection);
                                        command.Parameters.AddWithValue("@a", tNama.Text);
                                        command.Parameters.AddWithValue("@b", tEmail.Text);
                                        command.Parameters.AddWithValue("@c", hp);
                                        command.Parameters.AddWithValue("@d", tNama.Text);
                                        command.Parameters.AddWithValue("@e", cPosisi.Text);
                                        command.Parameters.AddWithValue("@f", idEdit);
                                        command.ExecuteNonQuery();


                                        MessageBox.Show("Selamat Data " + namaEdit + " Telah Diupdate");

                                        ClearTb();

                                        idEdit = string.Empty;
                                    }
                                    else
                                    {
                                        MessageBox.Show("Mohon Isi Form Posisi");
                                        return;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Nomor Handphone Hanya Boleh Berisi Angka");
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        idEdit = string.Empty;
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
                ShowData();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows == null)
            {
                return;
            }
            else
            {
                idEdit = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                tEmID.Text = idEdit;
                tNama.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                namaEdit = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                tEmail.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                tHp.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                cPosisi.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Data " + namaEdit + " ? " , "konfirmasi" , 
                    MessageBoxButtons.YesNo , MessageBoxIcon.Question);

                if(result == DialogResult.Yes)
                {
                    Connection.Close();
                    Connection.Open();

                    string sql = "DELETE FROM MsEmployee WHERE EmployeeID = @a";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", idEdit);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Data Telah Dihapus");

                    idEdit = string.Empty;
                }
                else
                {
                    idEdit = string.Empty;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Connection.Close();
                ShowData();
                ClearTb();
            }
        }

        private void ClearTb()
        {
            tNama.Text = string.Empty;
            tEmail.Text = string.Empty;
            tHp.Text = string.Empty;
            cPosisi.Text = string.Empty;
        }
    }
}
