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
using System.Windows.Forms.DataVisualization.Charting;

namespace desainperpus_RestuGalih
{
    public partial class dashboard : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public dashboard()
        {
            InitializeComponent();
        }

        public void refreshkocak()
        {
            String siswa = "SELECT COUNT(id_siswa) FROM siswa";
            command = new SqlCommand(siswa, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            label1.Text = tabel.Rows[0][0].ToString();


            String buku = "SELECT COUNT(id_buku) FROM buku";
            command = new SqlCommand(buku, Connection);
            adapter = new SqlDataAdapter(command);
            tabel = new DataTable();

            Connection.Open();
            adapter.Fill(tabel);
            Connection.Close();

            label2.Text = tabel.Rows[0][0].ToString();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {
            refreshkocak();
            TampilkanGrafik();
        }

        public void TampilkanGrafik()
        {
            try
            {
                chartPeminjaman.Series.Clear();

                Connection.Open();

                string sql = @"
            SELECT 
                CONVERT(date, tgl_pinjam) AS Tanggal, 
                COUNT(*) AS Jumlah
            FROM peminjaman
            GROUP BY CONVERT(date, tgl_pinjam)
            ORDER BY CONVERT(date, tgl_pinjam);
        ";

                SqlCommand cmd = new SqlCommand(sql, Connection);
                SqlDataReader reader = cmd.ExecuteReader();

                Series series = new Series();
                series.ChartType = SeriesChartType.Line;
                series.Color = Color.DeepSkyBlue;
                series.BorderWidth = 1;
                series.MarkerStyle = MarkerStyle.Circle;
                series.MarkerSize = 10;
                series.MarkerColor = Color.DarkBlue;
                series.IsVisibleInLegend = false;

                while (reader.Read())
                {
                    DateTime tanggal = Convert.ToDateTime(reader["Tanggal"]);
                    int jumlah = Convert.ToInt32(reader["Jumlah"]);
                    series.Points.AddXY(tanggal.ToString("dd MMM"), jumlah);
                }

                reader.Close();
                Connection.Close();

                chartPeminjaman.Series.Add(series);

                ChartArea area = chartPeminjaman.ChartAreas[0];
                area.AxisX.Title = "Tanggal";
                area.AxisY.Title = "Jumlah Peminjaman";
                area.AxisX.Interval = 1;
                area.AxisX.MajorGrid.LineColor = Color.LightGray;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                area.BackColor = Color.WhiteSmoke;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                    Connection.Close();
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
