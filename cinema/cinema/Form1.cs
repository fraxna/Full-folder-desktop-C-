using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cinema
{
    public partial class Form1 : Form
    {

        CinemaFlixEntities db = new CinemaFlixEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            genresDataGridView.DataSource = db.Genres.ToList();
            bindingSource1.AddNew();
        }

        private void genresDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (genresDataGridView.Rows[e.RowIndex].DataBoundItem is Genres g)
            {
                if (e.ColumnIndex == EditKolom.Index) e.Value = "Edit";
                if (e.ColumnIndex == Delete.Index) e.Value = "Delete";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(bindingSource1.Current is Genres g)
            {
                db.Genres.AddOrUpdate(g);
                db.SaveChanges();
                OnLoad(EventArgs.Empty);
            }
        }

        private void genresDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (genresDataGridView.Rows[e.RowIndex].DataBoundItem is Genres g)
            {
                if (e.ColumnIndex == EditKolom.Index)
                {
                    var pilihData = db.Genres.AsNoTracking().FirstOrDefault(x => x.GenreID == g.GenreID);
                    bindingSource1.DataSource = pilihData;
                }
                if (e.ColumnIndex == Delete.Index)
                {
                    var pesan = MessageBox.Show("Yakin menghapus data ini ?", "Konfirmasi", MessageBoxButtons.YesNo);
                    if(pesan == DialogResult.Yes)
                    {
                        var pilihData = db.Genres.Find(g.GenreID);
                        db.Genres.Remove(pilihData);
                        db.SaveChanges();
                        OnLoad(EventArgs.Empty);
                    }
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            genresDataGridView.DataSource = db.Genres.Where(x => x.GenreName.Contains(textBox1.Text)).ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bindingSource1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }
    }
}
