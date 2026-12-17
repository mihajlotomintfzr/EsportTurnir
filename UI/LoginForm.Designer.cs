namespace UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblPodnaslov = new Label();
            lblNaslov = new Label();
            lblUser = new Label();
            txtKorisnickoIme = new TextBox();
            lblPass = new Label();
            txtLozinka = new TextBox();
            chkPrikaziLozinku = new CheckBox();
            btnPrijava = new Button();
            btnOtkazi = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblPodnaslov);
            pnlHeader.Controls.Add(lblNaslov);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(404, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblPodnaslov
            // 
            lblPodnaslov.AutoSize = true;
            lblPodnaslov.Font = new Font("Segoe UI", 9F);
            lblPodnaslov.ForeColor = Color.FromArgb(148, 163, 184);
            lblPodnaslov.Location = new Point(24, 41);
            lblPodnaslov.Name = "lblPodnaslov";
            lblPodnaslov.Size = new Size(145, 15);
            lblPodnaslov.TabIndex = 0;
            lblPodnaslov.Text = "Prijava korisnika na sistem";
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(22, 13);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(222, 25);
            lblNaslov.TabIndex = 1;
            lblNaslov.Text = "E-Sport Turnir Menadžer";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(30, 41, 59);
            lblUser.Location = new Point(26, 92);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(103, 17);
            lblUser.TabIndex = 7;
            lblUser.Text = "Korisničko ime:";
            // 
            // txtKorisnickoIme
            // 
            txtKorisnickoIme.Font = new Font("Segoe UI", 10F);
            txtKorisnickoIme.Location = new Point(26, 115);
            txtKorisnickoIme.Name = "txtKorisnickoIme";
            txtKorisnickoIme.PlaceholderText = "Unesite korisničko ime";
            txtKorisnickoIme.Size = new Size(350, 25);
            txtKorisnickoIme.TabIndex = 1;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(30, 41, 59);
            lblPass.Location = new Point(26, 154);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(59, 17);
            lblPass.TabIndex = 6;
            lblPass.Text = "Lozinka:";
            // 
            // txtLozinka
            // 
            txtLozinka.Font = new Font("Segoe UI", 10F);
            txtLozinka.Location = new Point(26, 177);
            txtLozinka.Name = "txtLozinka";
            txtLozinka.PlaceholderText = "Unesite lozinku";
            txtLozinka.Size = new Size(350, 25);
            txtLozinka.TabIndex = 2;
            txtLozinka.UseSystemPasswordChar = true;
            // 
            // chkPrikaziLozinku
            // 
            chkPrikaziLozinku.AutoSize = true;
            chkPrikaziLozinku.Font = new Font("Segoe UI", 9F);
            chkPrikaziLozinku.ForeColor = Color.FromArgb(71, 85, 105);
            chkPrikaziLozinku.Location = new Point(26, 210);
            chkPrikaziLozinku.Name = "chkPrikaziLozinku";
            chkPrikaziLozinku.Size = new Size(101, 19);
            chkPrikaziLozinku.TabIndex = 3;
            chkPrikaziLozinku.Text = "Prikaži lozinku";
            chkPrikaziLozinku.UseVisualStyleBackColor = true;
            chkPrikaziLozinku.CheckedChanged += chkPrikaziLozinku_CheckedChanged;
            // 
            // btnPrijava
            // 
            btnPrijava.BackColor = Color.FromArgb(37, 99, 235);
            btnPrijava.Cursor = Cursors.Hand;
            btnPrijava.FlatAppearance.BorderSize = 0;
            btnPrijava.FlatStyle = FlatStyle.Flat;
            btnPrijava.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrijava.ForeColor = Color.White;
            btnPrijava.Location = new Point(26, 245);
            btnPrijava.Name = "btnPrijava";
            btnPrijava.Size = new Size(220, 34);
            btnPrijava.TabIndex = 4;
            btnPrijava.Text = "Prijavi se";
            btnPrijava.UseVisualStyleBackColor = false;
            btnPrijava.Click += btnPrijava_Click;
            // 
            // btnOtkazi
            // 
            btnOtkazi.BackColor = Color.FromArgb(226, 232, 240);
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.FlatAppearance.BorderSize = 0;
            btnOtkazi.FlatStyle = FlatStyle.Flat;
            btnOtkazi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnOtkazi.ForeColor = Color.FromArgb(30, 41, 59);
            btnOtkazi.Location = new Point(256, 245);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(120, 34);
            btnOtkazi.TabIndex = 5;
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.UseVisualStyleBackColor = false;
            btnOtkazi.Click += btnOtkazi_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnPrijava;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(404, 326);
            Controls.Add(btnOtkazi);
            Controls.Add(btnPrijava);
            Controls.Add(chkPrikaziLozinku);
            Controls.Add(txtLozinka);
            Controls.Add(lblPass);
            Controls.Add(txtKorisnickoIme);
            Controls.Add(lblUser);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prijava — E-Sport Turnir Menadžer";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblPodnaslov;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtKorisnickoIme;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtLozinka;
        private System.Windows.Forms.CheckBox chkPrikaziLozinku;
        private System.Windows.Forms.Button btnPrijava;
        private System.Windows.Forms.Button btnOtkazi;
    }
}