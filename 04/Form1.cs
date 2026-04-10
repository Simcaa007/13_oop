using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04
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
            DateTime datum = dateTimePicker1.Value;
            Zamestnanec simona = new Zamestnanec(jmeno, datum);

            simona.ZkusebniDoba();
            MessageBox.Show(simona.ToString());
        }
    }
}
