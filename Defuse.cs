using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Defuse:Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.defuse_1, Properties.Resources.defuse_2, Properties.Resources.defuse_3, Properties.Resources.defuse_4 };
        private Random rnd = new Random();
        public Defuse() : base("Defuse", "Annulla l'effetto della bomba", false, null)
        {
            fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public  string Effetto()
        {
            return "DEFU";
        }
    }
}
