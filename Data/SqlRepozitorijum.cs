using Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace Data
{
    public class SqlRepozitorijum
    {
        private readonly string _konekcija =
            ConfigurationManager.ConnectionStrings["EsportBaza"]?.ConnectionString
            ?? throw new InvalidOperationException("Konekcioni string 'EsportBaza' nije pronađen u App.config fajlu.");

        private SqlConnection KreirajKonekciju() => new SqlConnection(_konekcija);

        public BazaPodataka Ucitaj()
        {
            var baza = new BazaPodataka();
            using var con = KreirajKonekciju();
            con.Open();

            // 1. Učitaj timove
            using (var cmd = new SqlCommand("SELECT Naziv, Bodovi, Pobede, Porazi, RazlikaRundi FROM Tim", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    baza.Timovi.Add(new Tim
                    {
                        Naziv = r.GetString(0),
                        Bodovi = r.GetInt32(1),
                        Pobede = r.GetInt32(2),
                        Porazi = r.GetInt32(3),
                        RazlikaRundi = r.GetInt32(4)
                    });
                }
            }

            // 2. Učitaj igrače i poveži ih sa njihovim timom preko NazivTima
            using (var cmd = new SqlCommand("SELECT Nadimak, Ime, Prezime, Uloga, KDA, NazivTima FROM Igrac", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    var igrac = new Igrac
                    {
                        Nadimak = r.GetString(0),
                        Ime = r.GetString(1),
                        Prezime = r.GetString(2),
                        Uloga = r.GetString(3),
                        KDA = r.GetDouble(4),
                        NazivTima = r.GetString(5)
                    };

                    var tim = baza.Timovi.FirstOrDefault(t => t.Naziv == igrac.NazivTima);
                    tim?.Igraci.Add(igrac);
                }
            }

            // 3. Učitaj mečeve
            using (var cmd = new SqlCommand("SELECT Id, Tip, TimA, TimB, RezultatA, RezultatB, Odigran, Kolo, Faza FROM Mec", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    string tip = r.GetString(1);
                    Mec mec = tip == "eliminacioni"
                        ? new EliminacioniMec { Faza = r.IsDBNull(8) ? "Polufinale" : r.GetString(8) }
                        : new GrupniMec { Kolo = r.IsDBNull(7) ? 1 : r.GetInt32(7) };

                    mec.Id = r.GetInt32(0);
                    mec.TimA = r.GetString(2);
                    mec.TimB = r.GetString(3);
                    mec.RezultatA = r.GetInt32(4);
                    mec.RezultatB = r.GetInt32(5);
                    mec.Odigran = r.GetBoolean(6);
                    baza.Mecevi.Add(mec);
                }
            }

            if (baza.Timovi.Count == 0)
            {
                baza = KreirajTestnePodatke();
                Sacuvaj(baza);
                InicijalizujTestneTrenere();
            }

            return baza;
        }

        public void Sacuvaj(BazaPodataka baza)
        {
            using var con = KreirajKonekciju();
            con.Open();
            using var tx = con.BeginTransaction();

            // Sačuvaj postojeće trenere čiji timovi i dalje postoje (zbog stranog ključa FK_Trener_Tim)
            var sacuvaniTreneri = new List<(string Nadimak, string Ime, string Prezime, int GodineIskustva, string NazivTima)>();
            using (var cmdReadT = new SqlCommand("SELECT Nadimak, Ime, Prezime, GodineIskustva, NazivTima FROM Trener", con, tx))
            using (var r = cmdReadT.ExecuteReader())
            {
                while (r.Read())
                {
                    string nazivTima = r.GetString(4);
                    if (baza.Timovi.Any(t => t.Naziv == nazivTima))
                    {
                        sacuvaniTreneri.Add((r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt32(3), nazivTima));
                    }
                }
            }

            using (var del = new SqlCommand("DELETE FROM Igrac; DELETE FROM Trener; DELETE FROM Mec; DELETE FROM Tim;", con, tx))
            {
                del.ExecuteNonQuery();
            }

            foreach (var t in baza.Timovi)
            {
                using (var cmd = new SqlCommand(
                    "INSERT INTO Tim (Naziv, Bodovi, Pobede, Porazi, RazlikaRundi) VALUES (@n, @b, @p, @po, @rr)", con, tx))
                {
                    cmd.Parameters.AddWithValue("@n", t.Naziv);
                    cmd.Parameters.AddWithValue("@b", t.Bodovi);
                    cmd.Parameters.AddWithValue("@p", t.Pobede);
                    cmd.Parameters.AddWithValue("@po", t.Porazi);
                    cmd.Parameters.AddWithValue("@rr", t.RazlikaRundi);
                    cmd.ExecuteNonQuery();
                }

                foreach (var i in t.Igraci)
                {
                    using var cmdI = new SqlCommand(
                        "INSERT INTO Igrac (Nadimak, Ime, Prezime, Uloga, KDA, NazivTima) VALUES (@nad, @ime, @pre, @ulo, @kda, @tim)", con, tx);
                    cmdI.Parameters.AddWithValue("@nad", i.Nadimak);
                    cmdI.Parameters.AddWithValue("@ime", i.Ime);
                    cmdI.Parameters.AddWithValue("@pre", i.Prezime);
                    cmdI.Parameters.AddWithValue("@ulo", i.Uloga);
                    cmdI.Parameters.AddWithValue("@kda", i.KDA);
                    cmdI.Parameters.AddWithValue("@tim", string.IsNullOrWhiteSpace(i.NazivTima) ? t.Naziv : i.NazivTima);
                    cmdI.ExecuteNonQuery();
                }
            }

            foreach (var tr in sacuvaniTreneri)
            {
                using var cmdT = new SqlCommand(
                    "INSERT INTO Trener (Nadimak, Ime, Prezime, GodineIskustva, NazivTima) VALUES (@nad, @ime, @pre, @god, @tim)", con, tx);
                cmdT.Parameters.AddWithValue("@nad", tr.Nadimak);
                cmdT.Parameters.AddWithValue("@ime", tr.Ime);
                cmdT.Parameters.AddWithValue("@pre", tr.Prezime);
                cmdT.Parameters.AddWithValue("@god", tr.GodineIskustva);
                cmdT.Parameters.AddWithValue("@tim", tr.NazivTima);
                cmdT.ExecuteNonQuery();
            }

            foreach (var m in baza.Mecevi)
            {
                using var cmdM = new SqlCommand(
                    @"INSERT INTO Mec (Id, Tip, TimA, TimB, RezultatA, RezultatB, Odigran, Kolo, Faza)
                      VALUES (@id, @tip, @a, @b, @ra, @rb, @od, @kolo, @faza)", con, tx);
                cmdM.Parameters.AddWithValue("@id", m.Id);
                cmdM.Parameters.AddWithValue("@tip", m is EliminacioniMec ? "eliminacioni" : "grupni");
                cmdM.Parameters.AddWithValue("@a", m.TimA);
                cmdM.Parameters.AddWithValue("@b", m.TimB);
                cmdM.Parameters.AddWithValue("@ra", m.RezultatA);
                cmdM.Parameters.AddWithValue("@rb", m.RezultatB);
                cmdM.Parameters.AddWithValue("@od", m.Odigran);
                cmdM.Parameters.AddWithValue("@kolo", m is GrupniMec gm ? gm.Kolo : (object)DBNull.Value);
                cmdM.Parameters.AddWithValue("@faza", m is EliminacioniMec em ? em.Faza : (object)DBNull.Value);
                cmdM.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public List<(Trener Trener, string NazivTima)> VratiTrenere()
        {
            var lista = new List<(Trener, string)>();
            using var con = KreirajKonekciju();
            con.Open();

            using var cmd = new SqlCommand("SELECT Nadimak, Ime, Prezime, GodineIskustva, NazivTima FROM Trener", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var trener = new Trener
                {
                    Nadimak = r.GetString(0),
                    Ime = r.GetString(1),
                    Prezime = r.GetString(2),
                    GodineIskustva = r.GetInt32(3)
                };
                lista.Add((trener, r.GetString(4)));
            }

            return lista;
        }

        public void DodajTrenera(Trener trener, string nazivTima)
        {
            using var con = KreirajKonekciju();
            con.Open();

            using var cmd = new SqlCommand(
                "INSERT INTO Trener (Nadimak, Ime, Prezime, GodineIskustva, NazivTima) VALUES (@nad, @ime, @pre, @god, @tim)", con);
            cmd.Parameters.AddWithValue("@nad", trener.Nadimak);
            cmd.Parameters.AddWithValue("@ime", trener.Ime);
            cmd.Parameters.AddWithValue("@pre", trener.Prezime);
            cmd.Parameters.AddWithValue("@god", trener.GodineIskustva);
            cmd.Parameters.AddWithValue("@tim", nazivTima);
            cmd.ExecuteNonQuery();
        }

        public void ObrisiTrenera(string nadimak)
        {
            using var con = KreirajKonekciju();
            con.Open();

            using var cmd = new SqlCommand("DELETE FROM Trener WHERE Nadimak = @nad", con);
            cmd.Parameters.AddWithValue("@nad", nadimak);
            cmd.ExecuteNonQuery();
        }
        public Korisnik? ProveriKorisnika(string korisnickoIme, string lozinka)
        {
            using var con = KreirajKonekciju();
            con.Open();

            using (var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM Korisnik", con))
            {
                int broj = (int)cmdCheck.ExecuteScalar()!;
                if (broj == 0)
                {
                    using var cmdSeed = new SqlCommand(
                        "INSERT INTO Korisnik (KorisnickoIme, Lozinka, Uloga) VALUES ('admin', 'admin123', 'Admin'), ('gost', 'gost123', 'Gledalac')", con);
                    cmdSeed.ExecuteNonQuery();
                }
            }

            using var cmd = new SqlCommand(
                "SELECT KorisnickoIme, Lozinka, Uloga FROM Korisnik WHERE KorisnickoIme = @user AND Lozinka = @pass", con);
            cmd.Parameters.AddWithValue("@user", korisnickoIme);
            cmd.Parameters.AddWithValue("@pass", lozinka);

            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                string dbUser = r.GetString(0);
                string dbPass = r.GetString(1);
                string dbUloga = r.GetString(2);

                // Ispravka TC-01: strogo poređenje velikih i malih slova za korisničko ime i lozinku
                if (!string.Equals(dbUser, korisnickoIme, StringComparison.Ordinal) ||
                    !string.Equals(dbPass, lozinka, StringComparison.Ordinal))
                    return null;

                return new Korisnik
                {
                    KorisnickoIme = dbUser,
                    Lozinka = dbPass,
                    Uloga = dbUloga
                };
            }

            return null;
        }
        public bool AzurirajKdaIgraca(string nadimak, double noviKda)
        {
            using var con = KreirajKonekciju();
            con.Open();

            using var cmd = new SqlCommand(
                "UPDATE Igrac SET KDA = @kda WHERE Nadimak = @nadimak", con);
            cmd.Parameters.AddWithValue("@kda", noviKda);
            cmd.Parameters.AddWithValue("@nadimak", nadimak);

            return cmd.ExecuteNonQuery() > 0;
        }
        private void InicijalizujTestneTrenere()
        {
            var testTreneri = new[]
            {
                (new Trener { Ime = "Milan", Prezime = "Milić", Nadimak = "CoachM", GodineIskustva = 6 }, "Team Phoenix"),
                (new Trener { Ime = "Petar", Prezime = "Petrović", Nadimak = "PeraCoach", GodineIskustva = 4 }, "Cyber Wolves"),
                (new Trener { Ime = "Ivan", Prezime = "Ivanović", Nadimak = "IvaTact", GodineIskustva = 5 }, "Neon Titans"),
                (new Trener { Ime = "Đorđe", Prezime = "Đorđević", Nadimak = "Djole", GodineIskustva = 3 }, "Shadow Kings")
            };

            foreach (var (trener, tim) in testTreneri)
            {
                DodajTrenera(trener, tim);
            }
        }

        private BazaPodataka KreirajTestnePodatke()
        {
            var baza = new BazaPodataka();
            baza.Timovi.AddRange(new[]
            {
                new Tim
                {
                    Naziv = "Team Phoenix",
                    Igraci = { new Igrac { Ime = "Marko", Prezime = "Marković", Nadimak = "Maki", Uloga = "AWP", KDA = 1.35, NazivTima = "Team Phoenix" } }
                },
                new Tim
                {
                    Naziv = "Cyber Wolves",
                    Igraci = { new Igrac { Ime = "Luka", Prezime = "Lukić", Nadimak = "Wolfy", Uloga = "IGL", KDA = 1.15, NazivTima = "Cyber Wolves" } }
                },
                new Tim
                {
                    Naziv = "Neon Titans",
                    Igraci = { new Igrac { Ime = "Nikola", Prezime = "Nikolić", Nadimak = "Nixa", Uloga = "Rifler", KDA = 1.42, NazivTima = "Neon Titans" } }
                },
                new Tim
                {
                    Naziv = "Shadow Kings",
                    Igraci = { new Igrac { Ime = "Stefan", Prezime = "Stefanović", Nadimak = "Stefa", Uloga = "Support", KDA = 1.05, NazivTima = "Shadow Kings" } }
                }
            });
            return baza;
        }
    }
}