using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Korisnik
    {
        public string KorisnickoIme { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public string Uloga { get; set; } = "Gledalac";
    }
}