using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertersPracticeMauiApp.Data
{
    public class Ksiazka
    {
        public string Tytul { get; set; }

        public bool Dostepna { get; set; }

        public Ksiazka(string tytul, bool dostepna)
        {
            Tytul = tytul;
            Dostepna = dostepna;
        }
    }
}
