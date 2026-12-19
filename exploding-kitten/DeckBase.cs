using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class DeckBase
    {
        private int player;
        public int Player { get { return player; } set { if (value >= 2) player = value; else player = 2; } }
        public string Tipi { get { return "Defuse,Attack2x,Skip,Shuffle,Favor,SeeTheFuture,Nope,,GattoBaleno,GattoMelone,PataGatto,Gatto di Schrödinger,BarbaGatto"; } }
        private Carta[] mazzo;
        public Carta[] Mazzo { get { return mazzo; } } 
        private int carteTot;
        public int CarteTot { get { return carteTot; } }
        private int carteEx;
        public int CarteEx { get 
            {
                carteEx = 0;
                for (int i = 0; i < mazzo.Length; i++)
                    if (mazzo[i] is Exploding)
                        carteEx++;
                return carteEx;
            }  

        }
        public DeckBase(int player)
        {
            Player = player;
            mazzo = new Carta[47+player];
            for (int i = 0; i < 36; i++)
            {
                Attack2x a = new Attack2x();
                mazzo[i] = a;
                Skip s = new Skip();
                mazzo[++i] = s;
                Shuffle sh = new Shuffle();
                mazzo[++i] = sh;
                Favor fa = new Favor();
                mazzo[++i] = fa;
                for (int j = 1; j < 6; j++)
                {
                    CatCard cat = new CatCard(j);
                    mazzo[++i] = cat;
                }
                carteTot += 9;
            }

            int p = RicercaNull();
            for (int i = p; i < p + 10; i++)
            {
                Nope n = new Nope();
                mazzo[i] = n;
                SeeFuture sf = new SeeFuture();
                mazzo[++i] = sf;
                carteTot +=2;
            }
            Mescola();
        }
        public virtual void Inizializza()
        {
            int p = RicercaNull();
            for (int i = p; i < p + Player - 1; i++)
            {
                Exploding n = new Exploding();
                mazzo[i] = n;
                carteTot++;
            }
            p = RicercaNull();
            int pp = 0;
            if (player == 2) pp = 2; else if (player == 3) pp = 2; else if (player == 4) pp = 2; else if (player == 5) pp = 1;
            for (int i = p; i < p + pp; i++)
            {
                Defuse n = new Defuse();
                mazzo[i] = n;
                carteTot++;
            }
            Mescola();
        }
        private int RicercaNull()
        {
            for (int i = 0; i < mazzo.Length - 1; i++)
            {
                if (mazzo[i] == null) return i;
            }
            return mazzo.Length;
        }
        public Carta Rimuovi()
        {
            Carta n = mazzo[0];
            mazzo[0] = null;

            for(int i = 0; i < mazzo.Length - 1; i++)
            {
                mazzo[i] = mazzo[i + 1];
            }
            Array.Resize(ref mazzo,mazzo.Length-1);

            carteTot--;
            return n;
        }
         public void Aggiungi(Carta c,int n)
        {
            Array.Resize(ref mazzo, mazzo.Length + 1);

            for (int i = mazzo.Length-1; i >n; i--)
            {

                mazzo[i] = mazzo[i - 1];


            }
            carteTot++;
            mazzo[n] = c;
        }
        public void Mescola()
        {
            Random rnd = new Random();
            Carta temp;
            int n = RicercaNull();

            for (int i = n - 1; i > 0; i--)
            {
                int j = rnd.Next(0, i + 1);

                temp = mazzo[i];
                mazzo[i] = mazzo[j];
                mazzo[j] = temp;
            }
        }
    }
}
