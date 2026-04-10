using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Stroj_Času s;

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(s.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime presun = dateTimePicker1.Value;

            s.ProvedServis();
            s.Cestuj(presun);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            s = new Stroj_Času("5aZ§§6nA");
        }
    }
}
