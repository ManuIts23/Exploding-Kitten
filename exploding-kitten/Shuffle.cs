using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Shuffle : Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.shuffle_1, Properties.Resources.shuffle_2, Properties.Resources.shuffle_3, Properties.Resources.shuffle_4 };
        private Random rnd = new Random();
        public Shuffle() : base("Shuffle", "Mischia il mazzo", true, null)
        {
            Fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public override void Effetto(Gioco g)
        {
            g.Mazzo.Mescola();
        }
        public Carta[] Effetto(ref Carta[] mazzo)
        {
            Random rnd = new Random();
            Carta temp;

            for (int i = 0; i < 100; i++)
            {
                int n1 = rnd.Next(0, mazzo.Length);
                int n2 = rnd.Next(0, mazzo.Length);
                temp = mazzo[n1];
                mazzo[n1] = mazzo[n2];
                mazzo[n2] = temp;
            }
            return mazzo;
        }
    }
}
