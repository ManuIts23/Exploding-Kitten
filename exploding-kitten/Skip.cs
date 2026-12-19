using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Skip:Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.skip_1, Properties.Resources.skip_2, Properties.Resources.skip_3, Properties.Resources.skip_4 };
        private Random rnd = new Random();
        public Skip() : base("Skip", "Salta il turno attuale", true, null)
        {
            fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public override void Effetto(Gioco g)
        {
            g.Player.TurnDaFare = g.Player.TurnDaFare-1;
            if (g.Player.TurnDaFare <= 0)
                g.TurnoSuc();
        }
    }
}
