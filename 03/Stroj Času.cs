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

        public Stroj_Času(string k, DateTime vyskyt)
        {
            KodStroje = k;
            this.posledniVyskyt = vyskyt;
        }



        public override string ToString()
        {
            return $"kod je {KodStroje}";
        }
    }
}
