namespace Resto_Part_2
{
    partial class Form_Admin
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lNama = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ucManageEmployee1 = new Resto_Part_2.ucManageEmployee();
            this.ucManageMenu1 = new Resto_Part_2.ucManageMenu();
            this.ucMenageMember1 = new Resto_Part_2.ucMenageMember();
            this.button3 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(228, 673);
            this.panel1.TabIndex = 0;
            // 
            // button2
            // 
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Noto Sans JP Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Snow;
            this.button2.Location = new System.Drawing.Point(0, 215);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(228, 66);
            this.button2.TabIndex = 2;
            this.button2.Text = "Menage Menu";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Noto Sans JP Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Snow;
            this.button1.Location = new System.Drawing.Point(0, 129);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(228, 66);
            this.button1.TabIndex = 1;
            this.button1.Text = "Manage Employee";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Sans JP Black", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "Form Admin";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.panel2.Controls.Add(this.lNama);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(228, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(834, 76);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lNama
            // 
            this.lNama.AutoSize = true;
            this.lNama.Font = new System.Drawing.Font("Noto Sans JP Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lNama.ForeColor = System.Drawing.Color.Snow;
            this.lNama.Location = new System.Drawing.Point(151, 24);
            this.lNama.Name = "lNama";
            this.lNama.Size = new System.Drawing.Size(0, 34);
            this.lNama.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Sans JP Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Snow;
            this.label2.Location = new System.Drawing.Point(16, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 34);
            this.label2.TabIndex = 1;
            this.label2.Text = "Welcome, ";
            // 
            // ucManageEmployee1
            // 
            this.ucManageEmployee1.BackColor = System.Drawing.Color.Snow;
            this.ucManageEmployee1.Location = new System.Drawing.Point(228, 74);
            this.ucManageEmployee1.Name = "ucManageEmployee1";
            this.ucManageEmployee1.Size = new System.Drawing.Size(834, 600);
            this.ucManageEmployee1.TabIndex = 2;
            // 
            // ucManageMenu1
            // 
            this.ucManageMenu1.BackColor = System.Drawing.Color.Snow;
            this.ucManageMenu1.Location = new System.Drawing.Point(228, 74);
            this.ucManageMenu1.Name = "ucManageMenu1";
            this.ucManageMenu1.Size = new System.Drawing.Size(834, 600);
            this.ucManageMenu1.TabIndex = 3;
            // 
            // ucMenageMember1
            // 
            this.ucMenageMember1.BackColor = System.Drawing.Color.Snow;
            this.ucMenageMember1.Location = new System.Drawing.Point(228, 74);
            this.ucMenageMember1.Name = "ucMenageMember1";
            this.ucMenageMember1.Size = new System.Drawing.Size(834, 600);
            this.ucMenageMember1.TabIndex = 4;
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Noto Sans JP Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Snow;
            this.button3.Location = new System.Drawing.Point(0, 303);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(228, 66);
            this.button3.TabIndex = 3;
            this.button3.Text = "Menage Member";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form_Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1062, 673);
            this.Controls.Add(this.ucMenageMember1);
            this.Controls.Add(this.ucManageMenu1);
            this.Controls.Add(this.ucManageEmployee1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form_Admin";
            this.Text = "Form_Admin";
            this.Load += new System.EventHandler(this.Form_Admin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lNama;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private ucManageEmployee ucManageEmployee1;
        private System.Windows.Forms.Button button2;
        private ucManageMenu ucManageMenu1;
        private System.Windows.Forms.Button button3;
        private ucMenageMember ucMenageMember1;
    }
}