namespace Resto
{
    partial class ucTopUp
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.tBayar = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.tMode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbTipe = new System.Windows.Forms.ComboBox();
            this.lTipe = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tKembali = new System.Windows.Forms.TextBox();
            this.cbPoin = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lPoin = new System.Windows.Forms.Label();
            this.tTotal = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tSearch = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.tBayar);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.tMode);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cbTipe);
            this.panel1.Controls.Add(this.lTipe);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.tKembali);
            this.panel1.Controls.Add(this.cbPoin);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lPoin);
            this.panel1.Controls.Add(this.tTotal);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.tID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.tSearch);
            this.panel1.Location = new System.Drawing.Point(19, 315);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(871, 264);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Noto Sans JP Black", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.button2.Location = new System.Drawing.Point(97, 211);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(685, 45);
            this.button2.TabIndex = 18;
            this.button2.Text = "Save";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Snow;
            this.label6.Location = new System.Drawing.Point(438, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 21);
            this.label6.TabIndex = 17;
            this.label6.Text = "Pembayaran";
            // 
            // tBayar
            // 
            this.tBayar.Font = new System.Drawing.Font("Noto Sans JP", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBayar.Location = new System.Drawing.Point(596, 131);
            this.tBayar.Multiline = true;
            this.tBayar.Name = "tBayar";
            this.tBayar.Size = new System.Drawing.Size(248, 28);
            this.tBayar.TabIndex = 16;
            this.tBayar.TextChanged += new System.EventHandler(this.tBayar_TextChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.button1.Location = new System.Drawing.Point(97, 80);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(248, 34);
            this.button1.TabIndex = 15;
            this.button1.Text = "Ganti Mode";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tMode
            // 
            this.tMode.Enabled = false;
            this.tMode.Font = new System.Drawing.Font("Noto Sans JP", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tMode.Location = new System.Drawing.Point(97, 46);
            this.tMode.Multiline = true;
            this.tMode.Name = "tMode";
            this.tMode.ReadOnly = true;
            this.tMode.Size = new System.Drawing.Size(248, 28);
            this.tMode.TabIndex = 14;
            this.tMode.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Snow;
            this.label3.Location = new System.Drawing.Point(14, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 21);
            this.label3.TabIndex = 13;
            this.label3.Text = "Mode";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // cbTipe
            // 
            this.cbTipe.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTipe.FormattingEnabled = true;
            this.cbTipe.Items.AddRange(new object[] {
            "Bulanan",
            "Semesteran",
            "Tahunan"});
            this.cbTipe.Location = new System.Drawing.Point(172, 164);
            this.cbTipe.Name = "cbTipe";
            this.cbTipe.Size = new System.Drawing.Size(248, 29);
            this.cbTipe.TabIndex = 12;
            this.cbTipe.SelectedIndexChanged += new System.EventHandler(this.cbTipe_SelectedIndexChanged);
            // 
            // lTipe
            // 
            this.lTipe.AutoSize = true;
            this.lTipe.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTipe.ForeColor = System.Drawing.Color.Snow;
            this.lTipe.Location = new System.Drawing.Point(14, 168);
            this.lTipe.Name = "lTipe";
            this.lTipe.Size = new System.Drawing.Size(130, 21);
            this.lTipe.TabIndex = 11;
            this.lTipe.Text = "Tipe Langganan";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Snow;
            this.label5.Location = new System.Drawing.Point(438, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 21);
            this.label5.TabIndex = 10;
            this.label5.Text = "Kembalian";
            // 
            // tKembali
            // 
            this.tKembali.Enabled = false;
            this.tKembali.Font = new System.Drawing.Font("Noto Sans JP", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tKembali.Location = new System.Drawing.Point(596, 165);
            this.tKembali.Multiline = true;
            this.tKembali.Name = "tKembali";
            this.tKembali.ReadOnly = true;
            this.tKembali.Size = new System.Drawing.Size(248, 28);
            this.tKembali.TabIndex = 9;
            // 
            // cbPoin
            // 
            this.cbPoin.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPoin.FormattingEnabled = true;
            this.cbPoin.Items.AddRange(new object[] {
            "20000",
            "50000",
            "100000",
            "200000",
            "500000",
            "1000000"});
            this.cbPoin.Location = new System.Drawing.Point(172, 164);
            this.cbPoin.Name = "cbPoin";
            this.cbPoin.Size = new System.Drawing.Size(248, 29);
            this.cbPoin.TabIndex = 8;
            this.cbPoin.SelectedIndexChanged += new System.EventHandler(this.cbPoin_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Snow;
            this.label4.Location = new System.Drawing.Point(438, 102);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 21);
            this.label4.TabIndex = 7;
            this.label4.Text = "Total";
            // 
            // lPoin
            // 
            this.lPoin.AutoSize = true;
            this.lPoin.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lPoin.ForeColor = System.Drawing.Color.Snow;
            this.lPoin.Location = new System.Drawing.Point(14, 168);
            this.lPoin.Name = "lPoin";
            this.lPoin.Size = new System.Drawing.Size(44, 21);
            this.lPoin.TabIndex = 5;
            this.lPoin.Text = "Poin";
            // 
            // tTotal
            // 
            this.tTotal.Enabled = false;
            this.tTotal.Font = new System.Drawing.Font("Noto Sans JP", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tTotal.Location = new System.Drawing.Point(596, 98);
            this.tTotal.Multiline = true;
            this.tTotal.Name = "tTotal";
            this.tTotal.ReadOnly = true;
            this.tTotal.Size = new System.Drawing.Size(248, 28);
            this.tTotal.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Snow;
            this.label2.Location = new System.Drawing.Point(14, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 21);
            this.label2.TabIndex = 3;
            this.label2.Text = "ID Langganan";
            // 
            // tID
            // 
            this.tID.Enabled = false;
            this.tID.Font = new System.Drawing.Font("Noto Sans JP", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tID.Location = new System.Drawing.Point(172, 130);
            this.tID.Multiline = true;
            this.tID.Name = "tID";
            this.tID.ReadOnly = true;
            this.tID.Size = new System.Drawing.Size(248, 28);
            this.tID.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Sans JP", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(451, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tSearch
            // 
            this.tSearch.Font = new System.Drawing.Font("Noto Sans JP", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSearch.Location = new System.Drawing.Point(534, 49);
            this.tSearch.Multiline = true;
            this.tSearch.Name = "tSearch";
            this.tSearch.Size = new System.Drawing.Size(248, 28);
            this.tSearch.TabIndex = 0;
            this.tSearch.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(19, 41);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(871, 268);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ucTopUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "ucTopUp";
            this.Size = new System.Drawing.Size(913, 616);
            this.Load += new System.EventHandler(this.ucTopUp_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lPoin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tSearch;
        private System.Windows.Forms.ComboBox cbPoin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tTotal;
        private System.Windows.Forms.ComboBox cbTipe;
        private System.Windows.Forms.Label lTipe;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tKembali;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tMode;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tBayar;
        private System.Windows.Forms.Button button2;
    }
}
