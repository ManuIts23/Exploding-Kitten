using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExplodingKitten
{
    internal class Gioco
    {
        private Image[] icone = new Image[]{Properties.Resources.icona_01, Properties.Resources.icona_02,Properties.Resources.icona_03, Properties.Resources.icona_04, Properties.Resources.icona_05, Properties.Resources.icona_06,Properties.Resources.icona_07, Properties.Resources.icona_08,Properties.Resources.icona_09, Properties.Resources.icona_10,Properties.Resources.icona_11, Properties.Resources.icona_12,Properties.Resources.icona_13, Properties.Resources.icona_14,Properties.Resources.icona_15, Properties.Resources.icona_16,Properties.Resources.icona_17, Properties.Resources.icona_18};
        private Player[] players;
        public Player[] PlayerTutti { get { return players; } }
        public Player Player { get { return players[playAttuale]; }  }
        private int playAttuale=0;
        public int PlayAttuale {  get { return playAttuale; }set { playAttuale += value; } }
        private Carta cartaGiocata;
        public Carta CartaGiocata { get { return cartaGiocata; } set{ cartaGiocata = value; } }
        private DeckBase mazzo;
        public DeckBase Mazzo { get { return mazzo; } }
        public Carta[] MazzoCarte { get { return mazzo.Mazzo; } }
        public Gioco(int gioc)
        {
            Random rnd = new Random();
            players = new Player[gioc];
            for(int i = 0; i < gioc; i++)
            {
                Player a = new Player(icone[rnd.Next(0,icone.Length-3)+i]);
                players[i] = a;
            }
            mazzo = new DeckBase(gioc);
            playAttuale = 0;

        }
        public Gioco()
        {
            Random rnd = new Random();
            players = new Player[4];
            for (int i = 0; i < 4; i++)
            {
                Player a = new Player(icone[rnd.Next(0, icone.Length - 3) + i]);
                players[i] = a;
            }
            mazzo = new DeckBase(4);
            playAttuale = 0;
        }

        public void Start()
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < players.Length; j++)
                {
                    players[j].PescaSenzaTurn(mazzo.Rimuovi());
                }
            }
            for(int i = 0; i < players.Length; i++)
            {
                Defuse d = new Defuse();
                players[i].PescaSenzaTurn(d);
            }
            mazzo.Inizializza();
            Player.TurnDaFare = 1;
        }
        public Carta Pesca()
        {
            Carta c = mazzo.Rimuovi();
            Player.Pesca(c);

            ControlloExpl();

            if(Player.TurnDaFare<=0||!Player.Vivo)
            TurnoSuc();
            return c;
        }

        public void TurnoSuc()
        {
            playAttuale ++;

            if (playAttuale % players.Length == 0)
                playAttuale = 0;
            
            if (!Player.Vivo)
            {
                 TurnoSuc();
            }
            else
            Player.TurnDaFare = 1;
        }
        public bool ControlloExpl()
        {
            Carta e;
            for (int i = 0; i < Player.Mano.Length; i++)
            {
                if (Player.Mano[i] is Exploding)
                {
                    e = Player.Mano[i];
                    Player.Gioca(i);
                    Player.Vivo = false;
                    for (int j = 0; j < Player.Mano.Length; j++)
                    {
                        if (Player.Mano[j] is Defuse)
                        {
                            FormAppoggio p = new FormAppoggio(this, "Defuse");
                            p.ShowDialog();
                            mazzo.Aggiungi(e, p.GetDove());
                            p.Dispose();
                            Player.Gioca(j);

                            Player.Vivo = true;
                            return false;
                        }
                        
                    }

                }

            }
            return true;
        }
    }
}
