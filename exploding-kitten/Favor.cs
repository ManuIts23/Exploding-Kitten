using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExplodingKitten
{
    internal class Favor:Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.favor_1, Properties.Resources.favor_2, Properties.Resources.favor_3, Properties.Resources.favor_4 };
        private Random rnd = new Random();
        Carta favor;
        public Favor() : base("Favor", "Chiedi ad un giocatore di darti una carta a sua scelta", true, null)
        {
            fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public override void Effetto(Gioco g)
        {
            FormAppoggio p = new FormAppoggio(g, "favore");
            p.ShowDialog();
            favor = p.GetCarta();
            p.Dispose();
            g.Player.PescaSenzaTurn(favor);
        }
    }
}
