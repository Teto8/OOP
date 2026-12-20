using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatrixCalculation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void clk(object s,EventArgs e)
        {
            //  txtrow.Text = "10";
             Random r = new Random();
             for(int i = 0; i < 3; i++)
             {
                 for(int j = 0; j < 3; j++)
                 {
                     txtmatrixA[i,j].Text=r.Next(0, 20).ToString();
                     txtmatrixB[i, j].Text = r.Next(0, 20).ToString();

                     txtmatrixC[i, j].Text =(Convert.ToInt32( txtmatrixA[i, j].Text) +
                        Convert.ToInt32( txtmatrixB[i, j].Text)).ToString();
                 }
             }

             Label lbl = new Label();

             lbl.AutoSize = true;
             lbl.Location = new System.Drawing.Point(600,600);
             lbl.Name = "label1";
             lbl.Size = new System.Drawing.Size(41, 60);
             lbl.TabIndex = 3;
             lbl.Text = "Thank you";
             this.Controls.Add(lbl);
             

        }
    }
}
