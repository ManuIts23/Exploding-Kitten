using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Exploding: Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.esploding_1, Properties.Resources.esploding_2, Properties.Resources.esploding_3, Properties.Resources.esploding_4 };
        private Random rnd = new Random();
        public Exploding() : base("Exploding", "Esplode e termina il gioco", false, null)
        {
            Fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public override void Effetto(Gioco g)
        {
            
        }
    }
}
