using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKitten
{
    internal class Carta
    {
        protected string nome;
        public string Nome{ get { return nome; } set { nome = value; } }
        protected int id;
        public int Id { get { return id; } }
        static int MatriceId;
        protected string descrizione;
        public string Descrizione { get { return descrizione; } set { descrizione = value; } }
        protected bool giocabile;
        public bool Giocabile { get { return giocabile; } set { giocabile = value; } }
        protected Image retro = Properties.Resources.retro;
        protected Image fronte = null;
        public Image Retro { get { return retro; } }
        public Image Fronte { get { return fronte; } set { fronte = value; } }

        static Carta()
        {
            MatriceId = 100;
        }
        public Carta()
        {
            id = ++MatriceId;
   
            Nome = "VUOTA";
            Descrizione = "Carta vuota";
            Giocabile = false;
        }
        public Carta(string nome, string descrizione, bool giocabile, Image fronte)
        {
            id = ++MatriceId;

            Nome = nome;
            Descrizione = descrizione;
            Giocabile = giocabile;
            Fronte = fronte;
        }
        public virtual void Effetto(Gioco g)
        {
            
        }
        public override string ToString()
        {
            return $"{nome}\n{descrizione}";
        }
    }
}
