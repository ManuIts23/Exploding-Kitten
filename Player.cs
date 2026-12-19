using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Player
    {
        private Image icona;
        public Image Icona { get {return icona; } }
        private Carta[] mano;
        public Carta[] Mano { get { return mano; } }
        private int turnDaFare;
        public int TurnDaFare { get { return turnDaFare; } set { turnDaFare = value; } }
        private bool vivo;
        public bool Vivo { get { return vivo; } set { vivo = value; } }
        private int carte;
        public Player(Image icona)
        {
            this.icona = icona;
            mano = new Carta[0];
            turnDaFare = 0;
            vivo = true;
            carte = 0;
        }
        public void PescaSenzaTurn(Carta c)
        {
            Array.Resize(ref mano, mano.Length + 1);
            mano[carte] = c;
            carte++;

            Ordina();
        }
        public void Pesca(Carta c)
        {
            Array.Resize(ref mano, mano.Length + 1);
            mano[carte] = c;
            carte++;
            turnDaFare--;

            Ordina();
        }

        public Carta Gioca(int n)
        {
            Carta c = mano[n];
            mano[n] = null;
            Ordina();
            carte--;
            Array.Resize(ref mano, mano.Length - 1);
            return c;
        }
        public bool Gioca(Carta c)
        {
            bool fatto = true;
            for (int i = 0; i < Mano.Length && fatto; i++)
            {
                if (Mano[i] == c)
                {
                    fatto = false;
                    mano[i] = null;
                    Ordina();
                    carte--;
                    Array.Resize(ref mano, mano.Length - 1);
                }
            }
            return fatto;
        }
        private void Ordina()
        {
            //Array.Sort(mano);

            bool scambiato;
            int fine = mano.Length - 1;
            for(int i = 0; i < fine; i++)
            {
                if (mano[i] == null)
                {
                    Carta temp = mano[i];
                    mano[i] = mano[i + 1];
                    mano[i + 1] = temp;
                }
            }

            do
            {
                scambiato = false;
                for (int i = 0; i < fine; i++)
                {
                    if (mano[i] != null && mano[i + 1] != null) 
                    if (mano[i].Nome.ToLower().CompareTo(mano[i + 1].Nome.ToLower()) > 0)
                    {
                        Carta temp = mano[i];
                        mano[i] = mano[i + 1];
                        mano[i + 1] = temp;
                        scambiato = true;
                    }
                }
                fine--;
            } while (scambiato);
        }
        public bool Cerca(Carta c)
        {
            bool trovato = false;

            for (int i = 0;i<mano.Length;i++)
            {
                if (mano[i].GetType()==c.GetType())
                {
                    Gioca(i);
                    trovato = true;
                }
            }
            return trovato;
        }
    }
}
