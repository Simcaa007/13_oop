using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        Žárovka zarovka = new Žárovka(60);

        private void button1_Click(object sender, EventArgs e)
        {

            MessageBox.Show(zarovka.ToString());

            zarovka.Rozsvit();
            MessageBox.Show(zarovka.ToString());

        }

        private void button2_Click(object sender, EventArgs e)
        {

            zarovka.Zhasni();
            MessageBox.Show(zarovka.ToString());
        }
    }
}
