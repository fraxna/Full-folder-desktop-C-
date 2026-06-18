using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resto
{
    public partial class FrmViewOrder : Form
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public FrmViewOrder()
        {
            InitializeComponent();
        }

        private void FrmViewOrder_Load(object sender, EventArgs e)
        {
            ShowCB();
            comboBox1.Text = "Pilih";
        }

        private void ShowCB()
        {

            comboBox1.DataSource = null;
            comboBox1.Items.Clear();

            string sql = "SELECT OrderID FROM HeaderOrder";
            command = new SqlCommand(sql, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            comboBox1.DisplayMember = "OrderID";
            comboBox1.ValueMember = "OrderID";
            comboBox1.DataSource = tabel;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sql = "SELECT dO.DetailID, dO.OrderID, dO.MenuID, m.Name, dO.Qty, dO.Price, dO.Status " +
                "FROM DetailOrder AS dO " +
                "JOIN MsMenu AS m ON dO.MenuID = m.MenuID " +
                "JOIN HeaderOrder AS hO ON dO.OrderID = hO.OrderID " +
                "WHERE hO.OrderID LIKE @a";
            command = new SqlCommand(sql, Connection);
            command.Parameters.AddWithValue("@a", comboBox1.Text);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            dataGridView1.DataSource = tabel;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Visible = false;
            dataGridView1.Columns[2].Visible = false;
            dataGridView1.Columns[3].HeaderText = "Menu";
            dataGridView1.Columns[4].HeaderText = "Qty";
            dataGridView1.Columns[5].Visible = false;
            dataGridView1.Columns[6].HeaderText = "Status";
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_CurrentCellChanged(object sender, EventArgs e)
        {

        }
    }
}
