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

namespace Resto
{
    public partial class ucREport : UserControl
    {
        public SqlConnection Connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;

        public ucREport()
        {
            InitializeComponent();
        }

        private void ucREport_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cF.Text) && !string.IsNullOrEmpty(cT.Text))
            {
                try
                {
                    Connection.Close();
                    Connection.Open();

                    int bulanAw = int.Parse(cF.Text.Substring(0, cF.Text.IndexOf('-')).Trim());
                    int bulanAk = int.Parse(cT.Text.Substring(0, cT.Text.IndexOf('-')).Trim());

                    string sql = "SELECT " +
                        "MONTH([Date]) AS Bulan, " +
                        "DATENAME(MONTH, [Date]) AS NamaBulan, " +
                        "COUNT(*) AS Report " +
                        "FROM HeaderOrder " +
                        "WHERE YEAR([Date]) = @a " +
                        "AND MONTH([Date]) BETWEEN " +
                        "@b AND @c " +
                        "GROUP BY MONTH([Date]), " +
                        "DATENAME (MONTH, [Date]) " +
                        "ORDER BY MONTH([Date])";
                    command = new SqlCommand(sql, Connection);
                    command.Parameters.AddWithValue("@a", DateTime.Now.Year);
                    command.Parameters.AddWithValue("@b", bulanAw);
                    command.Parameters.AddWithValue("@c", bulanAk);
                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();

                    adapter.Fill(tabel);

                    dataGridView1.Rows.Clear();
                    if (tabel.Rows.Count > 0)
                    {
                        chart1.Series.Clear();
                        Series series = chart1.Series.Add("Report");
                        series.ChartType = SeriesChartType.Column;

                        foreach (DataRow row in tabel.Rows)
                        {
                            dataGridView1.Rows.Add(row["NamaBulan"], row["Report"]);
                            series.Points.AddXY(row["NamaBulan"], row["Report"]);
                        };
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
                }
            }
            else
            {
                MessageBox.Show("Mohon Isi Seluruh Data Yang Di Butuhkan");
                return;
            }
        }
    }
}
