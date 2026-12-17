using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly TurnirService _servis = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            OsveziSve();
        }

        private void btnDodajTim_Click(object? sender, EventArgs e)
        {
            var res = _servis.DodajTim(txtNoviTim.Text);
            if (res != "OK")
            {
                MessageBox.Show(res, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtNoviTim.Clear();
            OsveziSve();
        }

        private void btnObrisiTim_Click(object? sender, EventArgs e)
        {
            string? nazivTima = cmbTimovi.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(nazivTima))
            {
                MessageBox.Show("Izaberite tim iz padajuće liste koji želite da obrišete.");
                return;
            }
            var potvrda = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete tim '{nazivTima}' i sve njegove igrače?",
                "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (potvrda != DialogResult.Yes) return;

            var res = _servis.ObrisiTim(nazivTima);
            if (res != "OK")
            {
                MessageBox.Show(res, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            OsveziSve();
        }

        private void btnDodajIgraca_Click(object? sender, EventArgs e)
        {
            string kdaTekst = txtKda.Text.Trim().Replace(',', '.');
            if (!double.TryParse(kdaTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out double kda) ||
                double.IsNaN(kda) || double.IsInfinity(kda))
            {
                MessageBox.Show("Unesite validan KDA broj (npr. 1.25).", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kda < 0 || kda > 20)
            {
                MessageBox.Show("KDA mora biti broj između 0 i 20 (npr. 1.25).", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _servis.DodajIgraca(cmbTimovi.Text, txtIme.Text, "", txtNadimak.Text, txtUloga.Text, kda);
            if (res != "OK")
            {
                MessageBox.Show(res, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtIme.Clear();
            txtNadimak.Clear();
            txtUloga.Clear();
            txtKda.Clear();
            OsveziSve();
        }

        private void btnObrisiIgraca_Click(object? sender, EventArgs e)
        {
            if (dgvIgraci.CurrentRow == null)
            {
                MessageBox.Show("Kliknite na igrača u tabeli kog želite da obrišete.");
                return;
            }
            string nadimak = dgvIgraci.CurrentRow.Cells["Nadimak"].Value?.ToString() ?? "";
            var potvrda = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete igrača '{nadimak}'?",
                "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (potvrda != DialogResult.Yes) return;

            var res = _servis.ObrisiIgraca(nadimak);
            if (res != "OK")
            {
                MessageBox.Show(res, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            OsveziSve();
        }

        private void txtPretraga_TextChanged(object? sender, EventArgs e)
        {
            OsveziIgrace();
        }

        private void OsveziIgrace()
        {
            dgvIgraci.DataSource = null;
            dgvIgraci.DataSource = _servis.PretraziIgrace(txtPretraga.Text)
                .Select(i => new { i.Nadimak, i.Ime, i.Uloga, i.KDA, Tim = i.NazivTima })
                .ToList();
        }

        private void OsveziSve()
        {
            var naziviTimova = _servis.VratiTimove().Select(t => t.Naziv).ToList();
            cmbTimovi.DataSource = null;
            cmbTimovi.DataSource = naziviTimova;
            OsveziIgrace();
        }
    }
}
