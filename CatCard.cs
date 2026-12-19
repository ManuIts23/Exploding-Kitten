using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExplodingKitten
{
    internal class CatCard:Carta
    {
        private Image[] arrFront = new Image[5] { Properties.Resources.barbagatto, Properties.Resources.gattobaleno, Properties.Resources.gattomelone, Properties.Resources.patagatto,  Properties.Resources.schrödinger };
        private int tipo;
        public int Tipo { get { return tipo; } set { if (value >= 1 && value <= 5) tipo = value; else tipo = 1; } }
        public CatCard(int tipo) : base("CatCard", "Effeti diverti in base a quante ne giochi", true, null)
        {
            Tipo = tipo;
            switch (Tipo) 
            {
                case 1:
                    Fronte = arrFront[0];
                    Nome = "BarbaGatto"; break;
                case 2:
                    Fronte = arrFront[1];
                    Nome = "GattoBaleno"; break;
                case 3:
                    Fronte = arrFront[2];
                    Nome = "GattoMelone"; break;
                case 4:
                    Fronte = arrFront[3];
                    Nome = "PataGatto"; break;
                case 5:
                    Fronte = arrFront[4];
                    Nome = "Gatto di Schrödinger"; break;
                default:
                    Fronte = arrFront[0];
                    Nome = "BarbaGatto"; break;
            }
        }
        public Carta Effetto(Gioco g, CheckBox[] tags, int n)
        {
            if (n == 2)
            {
                Player pla = g.Player;
                for (int i = tags.Length-1; i >=0; i--)
                {
                    if (tags[i].Checked) pla.Gioca(i);
                }
                FormAppoggio p = new FormAppoggio(g,"gatto2");
  
                p.ShowDialog();
                Carta cartaccia = p.GetCarta();
                p.Dispose();

                g.Player.PescaSenzaTurn(cartaccia);
                return cartaccia;
            }
            else if (n == 3)
            {
                Player pla = g.Player;
                for (int i = tags.Length - 1; i >= 0; i--)
                {
                    if (tags[i].Checked) pla.Gioca(i);
                }
                FormAppoggio p = new FormAppoggio(g, "gatto3");
                p.ShowDialog();
                Carta cartaccia = p.GetCarta();
                p.Dispose();
                return cartaccia;
            }
            return null;
        }
    }
}