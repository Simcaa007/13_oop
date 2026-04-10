using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04
{
    internal class Zamestnanec
    {
        private string jmeno;
        private DateTime datumNastupu;

        public Zamestnanec(string j, DateTime datumNastupu)
        {
            this.Jmeno = j;
            this.datumNastupu = datumNastupu;
        }

        public string Jmeno
        {
            get => jmeno;
            set
            {
                string[] pole = value.Split(' ');
                int delka = pole[0].Length;

                this.jmeno = pole[0].Substring(0, 1).ToUpper() + pole[0].Substring(1, delka - 1).ToLower() + " " + pole[1].ToUpper();
            }
        }

        public bool ZkusebniDoba()
        {
            TimeSpan rozdil = DateTime.Now - datumNastupu;
            int r = rozdil.Days;
            if (r >= 90)
            {
                return false;
            }
            else return true;
        }

        public bool Bonusy()
        {
            TimeSpan rozdil = DateTime.Now - datumNastupu;
            int r = rozdil.Days / 365;
            if (r >= 10)
            {
                return true;
            }
            else return false;
        }
        

        public override string ToString()
        {
            return $"vase jmeno: {Jmeno}\n" +
                $"zkusebni doba: {(ZkusebniDoba() ? "ano, je ve zkusebni dobe" : "ne, neni ve zkusebni dobe")}\n" +
                $"bonusy: {(Bonusy() ? "ma narok na bonusy" : "nema narok na bonusy")}";
        }
    }
}
