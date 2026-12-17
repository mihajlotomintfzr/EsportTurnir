using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;
using Models;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly TurnirService _servis = new();
        private readonly Korisnik? _korisnik;

        public Form1() : this(null) { }

        public Form1(Korisnik? korisnik)
        {
            InitializeComponent();
            _korisnik = korisnik;

            if (_korisnik != null)
            {
                Text = $"E-Sport Turnir Menadžer — Prijavljeni korisnik: {_korisnik.KorisnickoIme} ({_korisnik.Uloga})";

                bool jeAdmin = _korisnik.Uloga.Equals("Admin", StringComparison.OrdinalIgnoreCase);
                btnDodajTim.Enabled = jeAdmin;
                btnObrisiTim.Enabled = jeAdmin;
                btnDodajIgraca.Enabled = jeAdmin;
                btnObrisiIgraca.Enabled = jeAdmin;
                btnAzurirajKda.Enabled = jeAdmin;
                btnDodajTrenera.Enabled = jeAdmin;
                btnObrisiTrenera.Enabled = jeAdmin;
                btnGenGrupe.Enabled = jeAdmin;
                btnGenPlejof.Enabled = jeAdmin;
                btnSacuvajRez.Enabled = jeAdmin;
            }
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
                $"Da li ste sigurni da želite da obrišete tim '{nazivTima}', sve njegove igrače, trenera i mečeve?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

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
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (potvrda != DialogResult.Yes) return;

            var res = _servis.ObrisiIgraca(nadimak);
            if (res != "OK")
            {
                MessageBox.Show(res, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            OsveziSve();
        }

        private void btnAzurirajKda_Click(object? sender, EventArgs e)
        {
            if (dgvIgraci.CurrentRow == null)
            {
                MessageBox.Show("Kliknite na igrača u tabeli kome želite da izmenite KDA.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kdaTekst = txtNoviKda.Text.Trim().Replace(',', '.');
            if (!double.TryParse(kdaTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out double noviKda) ||
                double.IsNaN(noviKda) || double.IsInfinity(noviKda))
            {
                MessageBox.Show("Unesite validan novi KDA broj (npr. 1.45).", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nadimak = dgvIgraci.CurrentRow.Cells["Nadimak"].Value?.ToString() ?? "";
            var res = _servis.AzurirajKdaIgraca(nadimak, noviKda);
            if (res != "OK")
            {
                MessageBox.Show(res, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"KDA igrača '{nadimak}' je uspešno ažuriran na {noviKda:F2}.", "Uspešna izmena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNoviKda.Clear();
            OsveziSve();
        }

        private void dgvIgraci_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvIgraci.CurrentRow != null)
            {
                var kdaVal = dgvIgraci.CurrentRow.Cells["KDA"].Value;
                if (kdaVal != null)
                    txtNoviKda.Text = Convert.ToDouble(kdaVal).ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        private void btnDodajTrenera_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtTrenerIskustvo.Text.Trim(), out int iskustvo))
            {
                MessageBox.Show("Unesite validan broj godina iskustva (ceo broj, npr. 5).", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _servis.DodajTrenera(
                cmbTrenerTim.Text,
                txtTrenerIme.Text,
                txtTrenerPrezime.Text,
                txtTrenerNadimak.Text,
                iskustvo);

            if (res != "OK")
            {
                MessageBox.Show(res, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtTrenerIme.Clear();
            txtTrenerPrezime.Clear();
            txtTrenerNadimak.Clear();
            txtTrenerIskustvo.Clear();
            OsveziSve();
        }

        private void btnObrisiTrenera_Click(object? sender, EventArgs e)
        {
            if (dgvTreneri.CurrentRow == null)
            {
                MessageBox.Show("Kliknite na trenera u tabeli kog želite da obrišete.");
                return;
            }

            string nadimak = dgvTreneri.CurrentRow.Cells["Nadimak"].Value?.ToString() ?? "";
            var potvrda = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete trenera '{nadimak}'?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (potvrda != DialogResult.Yes) return;

            var res = _servis.ObrisiTrenera(nadimak);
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

        private void btnGenGrupe_Click(object? sender, EventArgs e)
        {
            var res = _servis.GenerisiGrupnuFazu();
            MessageBox.Show(res == "OK" ? "Grupna faza je uspešno generisana!" : res);
            OsveziSve();
        }

        private void btnGenPlejof_Click(object? sender, EventArgs e)
        {
            var res = _servis.GenerisiPlejof();
            MessageBox.Show(res == "OK" ? "Plej-of polufinala su uspešno generisana!" : res);
            OsveziSve();
        }

        private void btnSacuvajRez_Click(object? sender, EventArgs e)
        {
            if (dgvMecevi.CurrentRow?.Cells["Id"].Value is not int id) return;

            var res = _servis.UnesiRezultat(id, (int)numRezA.Value, (int)numRezB.Value);
            if (res != "OK")
            {
                MessageBox.Show(res, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OsveziSve();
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
            var timovi = _servis.VratiSortiranuTabelu();
            var naziviTimova = timovi.Select(t => t.Naziv).ToList();

            cmbTimovi.DataSource = null;
            cmbTimovi.DataSource = naziviTimova;

            cmbTrenerTim.DataSource = null;
            cmbTrenerTim.DataSource = naziviTimova.ToList();

            OsveziIgrace();

            dgvTreneri.DataSource = _servis.VratiTrenere()
                .Select(x => new
                {
                    x.Trener.Nadimak,
                    x.Trener.Ime,
                    x.Trener.Prezime,
                    GodineIskustva = x.Trener.GodineIskustva,
                    Tim = x.NazivTima
                })
                .ToList();

            dgvTabela.DataSource = timovi
                .Select(t => new { t.Naziv, t.Pobede, t.Porazi, t.RazlikaRundi, t.Bodovi })
                .ToList();

            dgvMecevi.DataSource = _servis.VratiMeceve()
                .Select(m => new { m.Id, m.TipMeca, m.TimA, m.RezultatA, m.RezultatB, m.TimB, m.Pobednik })
                .ToList();

            var mvp = _servis.VratiMVP();
            string mvpTekst = mvp != null
                ? $"★ MVP turnira: {mvp.Nadimak} ({mvp.NazivTima}, KDA: {mvp.KDA:F2})"
                : "★ MVP turnira: Nema igrača";

            var sampion = _servis.VratiSampiona();
            var najboljiTrener = _servis.VratiNajboljegTrenera();

            string sampionTekst = !string.IsNullOrEmpty(sampion)
                ? $"★ Šampion turnira: {sampion}"
                : "★ Šampion turnira: Još nije odlučen";

            string trenerTekst = najboljiTrener != null
                ? $"   |   ★ Najbolji trener: {najboljiTrener.Nadimak} ({najboljiTrener.Ime} {najboljiTrener.Prezime})"
                : (!string.IsNullOrEmpty(sampion)
                    ? "   |   ★ Najbolji trener: Šampionski tim nema trenera"
                    : "   |   ★ Najbolji trener: Još nije odlučen");

            lblMvp.Text = mvpTekst + Environment.NewLine + sampionTekst + trenerTekst;
        }
    }
}