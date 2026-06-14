namespace Bibitku
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            Daftardisini = new Label();
            Belumpunya = new Label();
            Lupapw = new Label();
            IngatSaya = new Label();
            label5 = new Label();
            checkBox1 = new CheckBox();
            BTLogin1 = new Button();
            TBPassword = new TextBox();
            Password1 = new Label();
            TBUsername = new TextBox();
            Username1 = new Label();
            Masuk1 = new Label();
            Login1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Daftardisini);
            panel1.Controls.Add(Belumpunya);
            panel1.Controls.Add(Lupapw);
            panel1.Controls.Add(IngatSaya);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(BTLogin1);
            panel1.Controls.Add(TBPassword);
            panel1.Controls.Add(Password1);
            panel1.Controls.Add(TBUsername);
            panel1.Controls.Add(Username1);
            panel1.Controls.Add(Masuk1);
            panel1.Controls.Add(Login1);
            panel1.Location = new Point(546, 71);
            panel1.Name = "panel1";
            panel1.Size = new Size(461, 502);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // Daftardisini
            // 
            Daftardisini.AutoSize = true;
            Daftardisini.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Daftardisini.ForeColor = Color.Green;
            Daftardisini.Location = new Point(241, 446);
            Daftardisini.Name = "Daftardisini";
            Daftardisini.Size = new Size(121, 25);
            Daftardisini.TabIndex = 13;
            Daftardisini.Text = "Daftar di sini";
            // 
            // Belumpunya
            // 
            Belumpunya.AutoSize = true;
            Belumpunya.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Belumpunya.Location = new Point(69, 446);
            Belumpunya.Name = "Belumpunya";
            Belumpunya.Size = new Size(166, 25);
            Belumpunya.TabIndex = 12;
            Belumpunya.Text = "Belum punya akun?";
            // 
            // Lupapw
            // 
            Lupapw.AutoSize = true;
            Lupapw.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lupapw.ForeColor = Color.Green;
            Lupapw.Location = new Point(266, 314);
            Lupapw.Name = "Lupapw";
            Lupapw.Size = new Size(146, 25);
            Lupapw.TabIndex = 11;
            Lupapw.Text = "Lupa password?";
            // 
            // IngatSaya
            // 
            IngatSaya.AutoSize = true;
            IngatSaya.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IngatSaya.Location = new Point(69, 314);
            IngatSaya.Name = "IngatSaya";
            IngatSaya.Size = new Size(100, 25);
            IngatSaya.TabIndex = 10;
            IngatSaya.Text = "Ingat saya";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(69, 314);
            label5.Name = "label5";
            label5.Size = new Size(0, 25);
            label5.TabIndex = 9;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(41, 317);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(22, 21);
            checkBox1.TabIndex = 8;
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // BTLogin1
            // 
            BTLogin1.BackColor = Color.ForestGreen;
            BTLogin1.FlatAppearance.BorderSize = 0;
            BTLogin1.FlatStyle = FlatStyle.Flat;
            BTLogin1.ForeColor = Color.White;
            BTLogin1.Location = new Point(35, 369);
            BTLogin1.Name = "BTLogin1";
            BTLogin1.Size = new Size(377, 54);
            BTLogin1.TabIndex = 7;
            BTLogin1.Text = "LOGIN";
            BTLogin1.UseVisualStyleBackColor = false;
            BTLogin1.Click += BTLogin1_Click;
            // 
            // TBPassword
            // 
            TBPassword.BorderStyle = BorderStyle.FixedSingle;
            TBPassword.Location = new Point(35, 262);
            TBPassword.Name = "TBPassword";
            TBPassword.Size = new Size(377, 31);
            TBPassword.TabIndex = 5;
            // 
            // Password1
            // 
            Password1.AutoSize = true;
            Password1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Password1.Location = new Point(35, 234);
            Password1.Name = "Password1";
            Password1.Size = new Size(92, 25);
            Password1.TabIndex = 4;
            Password1.Text = "Password";
            Password1.Click += label4_Click;
            // 
            // TBUsername
            // 
            TBUsername.BorderStyle = BorderStyle.FixedSingle;
            TBUsername.Location = new Point(35, 185);
            TBUsername.Name = "TBUsername";
            TBUsername.Size = new Size(377, 31);
            TBUsername.TabIndex = 3;
            // 
            // Username1
            // 
            Username1.AutoSize = true;
            Username1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Username1.Location = new Point(35, 157);
            Username1.Name = "Username1";
            Username1.Size = new Size(97, 25);
            Username1.TabIndex = 2;
            Username1.Text = "Username";
            // 
            // Masuk1
            // 
            Masuk1.AutoSize = true;
            Masuk1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Masuk1.Location = new Point(121, 83);
            Masuk1.Name = "Masuk1";
            Masuk1.Size = new Size(215, 25);
            Masuk1.TabIndex = 1;
            Masuk1.Text = "Masuk untuk melanjutkan";
            // 
            // Login1
            // 
            Login1.AutoSize = true;
            Login1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Login1.Location = new Point(174, 35);
            Login1.Name = "Login1";
            Login1.Size = new Size(106, 38);
            Login1.TabIndex = 0;
            Login1.Text = "LOGIN";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1608, 687);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label Username1;
        private Label Masuk1;
        private Label Login1;
        private Label Password1;
        private TextBox TBUsername;
        private TextBox TBPassword;
        private Button BTLogin1;
        private Label Belumpunya;
        private Label Lupapw;
        private Label IngatSaya;
        private Label label5;
        private CheckBox checkBox1;
        private Label Daftardisini;
    }
}
