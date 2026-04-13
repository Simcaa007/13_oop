using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06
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
            string prijmeni = textBox2.Text;
            DateTime datum = dateTimePicker1.Value;
            int znamka = int.Parse(textBox3.Text);

            Student s = new Student(jmeno, prijmeni, datum);
            s.Znamka = znamka;

            MessageBox.Show(s.ToString());
        }
    }
}
