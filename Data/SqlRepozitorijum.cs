using Models;
using System;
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

            return baza;
        }

        public void Sacuvaj(BazaPodataka baza)
        {
            using var con = KreirajKonekciju();
            con.Open();
            using var tx = con.BeginTransaction();

            using (var del = new SqlCommand("DELETE FROM Igrac; DELETE FROM Tim;", con, tx))
                del.ExecuteNonQuery();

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

            tx.Commit();
        }
    }
}
