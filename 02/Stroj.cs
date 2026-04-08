using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Stroj
    {
        private string kod = "";
        private DateTime datumVyroby;
        private DateTime posledniServis;

        public string KodStroje 
        {
            get => kod; 
            set 
            {
                if (value.Length >= 6)
                {
                    kod = value.Substring(0, 3) + "-" + value.Substring(3, 3);
                }
                else
                {
                    switch (value.Length)
                    {
                        case 0: kod = "xxx-xxx"; break;
                        case 1: kod = value + "xx-xxx"; break;
                        case 2: kod = value + "x-xxx"; break;
                        case 3: kod = value + "-xxx"; break;
                        case 4: kod = value.Substring(0,3) + "-" + value.Substring(3,1) + "xx"; break;
                        case 5: kod = value.Substring(0, 3) + "-" + value.Substring(3, 2) + "x"; break;
                    }
                }
            }
        }

        public Stroj(string kod, DateTime datumVyroby, DateTime posledniServis)
        {
            this.kod = kod;
            this.datumVyroby = datumVyroby;
            this.posledniServis = posledniServis;
        }

        public bool ProvedServis()
        {
            TimeSpan rozdil = DateTime.Now - posledniServis;
            int pocetDnu = rozdil.Days;
            if (pocetDnu >= 90)
            {
                posledniServis = DateTime.Now;
                return true;
            }
            else
            {
                return false;
            }
        }

        public override string ToString()
        {
            TimeSpan rozdil = DateTime.Now - posledniServis;
            int pocetDnu = rozdil.Days;
            return $"Kod stroje: {KodStroje}\n" +
                $"datum vyroby: {datumVyroby}\n" +
                $"servis: {(ProvedServis() ? "Provedte servis!!" : $"Servis bude za {pocetDnu} dnu")}";
        }
    }
}
