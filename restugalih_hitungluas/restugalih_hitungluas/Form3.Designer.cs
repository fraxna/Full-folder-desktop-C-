namespace restugalih_hitungluas
{
    partial class Form3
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tPanjang = new System.Windows.Forms.TextBox();
            this.tLebar = new System.Windows.Forms.TextBox();
            this.bHitung = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.labelHasil = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(73, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(657, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "HITUNG LUAS PERSEGI PANJANG";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(188, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Panjang";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(188, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Lebar";
            // 
            // tPanjang
            // 
            this.tPanjang.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tPanjang.Location = new System.Drawing.Point(361, 152);
            this.tPanjang.Name = "tPanjang";
            this.tPanjang.Size = new System.Drawing.Size(211, 22);
            this.tPanjang.TabIndex = 3;
            // 
            // tLebar
            // 
            this.tLebar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tLebar.Location = new System.Drawing.Point(361, 184);
            this.tLebar.Name = "tLebar";
            this.tLebar.Size = new System.Drawing.Size(211, 22);
            this.tLebar.TabIndex = 4;
            // 
            // bHitung
            // 
            this.bHitung.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.bHitung.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bHitung.Location = new System.Drawing.Point(325, 247);
            this.bHitung.Name = "bHitung";
            this.bHitung.Size = new System.Drawing.Size(102, 31);
            this.bHitung.TabIndex = 5;
            this.bHitung.Text = "Hitung";
            this.bHitung.UseVisualStyleBackColor = true;
            this.bHitung.Click += new System.EventHandler(this.bHitung_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(203, 327);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(224, 22);
            this.label4.TabIndex = 6;
            this.label4.Text = "Luas Persegi Panjang =";
            // 
            // labelHasil
            // 
            this.labelHasil.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelHasil.AutoSize = true;
            this.labelHasil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHasil.Location = new System.Drawing.Point(451, 327);
            this.labelHasil.Name = "labelHasil";
            this.labelHasil.Size = new System.Drawing.Size(0, 25);
            this.labelHasil.TabIndex = 7;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelHasil);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.bHitung);
            this.Controls.Add(this.tLebar);
            this.Controls.Add(this.tPanjang);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.Text = "HItung Luas Persegi Panjang";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tPanjang;
        private System.Windows.Forms.TextBox tLebar;
        private System.Windows.Forms.Button bHitung;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelHasil;
    }
}