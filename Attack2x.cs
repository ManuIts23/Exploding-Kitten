using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Attack2x : Carta
    {
        private Image[] arrFront = new Image[4] { Properties.Resources.Attack2x_1, Properties.Resources.Attack2x_2, Properties.Resources.Attack2x_3, Properties.Resources.Attack2x_4 };
        private Random rnd = new Random();
        public Attack2x() : base("Attacco 2x", "Raddoppia il numero di turni del giocatore successivo", true, null)
        {
            fronte = arrFront[rnd.Next(0, arrFront.Length)];
        }
        public override void Effetto(Gioco g)
        {
            Player p1 = g.Player;
            Player p2;

            if (g.PlayAttuale ==3)
            {
                p2 = g.PlayerTutti[0];
                g.PlayAttuale = -3;
            }
            else
            { p2 = g.PlayerTutti[g.PlayAttuale + 1]; 
                g.PlayAttuale =1;
            }

            p2.TurnDaFare = p1.TurnDaFare * 2;
            p1.TurnDaFare = 0;
            
        }
    }
}
