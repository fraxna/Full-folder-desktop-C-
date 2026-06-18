namespace Resto_Part_2
{
    partial class Form1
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
            this.pLogin = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.tPassword = new System.Windows.Forms.TextBox();
            this.tEmail = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tCC = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.pCC = new System.Windows.Forms.PictureBox();
            this.button4 = new System.Windows.Forms.Button();
            this.pChapca = new System.Windows.Forms.Panel();
            this.pLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pCC)).BeginInit();
            this.pChapca.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Sans JP Black", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(100, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "FORM LOGIN";
            // 
            // pLogin
            // 
            this.pLogin.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.pLogin.Controls.Add(this.button1);
            this.pLogin.Controls.Add(this.tPassword);
            this.pLogin.Controls.Add(this.tEmail);
            this.pLogin.Controls.Add(this.label3);
            this.pLogin.Controls.Add(this.label2);
            this.pLogin.Controls.Add(this.label1);
            this.pLogin.Location = new System.Drawing.Point(318, 118);
            this.pLogin.Name = "pLogin";
            this.pLogin.Size = new System.Drawing.Size(452, 482);
            this.pLogin.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Noto Sans JP Black", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.button1.Location = new System.Drawing.Point(34, 377);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(388, 66);
            this.button1.TabIndex = 5;
            this.button1.Text = "Login";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tPassword
            // 
            this.tPassword.Font = new System.Drawing.Font("Noto Sans JP Black", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tPassword.Location = new System.Drawing.Point(56, 283);
            this.tPassword.Name = "tPassword";
            this.tPassword.Size = new System.Drawing.Size(344, 44);
            this.tPassword.TabIndex = 4;
            this.tPassword.UseSystemPasswordChar = true;
            // 
            // tEmail
            // 
            this.tEmail.Font = new System.Drawing.Font("Noto Sans JP Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tEmail.Location = new System.Drawing.Point(56, 180);
            this.tEmail.Multiline = true;
            this.tEmail.Name = "tEmail";
            this.tEmail.Size = new System.Drawing.Size(344, 44);
            this.tEmail.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Sans JP Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(29, 242);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Sans JP Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(29, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Email";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Sans JP Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(41, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(217, 102);
            this.label6.TabIndex = 0;
            this.label6.Text = "Mohon Isi Chapca\r\nUntuk\r\nKonfirmasi Login";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Sans JP Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(29, 335);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 29);
            this.label4.TabIndex = 2;
            this.label4.Text = "Chapca";
            // 
            // tCC
            // 
            this.tCC.Font = new System.Drawing.Font("Noto Sans JP Black", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tCC.Location = new System.Drawing.Point(47, 368);
            this.tCC.Name = "tCC";
            this.tCC.Size = new System.Drawing.Size(406, 44);
            this.tCC.TabIndex = 4;
            this.tCC.UseSystemPasswordChar = true;
            this.tCC.TextChanged += new System.EventHandler(this.tCC_TextChanged);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Noto Sans JP Black", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.button2.Location = new System.Drawing.Point(34, 443);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(433, 66);
            this.button2.TabIndex = 5;
            this.button2.Text = "Konfirmasi";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Noto Sans JP Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.button3.Location = new System.Drawing.Point(312, 78);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(141, 64);
            this.button3.TabIndex = 6;
            this.button3.Text = "Reset\r\nChapca";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // pCC
            // 
            this.pCC.BackColor = System.Drawing.Color.Snow;
            this.pCC.Location = new System.Drawing.Point(34, 162);
            this.pCC.Name = "pCC";
            this.pCC.Size = new System.Drawing.Size(433, 155);
            this.pCC.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pCC.TabIndex = 7;
            this.pCC.TabStop = false;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Noto Sans JP Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.button4.Location = new System.Drawing.Point(312, 32);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(141, 40);
            this.button4.TabIndex = 8;
            this.button4.Text = "Kembali";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // pChapca
            // 
            this.pChapca.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.pChapca.Controls.Add(this.button4);
            this.pChapca.Controls.Add(this.pCC);
            this.pChapca.Controls.Add(this.button3);
            this.pChapca.Controls.Add(this.button2);
            this.pChapca.Controls.Add(this.tCC);
            this.pChapca.Controls.Add(this.label4);
            this.pChapca.Controls.Add(this.label6);
            this.pChapca.Location = new System.Drawing.Point(285, 43);
            this.pChapca.Name = "pChapca";
            this.pChapca.Size = new System.Drawing.Size(503, 557);
            this.pChapca.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1062, 673);
            this.Controls.Add(this.pChapca);
            this.Controls.Add(this.pLogin);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pLogin.ResumeLayout(false);
            this.pLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pCC)).EndInit();
            this.pChapca.ResumeLayout(false);
            this.pChapca.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pLogin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tEmail;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tPassword;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tCC;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.PictureBox pCC;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel pChapca;
    }
}

