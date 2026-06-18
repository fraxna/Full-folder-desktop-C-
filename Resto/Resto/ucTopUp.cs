using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class ucTopUp : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string IDmember = "";
        public string tipe = "";
        public bool topup = false;
        public int Total = 0;
        public int Poin = 0;
        public int bayar = 0;
        public DateTime expired;
        public DateTime exp;

        public ucTopUp()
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
            dataGridView1.Columns[0].HeaderText = "ID Langganan";
            dataGridView1.Columns[1].HeaderText = "Nama Member";
            dataGridView1.Columns[2].Visible = false;
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].HeaderText = "Tanggal Gabung";
            dataGridView1.Columns[5].HeaderText = "Tanggal Expired";
            dataGridView1.Columns[6].Visible = false;
            dataGridView1.Columns[7].HeaderText = "Poin";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM MsMember WHERE MemberID LIKE @a OR Name LIKE @b";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", "%" + tSearch.Text + "%");
            command.Parameters.AddWithValue("@b", "%" + tSearch.Text + "%");
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Close();
            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].HeaderText = "ID Langganan";
            dataGridView1.Columns[1].HeaderText = "Nama Member";
            dataGridView1.Columns[2].Visible = false;
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].HeaderText = "Tanggal Gabung";
            dataGridView1.Columns[5].HeaderText = "Tanggal Expired";
            dataGridView1.Columns[6].Visible = false;
            dataGridView1.Columns[7].HeaderText = "Poin";
            dataGridView1.Columns[8].HeaderText = "Tipe Member";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            topup = !topup;
            tMode.Text = topup ? "Top-Up" : "Perpanjangan";

            lPoin.Visible = topup;
            cbPoin.Visible = topup;

            lTipe.Visible = !topup;
            cbTipe.Visible = !topup;

            cek();
        }

        private void ucTopUp_Load(object sender, EventArgs e)
        {
            tMode.Text = "Top-Up";
            lPoin.Visible = true;
            cbPoin.Visible = true;
            lTipe.Visible = false;
            cbTipe.Visible = false;
            topup = true;
        }

        private void cbPoin_SelectedIndexChanged(object sender, EventArgs e)
        {
            cek();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                IDmember = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                expired = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[5].Value);
                tID.Text = IDmember;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tBayar_TextChanged(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(tBayar.Text))
            {
                bayar = Convert.ToInt32(tBayar.Text);
                int kembali = bayar - Total;
                tKembali.Text = kembali.ToString("C", CultureInfo.CreateSpecificCulture("id-ID"));
            }
            else
            {
                tKembali.Text = "";
            }
        }

        private void cek()
        {
            tBayar.Text = "";

            if (topup)
            {
                if (cbPoin.SelectedItem != null && int.TryParse(cbPoin.SelectedItem.ToString(), out int poin))
                {
                    Total = poin + 4000;
                    tTotal.Text = Total.ToString("C", CultureInfo.CreateSpecificCulture("id-ID"));
                }
                else
                {
                    tTotal.Text = "";
                }
            }
            else
            {
                switch (cbTipe.Text)
                {
                    case "Bulanan": Total = 10000; exp = expired.AddMonths(1); break;
                    case "Semesteran": Total = 25000; exp = expired.AddMonths(6); break;
                    case "Tahunan": Total = 45000; exp = expired.AddMonths(12); break;
                    default: tTotal.Text = ""; return;
                }
                tTotal.Text = Total.ToString("C", CultureInfo.CreateSpecificCulture("id-ID"));
            }
        }


        private void cbTipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            cek();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Connection.Close();
                Connection.Open();
                if (!string.IsNullOrEmpty(tTotal.Text) && !string.IsNullOrEmpty(tID.Text) && !string.IsNullOrEmpty(tBayar.Text))
                {
                    if (int.TryParse(tBayar.Text, out int a))
                    {
                        if (a >= Total)
                        {
                            if (topup)
                            {
                                string Poin = "INSERT INTO TopUp (MemberID, Poin, TanggalTopUp, TipePembayaran, Total) " +
                                    "VALUES (@a, @b, @c, @d, @e)";
                                command = new SqlCommand(Poin, Connection);
                                command.Parameters.AddWithValue("@a", tID.Text);
                                command.Parameters.AddWithValue("@b", cbPoin.SelectedItem.ToString());
                                command.Parameters.AddWithValue("@c", DateTime.Now);
                                command.Parameters.AddWithValue("@d", "Tunai");
                                command.Parameters.AddWithValue("@e", Total);
                                command.ExecuteNonQuery();

                                Poin = "SELECT Poin FROM MsMember WHERE MemberID = @f";
                                command = new SqlCommand(Poin, Connection);
                                command.Parameters.AddWithValue("@f", tID.Text);
                                reader = command.ExecuteReader();
                                reader.Read();
                                int currentPoin = reader.GetInt32(0);
                                reader.Close();

                                int t = Convert.ToInt32(cbPoin.Text);

                                Poin = "UPDATE MsMember SET Poin = @g WHERE MemberID = @h";
                                command = new SqlCommand(Poin, Connection);
                                command.Parameters.AddWithValue("@g", currentPoin + t);
                                command.Parameters.AddWithValue("@h", tID.Text);
                                command.ExecuteNonQuery();

                                clear();
                            }
                            else
                            {
                                string perpanjangan = "INSERT INTO Perpanjangan (MemberID, TipeLangganan, TanggalPerpanjangan, TipePembayaran, Total) " +
                                    "VALUES (@a, @b, @c, @d, @e)";
                                command = new SqlCommand(perpanjangan, Connection);
                                command.Parameters.AddWithValue("@a", tID.Text);
                                command.Parameters.AddWithValue("@b", cbTipe.SelectedItem.ToString());
                                command.Parameters.AddWithValue("@c", DateTime.Now);
                                command.Parameters.AddWithValue("@d", "Tunai");
                                command.Parameters.AddWithValue("@e", Total);
                                command.ExecuteNonQuery();

                                perpanjangan = "UPDATE MsMember SET Exp = @a, Tenggang = @b WHERE MemberID = @c";
                                command = new SqlCommand(perpanjangan, Connection);
                                command.Parameters.AddWithValue("@a", exp);
                                command.Parameters.AddWithValue("@b", exp.AddMonths(1));
                                command.Parameters.AddWithValue("@c", tID.Text);
                                command.ExecuteNonQuery();

                                clear();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Total Pembayaran Tidak Valid");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Total Pembayaran Tidak Valid");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Data Tidak Boleh Kosong");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
                showdata();
            }
        }

        private void clear()
        {
            tID.Text = string.Empty;
            tBayar.Text = string.Empty;
            tKembali.Text = string.Empty;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
