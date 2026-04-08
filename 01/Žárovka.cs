using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01
{
    internal class Žárovka
    {
        private int p;
        private bool sv;
        private DateTime okamzikRozsviceni;
        private TimeSpan dobaSviceni = TimeSpan.Zero;

        public int Prikon
        {
            get => p;
            set
            {
                if (value > 0 && value <= 200)
                {
                    p = value;
                }
                else
                {
                    p = 40;
                }
            }
        }

        public bool Sviti { get; private set; } = false;

        public Žárovka(int p)
        {
            Prikon = p;
        }

        public void Rozsvit()
        {
            if (!Sviti)
            {
                Sviti = true;
                okamzikRozsviceni = DateTime.Now;
            }
        }

        public void Zhasni()
        {
            if (Sviti)
            {
                Sviti = false;
                dobaSviceni += DateTime.Now - okamzikRozsviceni;
            }
        }

        public TimeSpan KolikNasviceno()
        {
            if (Sviti)
            {
                return dobaSviceni + (DateTime.Now - okamzikRozsviceni);
            }
            return dobaSviceni;
        }

        public double CelkovaEnergie()
        {
            return Prikon * KolikNasviceno().TotalSeconds;
        }

        public override string ToString()
        {
            string stav = Sviti ? "sviti" : "nesviti";
            return $"Zarovka: {stav}, prikon: {Prikon}, " +
                $"nasviceno: {KolikNasviceno().TotalSeconds:F2} s, " +
                $"celkova energie: {CelkovaEnergie():F2} Ws";
        }
    }
}
