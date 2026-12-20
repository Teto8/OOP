using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace randomcodegenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Age_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                CodeGeneration cg = new CodeGeneration();
                cg.name = txtName.Text;
                cg.surname = txtSurname.Text;
                cg.age = (int)nudAge.Value;
                cg.status = rbMarried.Checked;
                cg.gender = rbBoy.Checked;

                MessageBox.Show("Now you will see the code", "Code message"
                    , MessageBoxButtons.YesNoCancel
                    , MessageBoxIcon.Information
                    , MessageBoxDefaultButton.Button3
                    , MessageBoxOptions.RightAlign);

                txtCode.Text = cg.code();
            }
            catch(Exception ex)
            {
                MessageBox.Show("the problem is"+ex.Message);
                //txtCodetext = ex.Message;
            }
        }

        private void gbStatus_Enter(object sender, EventArgs e)
        {

        }
    }
}
