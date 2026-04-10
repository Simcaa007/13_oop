using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03
{
    internal class Stroj_Času
    {
        private string kod = "";
        private DateTime posledniVyskyt;
        private int pocetDnu;
        
        public string KodStroje
        {
            get => kod;
            set
            {
                string s = "";
                foreach (char ch in value)
                {
                    if (ch >= '0' && ch <= '9')
                    {
                        s += ch;
                    }
                    else if (ch >= 'A' && ch <= 'Z')
                    {
                        s += ch;
                    }
                    else if (ch >= 'a' && ch <= 'z')
                    {
                        s += (char)(ch - 32);
                    }
                }
                kod = s;
            }
        }

        public Stroj_Času(string k)
        {
            KodStroje = k;
            this.posledniVyskyt = DateTime.Now;
        }

        public void Cestuj(DateTime presun)
        {
            posledniVyskyt = presun;
            TimeSpan vypocet = DateTime.Now - posledniVyskyt;
            int dny = vypocet.Days;
            if (dny < 0)
            {
                dny = dny * (-1);
            }
            pocetDnu += dny;
        }

        public bool ProvedServis()
        {
            if (pocetDnu > 10000)
            {
                pocetDnu = 0;
                return true;
            }
            else return false;
        }

        public override string ToString()
        {
            return $"kod je {KodStroje}\n" +
                $"procestovane dny: {pocetDnu}\n" +
                $"posledni vyskyt {posledniVyskyt}\n" +
                $"{(ProvedServis() ? "Servis byl proveden" : "Servis byl odlozen")}";
        }
    }
}
