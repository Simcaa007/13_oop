using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string jmeno = textBox1.Text;
            Osoba o = new Osoba(jmeno, new DateTime(2027,5,25), "ceska");
            Osoba kok = new Osoba("kok");

            MessageBox.Show(o.ToString() + "\n\n " + kok.ToString());
        }
    }
}
