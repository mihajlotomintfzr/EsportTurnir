using System;
using System.Windows.Forms;
using BusinessLogic;
using Models;

namespace UI
{
    public partial class LoginForm : Form
    {
        private readonly TurnirService _servis = new();
        public Korisnik? UlogovaniKorisnik { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnPrijava_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKorisnickoIme.Text) || string.IsNullOrWhiteSpace(txtLozinka.Text))
            {
                MessageBox.Show("Unesite korisničko ime i lozinku.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var korisnik = _servis.PrijaviKorisnika(txtKorisnickoIme.Text, txtLozinka.Text);
                if (korisnik == null)
                {
                    MessageBox.Show("Pogrešno korisničko ime ili lozinka!", "Neuspešna prijava", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLozinka.Clear();
                    txtLozinka.Focus();
                    return;
                }

                UlogovaniKorisnik = korisnik;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri povezivanju sa bazom podataka:\n" + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOtkazi_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkPrikaziLozinku_CheckedChanged(object? sender, EventArgs e)
        {
            txtLozinka.UseSystemPasswordChar = !chkPrikaziLozinku.Checked;
        }
    }
}