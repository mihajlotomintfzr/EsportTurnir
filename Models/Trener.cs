using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Trener : Ucesnik
    {
        public int GodineIskustva { get; set; }

        public override string PrikaziInfo() => $"[Trener] {Nadimak} ({GodineIskustva} god. isk.)";
    }
}