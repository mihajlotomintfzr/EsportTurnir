namespace UI
{
    partial class Form1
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
            tabControl1 = new System.Windows.Forms.TabControl();
            tabTimovi = new System.Windows.Forms.TabPage();
            tabControl1.SuspendLayout();
            SuspendLayout();

            // tabControl1
            tabControl1.Controls.Add(tabTimovi);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(964, 601);
            tabControl1.TabIndex = 0;

            // tabTimovi
            tabTimovi.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            tabTimovi.Location = new System.Drawing.Point(4, 25);
            tabTimovi.Name = "tabTimovi";
            tabTimovi.Padding = new System.Windows.Forms.Padding(3);
            tabTimovi.Size = new System.Drawing.Size(956, 572);
            tabTimovi.TabIndex = 0;
            tabTimovi.Text = "Timovi i Igrači";

            // Form1
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(964, 601);
            Controls.Add(tabControl1);
            MinimumSize = new System.Drawing.Size(920, 520);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "E-Sport Turnir Menadžer";
            Load += Form1_Load;

            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTimovi;
    }
}
