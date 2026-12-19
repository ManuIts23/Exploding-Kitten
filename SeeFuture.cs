using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class SeeFuture:Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.seefuture_1, Properties.Resources.seefuture_2, Properties.Resources.seefuture_3, Properties.Resources.seefuture_4 };
        private Random rnd = new Random();
        public SeeFuture() : base("Vede il futuro", "Vede le prima tre carte del mazzo", true, null)
        {
            fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public override void Effetto(Gioco g)
        {
            FormAppoggio ff = new FormAppoggio(g, "futuro");
            ff.ShowDialog();
            ff.Dispose();
        }
    }
}
