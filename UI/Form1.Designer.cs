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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            tabControl1 = new System.Windows.Forms.TabControl();
            tabTimovi = new System.Windows.Forms.TabPage();
            dgvIgraci = new System.Windows.Forms.DataGridView();
            btnAzurirajKda = new System.Windows.Forms.Button();
            txtNoviKda = new System.Windows.Forms.TextBox();
            lblNoviKda = new System.Windows.Forms.Label();
            btnObrisiIgraca = new System.Windows.Forms.Button();
            btnDodajIgraca = new System.Windows.Forms.Button();
            txtKda = new System.Windows.Forms.TextBox();
            lblKda = new System.Windows.Forms.Label();
            txtUloga = new System.Windows.Forms.TextBox();
            lblUloga = new System.Windows.Forms.Label();
            txtNadimak = new System.Windows.Forms.TextBox();
            lblNadimak = new System.Windows.Forms.Label();
            txtIme = new System.Windows.Forms.TextBox();
            lblIme = new System.Windows.Forms.Label();
            cmbTimovi = new System.Windows.Forms.ComboBox();
            lblTim = new System.Windows.Forms.Label();
            txtPretraga = new System.Windows.Forms.TextBox();
            lblPretraga = new System.Windows.Forms.Label();
            btnObrisiTim = new System.Windows.Forms.Button();
            btnDodajTim = new System.Windows.Forms.Button();
            txtNoviTim = new System.Windows.Forms.TextBox();
            lblNoviTim = new System.Windows.Forms.Label();
            tabTreneri = new System.Windows.Forms.TabPage();
            dgvTreneri = new System.Windows.Forms.DataGridView();
            btnObrisiTrenera = new System.Windows.Forms.Button();
            btnDodajTrenera = new System.Windows.Forms.Button();
            txtTrenerIskustvo = new System.Windows.Forms.TextBox();
            lblTrenerIskustvo = new System.Windows.Forms.Label();
            txtTrenerNadimak = new System.Windows.Forms.TextBox();
            lblTrenerNadimak = new System.Windows.Forms.Label();
            txtTrenerPrezime = new System.Windows.Forms.TextBox();
            lblTrenerPrezime = new System.Windows.Forms.Label();
            txtTrenerIme = new System.Windows.Forms.TextBox();
            lblTrenerIme = new System.Windows.Forms.Label();
            cmbTrenerTim = new System.Windows.Forms.ComboBox();
            lblTrenerTim = new System.Windows.Forms.Label();
            tabMecevi = new System.Windows.Forms.TabPage();
            dgvMecevi = new System.Windows.Forms.DataGridView();
            btnSacuvajRez = new System.Windows.Forms.Button();
            numRezB = new System.Windows.Forms.NumericUpDown();
            lblRezB = new System.Windows.Forms.Label();
            numRezA = new System.Windows.Forms.NumericUpDown();
            lblRezA = new System.Windows.Forms.Label();
            btnGenPlejof = new System.Windows.Forms.Button();
            btnGenGrupe = new System.Windows.Forms.Button();
            tabTabela = new System.Windows.Forms.TabPage();
            dgvTabela = new System.Windows.Forms.DataGridView();
            pnlMvp = new System.Windows.Forms.Panel();
            lblMvp = new System.Windows.Forms.Label();

            tabControl1.SuspendLayout();
            tabTimovi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIgraci).BeginInit();
            tabTreneri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTreneri).BeginInit();
            tabMecevi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMecevi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRezB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRezA).BeginInit();
            tabTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTabela).BeginInit();
            pnlMvp.SuspendLayout();
            SuspendLayout();

            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6);

            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            rowStyle.SelectionForeColor = System.Drawing.Color.White;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

            // tabControl1
            tabControl1.Controls.Add(tabTimovi);
            tabControl1.Controls.Add(tabTreneri);
            tabControl1.Controls.Add(tabMecevi);
            tabControl1.Controls.Add(tabTabela);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(964, 601);
            tabControl1.TabIndex = 0;

            // tabTimovi
            tabTimovi.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            tabTimovi.Controls.Add(dgvIgraci);
            tabTimovi.Controls.Add(btnAzurirajKda);
            tabTimovi.Controls.Add(txtNoviKda);
            tabTimovi.Controls.Add(lblNoviKda);
            tabTimovi.Controls.Add(btnObrisiIgraca);
            tabTimovi.Controls.Add(btnDodajIgraca);
            tabTimovi.Controls.Add(txtKda);
            tabTimovi.Controls.Add(lblKda);
            tabTimovi.Controls.Add(txtUloga);
            tabTimovi.Controls.Add(lblUloga);
            tabTimovi.Controls.Add(txtNadimak);
            tabTimovi.Controls.Add(lblNadimak);
            tabTimovi.Controls.Add(txtIme);
            tabTimovi.Controls.Add(lblIme);
            tabTimovi.Controls.Add(cmbTimovi);
            tabTimovi.Controls.Add(lblTim);
            tabTimovi.Controls.Add(txtPretraga);
            tabTimovi.Controls.Add(lblPretraga);
            tabTimovi.Controls.Add(btnObrisiTim);
            tabTimovi.Controls.Add(btnDodajTim);
            tabTimovi.Controls.Add(txtNoviTim);
            tabTimovi.Controls.Add(lblNoviTim);
            tabTimovi.Location = new System.Drawing.Point(4, 25);
            tabTimovi.Name = "tabTimovi";
            tabTimovi.Padding = new System.Windows.Forms.Padding(3);
            tabTimovi.Size = new System.Drawing.Size(956, 572);
            tabTimovi.TabIndex = 0;
            tabTimovi.Text = "Timovi i Igrači";

            // lblNoviTim
            lblNoviTim.AutoSize = true;
            lblNoviTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblNoviTim.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblNoviTim.Location = new System.Drawing.Point(15, 19);
            lblNoviTim.Name = "lblNoviTim";
            lblNoviTim.Text = "Novi tim:";

            // txtNoviTim
            txtNoviTim.Location = new System.Drawing.Point(80, 15);
            txtNoviTim.Name = "txtNoviTim";
            txtNoviTim.PlaceholderText = "Naziv novog tima";
            txtNoviTim.Size = new System.Drawing.Size(155, 24);
            txtNoviTim.TabIndex = 1;

            // btnDodajTim
            btnDodajTim.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnDodajTim.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDodajTim.FlatAppearance.BorderSize = 0;
            btnDodajTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDodajTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnDodajTim.ForeColor = System.Drawing.Color.White;
            btnDodajTim.Location = new System.Drawing.Point(243, 13);
            btnDodajTim.Name = "btnDodajTim";
            btnDodajTim.Size = new System.Drawing.Size(100, 29);
            btnDodajTim.TabIndex = 2;
            btnDodajTim.Text = "+ Dodaj tim";
            btnDodajTim.UseVisualStyleBackColor = false;
            btnDodajTim.Click += btnDodajTim_Click;

            // btnObrisiTim
            btnObrisiTim.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnObrisiTim.Cursor = System.Windows.Forms.Cursors.Hand;
            btnObrisiTim.FlatAppearance.BorderSize = 0;
            btnObrisiTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnObrisiTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnObrisiTim.ForeColor = System.Drawing.Color.White;
            btnObrisiTim.Location = new System.Drawing.Point(351, 13);
            btnObrisiTim.Name = "btnObrisiTim";
            btnObrisiTim.Size = new System.Drawing.Size(145, 29);
            btnObrisiTim.TabIndex = 3;
            btnObrisiTim.Text = "Obriši izabrani tim";
            btnObrisiTim.UseVisualStyleBackColor = false;
            btnObrisiTim.Click += btnObrisiTim_Click;

            // lblPretraga
            lblPretraga.AutoSize = true;
            lblPretraga.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblPretraga.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblPretraga.Location = new System.Drawing.Point(555, 19);
            lblPretraga.Name = "lblPretraga";
            lblPretraga.Text = "Pretraga:";

            // txtPretraga
            txtPretraga.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtPretraga.Location = new System.Drawing.Point(625, 15);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.PlaceholderText = "Pretraži igrača po nadimku...";
            txtPretraga.Size = new System.Drawing.Size(315, 24);
            txtPretraga.TabIndex = 4;
            txtPretraga.TextChanged += txtPretraga_TextChanged;

            // lblTim
            lblTim.AutoSize = true;
            lblTim.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTim.Location = new System.Drawing.Point(15, 56);
            lblTim.Name = "lblTim";
            lblTim.Text = "Izaberi tim:";

            // cmbTimovi
            cmbTimovi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTimovi.FormattingEnabled = true;
            cmbTimovi.Location = new System.Drawing.Point(15, 76);
            cmbTimovi.Name = "cmbTimovi";
            cmbTimovi.Size = new System.Drawing.Size(135, 24);
            cmbTimovi.TabIndex = 5;

            // lblIme
            lblIme.AutoSize = true;
            lblIme.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblIme.Location = new System.Drawing.Point(158, 56);
            lblIme.Name = "lblIme";
            lblIme.Text = "Ime:";

            // txtIme
            txtIme.Location = new System.Drawing.Point(158, 76);
            txtIme.Name = "txtIme";
            txtIme.Size = new System.Drawing.Size(110, 24);
            txtIme.TabIndex = 6;

            // lblNadimak
            lblNadimak.AutoSize = true;
            lblNadimak.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblNadimak.Location = new System.Drawing.Point(276, 56);
            lblNadimak.Name = "lblNadimak";
            lblNadimak.Text = "Nadimak:";

            // txtNadimak
            txtNadimak.Location = new System.Drawing.Point(276, 76);
            txtNadimak.Name = "txtNadimak";
            txtNadimak.Size = new System.Drawing.Size(110, 24);
            txtNadimak.TabIndex = 7;

            // lblUloga
            lblUloga.AutoSize = true;
            lblUloga.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblUloga.Location = new System.Drawing.Point(394, 56);
            lblUloga.Name = "lblUloga";
            lblUloga.Text = "Uloga:";

            // txtUloga
            txtUloga.Location = new System.Drawing.Point(394, 76);
            txtUloga.Name = "txtUloga";
            txtUloga.Size = new System.Drawing.Size(95, 24);
            txtUloga.TabIndex = 8;

            // lblKda
            lblKda.AutoSize = true;
            lblKda.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblKda.Location = new System.Drawing.Point(497, 56);
            lblKda.Name = "lblKda";
            lblKda.Text = "KDA:";

            // txtKda
            txtKda.Location = new System.Drawing.Point(497, 76);
            txtKda.Name = "txtKda";
            txtKda.PlaceholderText = "npr. 1.25";
            txtKda.Size = new System.Drawing.Size(80, 24);
            txtKda.TabIndex = 9;

            // btnDodajIgraca
            btnDodajIgraca.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnDodajIgraca.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDodajIgraca.FlatAppearance.BorderSize = 0;
            btnDodajIgraca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDodajIgraca.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnDodajIgraca.ForeColor = System.Drawing.Color.White;
            btnDodajIgraca.Location = new System.Drawing.Point(588, 74);
            btnDodajIgraca.Name = "btnDodajIgraca";
            btnDodajIgraca.Size = new System.Drawing.Size(120, 29);
            btnDodajIgraca.TabIndex = 10;
            btnDodajIgraca.Text = "+ Dodaj igrača";
            btnDodajIgraca.UseVisualStyleBackColor = false;
            btnDodajIgraca.Click += btnDodajIgraca_Click;

            // btnObrisiIgraca
            btnObrisiIgraca.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnObrisiIgraca.Cursor = System.Windows.Forms.Cursors.Hand;
            btnObrisiIgraca.FlatAppearance.BorderSize = 0;
            btnObrisiIgraca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnObrisiIgraca.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnObrisiIgraca.ForeColor = System.Drawing.Color.White;
            btnObrisiIgraca.Location = new System.Drawing.Point(716, 74);
            btnObrisiIgraca.Name = "btnObrisiIgraca";
            btnObrisiIgraca.Size = new System.Drawing.Size(160, 29);
            btnObrisiIgraca.TabIndex = 11;
            btnObrisiIgraca.Text = "Obriši izabranog igrača";
            btnObrisiIgraca.UseVisualStyleBackColor = false;
            btnObrisiIgraca.Click += btnObrisiIgraca_Click;

            // lblNoviKda
            lblNoviKda.AutoSize = true;
            lblNoviKda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblNoviKda.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblNoviKda.Location = new System.Drawing.Point(15, 117);
            lblNoviKda.Name = "lblNoviKda";
            lblNoviKda.Text = "Novi KDA (izabrani igrač):";

            // txtNoviKda
            txtNoviKda.Location = new System.Drawing.Point(175, 113);
            txtNoviKda.Name = "txtNoviKda";
            txtNoviKda.PlaceholderText = "npr. 1.45";
            txtNoviKda.Size = new System.Drawing.Size(85, 24);
            txtNoviKda.TabIndex = 12;

            // btnAzurirajKda
            btnAzurirajKda.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            btnAzurirajKda.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAzurirajKda.FlatAppearance.BorderSize = 0;
            btnAzurirajKda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAzurirajKda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnAzurirajKda.ForeColor = System.Drawing.Color.White;
            btnAzurirajKda.Location = new System.Drawing.Point(268, 111);
            btnAzurirajKda.Name = "btnAzurirajKda";
            btnAzurirajKda.Size = new System.Drawing.Size(130, 29);
            btnAzurirajKda.TabIndex = 13;
            btnAzurirajKda.Text = "Ažuriraj KDA";
            btnAzurirajKda.UseVisualStyleBackColor = false;
            btnAzurirajKda.Click += btnAzurirajKda_Click;

            // dgvIgraci
            dgvIgraci.AllowUserToAddRows = false;
            dgvIgraci.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvIgraci.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvIgraci.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvIgraci.BackgroundColor = System.Drawing.Color.White;
            dgvIgraci.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvIgraci.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvIgraci.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvIgraci.ColumnHeadersHeight = 36;
            dgvIgraci.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvIgraci.DefaultCellStyle = rowStyle;
            dgvIgraci.EnableHeadersVisualStyles = false;
            dgvIgraci.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvIgraci.Location = new System.Drawing.Point(15, 152);
            dgvIgraci.Name = "dgvIgraci";
            dgvIgraci.ReadOnly = true;
            dgvIgraci.RowHeadersVisible = false;
            dgvIgraci.RowTemplate.Height = 30;
            dgvIgraci.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvIgraci.Size = new System.Drawing.Size(925, 405);
            dgvIgraci.TabIndex = 14;
            dgvIgraci.CellClick += dgvIgraci_CellClick;

            // tabTreneri
            tabTreneri.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            tabTreneri.Controls.Add(dgvTreneri);
            tabTreneri.Controls.Add(btnObrisiTrenera);
            tabTreneri.Controls.Add(btnDodajTrenera);
            tabTreneri.Controls.Add(txtTrenerIskustvo);
            tabTreneri.Controls.Add(lblTrenerIskustvo);
            tabTreneri.Controls.Add(txtTrenerNadimak);
            tabTreneri.Controls.Add(lblTrenerNadimak);
            tabTreneri.Controls.Add(txtTrenerPrezime);
            tabTreneri.Controls.Add(lblTrenerPrezime);
            tabTreneri.Controls.Add(txtTrenerIme);
            tabTreneri.Controls.Add(lblTrenerIme);
            tabTreneri.Controls.Add(cmbTrenerTim);
            tabTreneri.Controls.Add(lblTrenerTim);
            tabTreneri.Location = new System.Drawing.Point(4, 25);
            tabTreneri.Name = "tabTreneri";
            tabTreneri.Padding = new System.Windows.Forms.Padding(3);
            tabTreneri.Size = new System.Drawing.Size(956, 572);
            tabTreneri.TabIndex = 1;
            tabTreneri.Text = "Treneri";

            // lblTrenerTim
            lblTrenerTim.AutoSize = true;
            lblTrenerTim.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTrenerTim.Location = new System.Drawing.Point(15, 16);
            lblTrenerTim.Name = "lblTrenerTim";
            lblTrenerTim.Text = "Izaberi tim:";

            // cmbTrenerTim
            cmbTrenerTim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTrenerTim.FormattingEnabled = true;
            cmbTrenerTim.Location = new System.Drawing.Point(15, 36);
            cmbTrenerTim.Name = "cmbTrenerTim";
            cmbTrenerTim.Size = new System.Drawing.Size(145, 24);
            cmbTrenerTim.TabIndex = 0;

            // lblTrenerIme
            lblTrenerIme.AutoSize = true;
            lblTrenerIme.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTrenerIme.Location = new System.Drawing.Point(168, 16);
            lblTrenerIme.Name = "lblTrenerIme";
            lblTrenerIme.Text = "Ime:";

            // txtTrenerIme
            txtTrenerIme.Location = new System.Drawing.Point(168, 36);
            txtTrenerIme.Name = "txtTrenerIme";
            txtTrenerIme.Size = new System.Drawing.Size(110, 24);
            txtTrenerIme.TabIndex = 1;

            // lblTrenerPrezime
            lblTrenerPrezime.AutoSize = true;
            lblTrenerPrezime.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTrenerPrezime.Location = new System.Drawing.Point(286, 16);
            lblTrenerPrezime.Name = "lblTrenerPrezime";
            lblTrenerPrezime.Text = "Prezime:";

            // txtTrenerPrezime
            txtTrenerPrezime.Location = new System.Drawing.Point(286, 36);
            txtTrenerPrezime.Name = "txtTrenerPrezime";
            txtTrenerPrezime.Size = new System.Drawing.Size(115, 24);
            txtTrenerPrezime.TabIndex = 2;

            // lblTrenerNadimak
            lblTrenerNadimak.AutoSize = true;
            lblTrenerNadimak.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTrenerNadimak.Location = new System.Drawing.Point(409, 16);
            lblTrenerNadimak.Name = "lblTrenerNadimak";
            lblTrenerNadimak.Text = "Nadimak:";

            // txtTrenerNadimak
            txtTrenerNadimak.Location = new System.Drawing.Point(409, 36);
            txtTrenerNadimak.Name = "txtTrenerNadimak";
            txtTrenerNadimak.Size = new System.Drawing.Size(110, 24);
            txtTrenerNadimak.TabIndex = 3;

            // lblTrenerIskustvo
            lblTrenerIskustvo.AutoSize = true;
            lblTrenerIskustvo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTrenerIskustvo.Location = new System.Drawing.Point(527, 16);
            lblTrenerIskustvo.Name = "lblTrenerIskustvo";
            lblTrenerIskustvo.Text = "Iskustvo (god.):";

            // txtTrenerIskustvo
            txtTrenerIskustvo.Location = new System.Drawing.Point(527, 36);
            txtTrenerIskustvo.Name = "txtTrenerIskustvo";
            txtTrenerIskustvo.PlaceholderText = "npr. 5";
            txtTrenerIskustvo.Size = new System.Drawing.Size(85, 24);
            txtTrenerIskustvo.TabIndex = 4;

            // btnDodajTrenera
            btnDodajTrenera.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnDodajTrenera.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDodajTrenera.FlatAppearance.BorderSize = 0;
            btnDodajTrenera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDodajTrenera.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnDodajTrenera.ForeColor = System.Drawing.Color.White;
            btnDodajTrenera.Location = new System.Drawing.Point(622, 34);
            btnDodajTrenera.Name = "btnDodajTrenera";
            btnDodajTrenera.Size = new System.Drawing.Size(130, 29);
            btnDodajTrenera.TabIndex = 5;
            btnDodajTrenera.Text = "+ Dodaj trenera";
            btnDodajTrenera.UseVisualStyleBackColor = false;
            btnDodajTrenera.Click += btnDodajTrenera_Click;

            // btnObrisiTrenera
            btnObrisiTrenera.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnObrisiTrenera.Cursor = System.Windows.Forms.Cursors.Hand;
            btnObrisiTrenera.FlatAppearance.BorderSize = 0;
            btnObrisiTrenera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnObrisiTrenera.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnObrisiTrenera.ForeColor = System.Drawing.Color.White;
            btnObrisiTrenera.Location = new System.Drawing.Point(760, 34);
            btnObrisiTrenera.Name = "btnObrisiTrenera";
            btnObrisiTrenera.Size = new System.Drawing.Size(175, 29);
            btnObrisiTrenera.TabIndex = 6;
            btnObrisiTrenera.Text = "Obriši izabranog trenera";
            btnObrisiTrenera.UseVisualStyleBackColor = false;
            btnObrisiTrenera.Click += btnObrisiTrenera_Click;

            // dgvTreneri
            dgvTreneri.AllowUserToAddRows = false;
            dgvTreneri.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvTreneri.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvTreneri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTreneri.BackgroundColor = System.Drawing.Color.White;
            dgvTreneri.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvTreneri.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvTreneri.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvTreneri.ColumnHeadersHeight = 36;
            dgvTreneri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTreneri.DefaultCellStyle = rowStyle;
            dgvTreneri.EnableHeadersVisualStyles = false;
            dgvTreneri.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvTreneri.Location = new System.Drawing.Point(15, 78);
            dgvTreneri.Name = "dgvTreneri";
            dgvTreneri.ReadOnly = true;
            dgvTreneri.RowHeadersVisible = false;
            dgvTreneri.RowTemplate.Height = 30;
            dgvTreneri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTreneri.Size = new System.Drawing.Size(925, 479);
            dgvTreneri.TabIndex = 7;

            // tabMecevi
            tabMecevi.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            tabMecevi.Controls.Add(dgvMecevi);
            tabMecevi.Controls.Add(btnSacuvajRez);
            tabMecevi.Controls.Add(numRezB);
            tabMecevi.Controls.Add(lblRezB);
            tabMecevi.Controls.Add(numRezA);
            tabMecevi.Controls.Add(lblRezA);
            tabMecevi.Controls.Add(btnGenPlejof);
            tabMecevi.Controls.Add(btnGenGrupe);
            tabMecevi.Location = new System.Drawing.Point(4, 25);
            tabMecevi.Name = "tabMecevi";
            tabMecevi.Padding = new System.Windows.Forms.Padding(3);
            tabMecevi.Size = new System.Drawing.Size(956, 572);
            tabMecevi.TabIndex = 2;
            tabMecevi.Text = "Mečevi i Plej-of";

            // btnGenGrupe
            btnGenGrupe.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnGenGrupe.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGenGrupe.FlatAppearance.BorderSize = 0;
            btnGenGrupe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGenGrupe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnGenGrupe.ForeColor = System.Drawing.Color.White;
            btnGenGrupe.Location = new System.Drawing.Point(15, 15);
            btnGenGrupe.Name = "btnGenGrupe";
            btnGenGrupe.Size = new System.Drawing.Size(175, 32);
            btnGenGrupe.TabIndex = 0;
            btnGenGrupe.Text = "Generiši grupnu fazu";
            btnGenGrupe.UseVisualStyleBackColor = false;
            btnGenGrupe.Click += btnGenGrupe_Click;

            // btnGenPlejof
            btnGenPlejof.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            btnGenPlejof.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGenPlejof.FlatAppearance.BorderSize = 0;
            btnGenPlejof.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGenPlejof.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnGenPlejof.ForeColor = System.Drawing.Color.White;
            btnGenPlejof.Location = new System.Drawing.Point(200, 15);
            btnGenPlejof.Name = "btnGenPlejof";
            btnGenPlejof.Size = new System.Drawing.Size(185, 32);
            btnGenPlejof.TabIndex = 1;
            btnGenPlejof.Text = "Generiši Plej-of (Top 4)";
            btnGenPlejof.UseVisualStyleBackColor = false;
            btnGenPlejof.Click += btnGenPlejof_Click;

            // lblRezA
            lblRezA.AutoSize = true;
            lblRezA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRezA.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblRezA.Location = new System.Drawing.Point(415, 23);
            lblRezA.Name = "lblRezA";
            lblRezA.Text = "Rez A:";

            // numRezA (maksimum 3)
            numRezA.Location = new System.Drawing.Point(465, 19);
            numRezA.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numRezA.Name = "numRezA";
            numRezA.Size = new System.Drawing.Size(60, 24);
            numRezA.TabIndex = 2;

            // lblRezB
            lblRezB.AutoSize = true;
            lblRezB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRezB.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblRezB.Location = new System.Drawing.Point(538, 23);
            lblRezB.Name = "lblRezB";
            lblRezB.Text = "Rez B:";

            // numRezB (maksimum 3)
            numRezB.Location = new System.Drawing.Point(588, 19);
            numRezB.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numRezB.Name = "numRezB";
            numRezB.Size = new System.Drawing.Size(60, 24);
            numRezB.TabIndex = 3;

            // btnSacuvajRez
            btnSacuvajRez.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnSacuvajRez.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSacuvajRez.FlatAppearance.BorderSize = 0;
            btnSacuvajRez.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSacuvajRez.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSacuvajRez.ForeColor = System.Drawing.Color.White;
            btnSacuvajRez.Location = new System.Drawing.Point(665, 15);
            btnSacuvajRez.Name = "btnSacuvajRez";
            btnSacuvajRez.Size = new System.Drawing.Size(190, 32);
            btnSacuvajRez.TabIndex = 4;
            btnSacuvajRez.Text = "Sačuvaj rezultat meča";
            btnSacuvajRez.UseVisualStyleBackColor = false;
            btnSacuvajRez.Click += btnSacuvajRez_Click;

            // dgvMecevi
            dgvMecevi.AllowUserToAddRows = false;
            dgvMecevi.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvMecevi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvMecevi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvMecevi.BackgroundColor = System.Drawing.Color.White;
            dgvMecevi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvMecevi.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvMecevi.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvMecevi.ColumnHeadersHeight = 36;
            dgvMecevi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMecevi.DefaultCellStyle = rowStyle;
            dgvMecevi.EnableHeadersVisualStyles = false;
            dgvMecevi.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvMecevi.Location = new System.Drawing.Point(15, 62);
            dgvMecevi.Name = "dgvMecevi";
            dgvMecevi.ReadOnly = true;
            dgvMecevi.RowHeadersVisible = false;
            dgvMecevi.RowTemplate.Height = 30;
            dgvMecevi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMecevi.Size = new System.Drawing.Size(925, 495);
            dgvMecevi.TabIndex = 5;

            // tabTabela
            tabTabela.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            tabTabela.Controls.Add(dgvTabela);
            tabTabela.Controls.Add(pnlMvp);
            tabTabela.Location = new System.Drawing.Point(4, 25);
            tabTabela.Name = "tabTabela";
            tabTabela.Padding = new System.Windows.Forms.Padding(3);
            tabTabela.Size = new System.Drawing.Size(956, 572);
            tabTabela.TabIndex = 3;
            tabTabela.Text = "Tabela i MVP";

            // pnlMvp
            pnlMvp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlMvp.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlMvp.Controls.Add(lblMvp);
            pnlMvp.Location = new System.Drawing.Point(15, 15);
            pnlMvp.Name = "pnlMvp";
            pnlMvp.Size = new System.Drawing.Size(925, 68);
            pnlMvp.TabIndex = 0;

            // lblMvp
            lblMvp.AutoSize = true;
            lblMvp.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblMvp.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            lblMvp.Location = new System.Drawing.Point(16, 11);
            lblMvp.Name = "lblMvp";
            lblMvp.Text = "Trenutni MVP turnira: -";

            // dgvTabela
            dgvTabela.AllowUserToAddRows = false;
            dgvTabela.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvTabela.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvTabela.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTabela.BackgroundColor = System.Drawing.Color.White;
            dgvTabela.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvTabela.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvTabela.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvTabela.ColumnHeadersHeight = 36;
            dgvTabela.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTabela.DefaultCellStyle = rowStyle;
            dgvTabela.EnableHeadersVisualStyles = false;
            dgvTabela.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvTabela.Location = new System.Drawing.Point(15, 96);
            dgvTabela.Name = "dgvTabela";
            dgvTabela.ReadOnly = true;
            dgvTabela.RowHeadersVisible = false;
            dgvTabela.RowTemplate.Height = 30;
            dgvTabela.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTabela.Size = new System.Drawing.Size(925, 461);
            dgvTabela.TabIndex = 1;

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
            tabTimovi.ResumeLayout(false);
            tabTimovi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIgraci).EndInit();
            tabTreneri.ResumeLayout(false);
            tabTreneri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTreneri).EndInit();
            tabMecevi.ResumeLayout(false);
            tabMecevi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMecevi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRezB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRezA).EndInit();
            tabTabela.ResumeLayout(false);
            tabTabela.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTabela).EndInit();
            pnlMvp.ResumeLayout(false);
            pnlMvp.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTimovi;
        private System.Windows.Forms.Label lblNoviTim;
        private System.Windows.Forms.TextBox txtNoviTim;
        private System.Windows.Forms.Button btnDodajTim;
        private System.Windows.Forms.Button btnObrisiTim;
        private System.Windows.Forms.Label lblPretraga;
        private System.Windows.Forms.TextBox txtPretraga;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.ComboBox cmbTimovi;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.Label lblNadimak;
        private System.Windows.Forms.TextBox txtNadimak;
        private System.Windows.Forms.Label lblUloga;
        private System.Windows.Forms.TextBox txtUloga;
        private System.Windows.Forms.Label lblKda;
        private System.Windows.Forms.TextBox txtKda;
        private System.Windows.Forms.Button btnDodajIgraca;
        private System.Windows.Forms.Button btnObrisiIgraca;
        private System.Windows.Forms.Label lblNoviKda;
        private System.Windows.Forms.TextBox txtNoviKda;
        private System.Windows.Forms.Button btnAzurirajKda;
        private System.Windows.Forms.DataGridView dgvIgraci;

        private System.Windows.Forms.TabPage tabTreneri;
        private System.Windows.Forms.Label lblTrenerTim;
        private System.Windows.Forms.ComboBox cmbTrenerTim;
        private System.Windows.Forms.Label lblTrenerIme;
        private System.Windows.Forms.TextBox txtTrenerIme;
        private System.Windows.Forms.Label lblTrenerPrezime;
        private System.Windows.Forms.TextBox txtTrenerPrezime;
        private System.Windows.Forms.Label lblTrenerNadimak;
        private System.Windows.Forms.TextBox txtTrenerNadimak;
        private System.Windows.Forms.Label lblTrenerIskustvo;
        private System.Windows.Forms.TextBox txtTrenerIskustvo;
        private System.Windows.Forms.Button btnDodajTrenera;
        private System.Windows.Forms.Button btnObrisiTrenera;
        private System.Windows.Forms.DataGridView dgvTreneri;

        private System.Windows.Forms.TabPage tabMecevi;
        private System.Windows.Forms.Button btnGenGrupe;
        private System.Windows.Forms.Button btnGenPlejof;
        private System.Windows.Forms.Label lblRezA;
        private System.Windows.Forms.NumericUpDown numRezA;
        private System.Windows.Forms.Label lblRezB;
        private System.Windows.Forms.NumericUpDown numRezB;
        private System.Windows.Forms.Button btnSacuvajRez;
        private System.Windows.Forms.DataGridView dgvMecevi;

        private System.Windows.Forms.TabPage tabTabela;
        private System.Windows.Forms.Panel pnlMvp;
        private System.Windows.Forms.Label lblMvp;
        private System.Windows.Forms.DataGridView dgvTabela;
    }
}