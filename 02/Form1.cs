using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Stroj s;

        private void button1_Click(object sender, EventArgs e)
        {
            s = new Stroj("154fff", new DateTime(2010, 6, 12), new DateTime(2025, 1, 12));


            MessageBox.Show(s.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            s.ProvedServis();
            s = new Stroj("154fff", new DateTime(2010, 6, 12), DateTime.Now);

            MessageBox.Show(s.ToString());

        }
    }
}
