using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05
{
    internal class Osoba
    {
        private string jmeno;
        private DateTime narozeni;
        private string narodnost;

        public string Jmeno
        {
            get => jmeno;

            set
            {
                string[] j = value.Split(' ');
                int delka = j[0].Length;
                jmeno = j[0].Substring(0, 1).ToUpper() + j[0].Substring(1, delka - 1) + " " + j[1].ToUpper();
            }
        }

        public DateTime DatumNarozeni
        {
            get => narozeni;

            set
            {
                TimeSpan rozdil = DateTime.Now - value;
                int r = rozdil.Days;
                if (r < 0)
                {
                    MessageBox.Show("budouci datum!", "no to asi ne bro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    narozeni = value;
                }
            }
        }

        public Osoba(string n)
        {
            narodnost = n;
        }
        
        public Osoba(string j, DateTime nar, string n)
        {
            Jmeno = j;
            DatumNarozeni = nar;
            narodnost = n;
        }

        public string ZjistiNarodnost(string narodnost)
        {
            return narodnost;
        }

        public override string ToString()
        {
            return $"jmeno je: {Jmeno}\n" +
                $"narodnost: {narodnost}\n" +
                $"narozeni: {DatumNarozeni}";
        }
    }
}
