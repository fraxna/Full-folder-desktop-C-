using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace desainperpus_RestuGalih
{
    public partial class mastersiswa : UserControl
    {


        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command,command1;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int id_siswa;
        public int id_user;
        public mastersiswa()
        {
            InitializeComponent();
            kelas.Text = "Pilih--";
            ShowData();
        }
        public void ShowData()
        {
            try
            {
                string sql = "SELECT siswa.id_siswa, siswa.id_user, siswa.nis, [TB_User].nama, siswa.kelas, " +
                             "siswa.alamat, [TB_User].no_telp, [TB_User].email, [TB_User].username, [TB_User].password " +
                             "FROM siswa INNER JOIN [TB_User] ON siswa.id_user = [TB_User].id_user";

                command = new SqlCommand(sql, Connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();

                Connection.Open();
                adapter.Fill(tabel);
                Connection.Close();

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[2].HeaderText = "NIS";
                dataGridView1.Columns[3].HeaderText = "Nama";
                dataGridView1.Columns[4].HeaderText = "Kelas";
                dataGridView1.Columns[5].HeaderText = "Alamat";
                dataGridView1.Columns[6].HeaderText = "No Telp";
                dataGridView1.Columns[7].HeaderText = "Email";
                dataGridView1.Columns[8].HeaderText = "Username";
                dataGridView1.Columns[9].HeaderText = "Password";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at: " + ex.Message);

            }

        }
        public void insertData()
        {
            if (!string.IsNullOrEmpty(nis.Text) && !string.IsNullOrEmpty(nama.Text))
            {
                try
                {
                    if (Connection.State == ConnectionState.Closed)
                        Connection.Open();

                    string sql = "INSERT INTO [TB_User] (nama, role, email, no_telp, username, password) " +
                                 "VALUES (@nama, @role, @email, @no_telp, @username, @password); ";

                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@nama", nama.Text);
                    command.Parameters.AddWithValue("@role", "siswa");
                    command.Parameters.AddWithValue("@email", email.Text);
                    command.Parameters.AddWithValue("@no_telp", notelp.Text);
                    command.Parameters.AddWithValue("@username", username.Text);
                    command.Parameters.AddWithValue("@password", password.Text);

                    command.ExecuteNonQuery();

                    sql = "SELECT id_user FROM [TB_User] WHERE username=@username AND password=@password";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@username", username.Text);
                    command.Parameters.AddWithValue("@password", password.Text);

                    reader = command.ExecuteReader();
                    reader.Read();
                    int a = reader.GetInt32(0);
                    reader.Close();

                    sql = "INSERT INTO siswa (id_user, nis, kelas, alamat) " +
                          "VALUES (@id_user, @nis, @kelas, @alamat); ";

                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@id_user", a);
                    command.Parameters.AddWithValue("@nis", nis.Text);
                    command.Parameters.AddWithValue("@kelas", kelas.SelectedItem);
                    command.Parameters.AddWithValue("@alamat", alamat.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Succesfully inserted", "information", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error at: " + ex.Message);
                }
                finally
                {
                    Connection.Close();
                    ShowData();
                }
            }
            else
            {
                MessageBox.Show("Please fill in all data before insert");
            }
        }



        public void Clear()
        {
            nis.Text = "";
            nama.Text = "";
            kelas.Text = "";
            alamat.Text = "";
            notelp.Text = "";
            email.Text = "";
            username.Text = "";
            password.Text = "";
        }

        public void editData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                if (!string.IsNullOrEmpty(nis.Text) && !string.IsNullOrEmpty(nama.Text))
                {
                    try
                    {
                        Connection.Close();
                        Connection.Open();
                        string sql = "UPDATE [TB_User] SET nama = @nama, email = @email, no_telp = @no_telp, " +
                                     "username = @username, password = @password WHERE id_user = @id_user; ";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@nama", nama.Text);
                        command.Parameters.AddWithValue("@email", email.Text);
                        command.Parameters.AddWithValue("@no_telp", notelp.Text);
                        command.Parameters.AddWithValue("@username", username.Text);
                        command.Parameters.AddWithValue("@password", password.Text);
                        command.Parameters.AddWithValue("@id_user", id_user);
                        command.ExecuteNonQuery();
                        sql = "UPDATE siswa SET nis = @nis, kelas = @kelas, alamat = @alamat " +
                              "WHERE id_siswa = @id_siswa; ";
                        command = new SqlCommand(sql, Connection);
                        command.Parameters.AddWithValue("@nis", nis.Text);
                        command.Parameters.AddWithValue("@kelas", kelas.SelectedItem);
                        command.Parameters.AddWithValue("@alamat", alamat.Text);
                        command.Parameters.AddWithValue("@id_siswa", id_siswa);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Succesfully updated", "information", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error at: " + ex);
                    }
                    finally
                    {
                        Connection.Close();
                        ShowData();
                    }
                }
                else
                {
                    MessageBox.Show("Please fill in all data!");
                }
            }
            else
            {
                MessageBox.Show("Please select the data!", "eror", MessageBoxButtons.OK,
                       MessageBoxIcon.Error);
            }
            }

        public void deleteData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                if (!string.IsNullOrEmpty(nis.Text) && !string.IsNullOrEmpty(nama.Text)
                    && !string.IsNullOrEmpty(kelas.Text) && kelas.Text != "Pilih--"
                    && !string.IsNullOrEmpty(alamat.Text) && !string.IsNullOrEmpty(notelp.Text)
                    && !string.IsNullOrEmpty(username.Text) && !string.IsNullOrEmpty(password.Text))
                {
                    DialogResult result = MessageBox.Show("Are you sure to delete", "Confirmation",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            Connection.Open();

                            string getPinjam = "SELECT id_peminjaman FROM peminjaman WHERE id_user = @id";
                            SqlCommand cmdGet = new SqlCommand(getPinjam, Connection);
                            cmdGet.Parameters.AddWithValue("@id", id_user);

                            List<int> listPinjam = new List<int>();
                            SqlDataReader rd = cmdGet.ExecuteReader();

                            while (rd.Read())
                            {
                                listPinjam.Add(rd.GetInt32(0));
                            }
                            rd.Close();

                            foreach (int idPinjam in listPinjam)
                            {
                                string delDetail = "DELETE FROM peminjaman_buku WHERE id_peminjaman = @p";
                                SqlCommand cmdDetail = new SqlCommand(delDetail, Connection);
                                cmdDetail.Parameters.AddWithValue("@p", idPinjam);
                                cmdDetail.ExecuteNonQuery();

                                string delKembali = "DELETE FROM pengembalian WHERE id_peminjaman = @p";
                                SqlCommand cmdKembali = new SqlCommand(delKembali, Connection);
                                cmdKembali.Parameters.AddWithValue("@p", idPinjam);
                                cmdKembali.ExecuteNonQuery();

                                string delPinjam = "DELETE FROM peminjaman WHERE id_peminjaman = @p";
                                SqlCommand cmdPinjam = new SqlCommand(delPinjam, Connection);
                                cmdPinjam.Parameters.AddWithValue("@p", idPinjam);
                                cmdPinjam.ExecuteNonQuery();
                            }


                            string delSiswa = "DELETE FROM siswa WHERE id_siswa = @s";
                            SqlCommand cmdSiswa = new SqlCommand(delSiswa, Connection);
                            cmdSiswa.Parameters.AddWithValue("@s", id_siswa);
                            cmdSiswa.ExecuteNonQuery();

                            string delUser = "DELETE FROM TB_User WHERE id_user = @u";
                            SqlCommand cmdUser = new SqlCommand(delUser, Connection);
                            cmdUser.Parameters.AddWithValue("@u", id_user);
                            cmdUser.ExecuteNonQuery();


                            MessageBox.Show("Succesfully deleted", "information", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            Clear();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        finally
                        {
                            Connection.Close();
                            ShowData();
                        }
                }
            }
                else
                {
                    MessageBox.Show("Please fill all data");
                }
            }
            else
            {
                MessageBox.Show("Please select the data!","Eror",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.CurrentRow.Selected = true;

            id_siswa = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            id_user = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);

            nis.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            nama.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            kelas.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            alamat.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            notelp.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            email.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            username.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            password.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();
        }

        public void searchData()
        {
            if (!string.IsNullOrEmpty(search.Text))
            {
                try
                {
                    string sql = "SELECT * FROM siswa INNER JOIN [TB_User] ON siswa.id_user = [TB_User].id_user " +
                                 "WHERE siswa.nis LIKE @search OR [TB_User].nama LIKE @search OR siswa.kelas LIKE @search " +
                                 "OR siswa.alamat LIKE @search OR [TB_User].no_telp LIKE @search OR [TB_User].email LIKE @search " +
                                 "OR [TB_User].username LIKE @search";

                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@search", "%" + search.Text + "%");
                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    adapter.Fill(tabel);

                    dataGridView1.DataSource = tabel;
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].HeaderText = "NIS";
                    dataGridView1.Columns[3].HeaderText = "Nama";
                    dataGridView1.Columns[4].HeaderText = "Kelas";
                    dataGridView1.Columns[5].HeaderText = "Alamat";
                    dataGridView1.Columns[6].HeaderText = "No Telp";
                    dataGridView1.Columns[7].HeaderText = "Email";
                    dataGridView1.Columns[8].HeaderText = "Username";
                    dataGridView1.Columns[9].HeaderText = "Password";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error at: " + ex.Message);
                }
            }
            else
            {
                ShowData();
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            insertData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            editData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            deleteData();
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            searchData();
        }

        private void mastersiswa_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
