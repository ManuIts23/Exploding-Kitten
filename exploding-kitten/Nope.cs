using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Nope : Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.nope_1, Properties.Resources.nope_2, Properties.Resources.nope_3, Properties.Resources.nope_4 };
        private Random rnd = new Random();
        public Nope() : base("Nope", "Annulla l'effetto della carta giocata", false, null)
        {
            Fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public  string Effetto()
        {
            return "NOPE";
        }
    }
}

