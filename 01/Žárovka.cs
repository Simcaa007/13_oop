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

        public bool Sviti { get => false; }
    }
}
