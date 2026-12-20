using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CreateRectangle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AreaCalculation rectangle = new AreaCalculation();
            rectangle.a = Convert.ToInt32(textBox1.Text);
            rectangle.b = Convert.ToInt32(textBox2.Text);
            textBox3.Text = rectangle.area().ToString();
        }
    }
}
