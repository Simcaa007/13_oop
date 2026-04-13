using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06
{
    internal class Student
    {
        private string jmeno;
        private string prijmeni;
        private DateTime narozen;
        private int znamka;
        
        public int Znamka
        {
            get => znamka;

            set
            {
                if (value < 1 || value > 5)
                {
                    znamka = 0;
                    MessageBox.Show("Neprobehla klasifikace!", "problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    znamka = value;
                }
            }
        }

        public Student(string j, string p, DateTime n)
        {
            jmeno = j;
            prijmeni = p;
            narozen = n;
        }

        public bool Sleva()
        {
            TimeSpan rozdil = DateTime.Now - narozen;
            int r = rozdil.Days / 365;
            if (r < 26)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override string ToString()
        {
            return $"Student {jmeno} {prijmeni} narozen/a {narozen}.\n" +
                $"Jeho/jeji znamka je {Znamka} a {(Sleva() ? "má narok na slevu" : "nema narok na slevu")}";
        }
    }
}
