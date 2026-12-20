using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Code_Crafters_project2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        string producttype;
        string productId;
        string productmodel;
        string productbrand;
        double productprice;


        private void Reset()
        {
            cmbtype.SelectedIndex = -1;
            txtid.Clear();
            txtmodel.Clear();
            txtbrand.Clear();
            txtprice.Clear();

            txtsize.Clear();
            txttime.Clear();
            chksmart.Checked = false;

            txtcapacity.Clear();
            txtelectricity.Clear();
            txtnoise.Clear();

            txtheaters.Clear();
            chkoven.Checked = false;
            chkgas.Checked = false;

            gbgeneral.Enabled = true;    
            gbTV.Enabled = false;       
            gbfridge.Enabled = false;
            gbstove.Enabled = false;
        }

        
        
        private void btnproceed_Click(object sender, EventArgs e)
        {
            try
            {
                productId = txtid.Text.Trim();
                productmodel = txtmodel.Text.Trim();
                productbrand = txtbrand.Text.Trim();
                producttype = cmbtype.Text;
                productprice = Convert.ToDouble(txtprice.Text);

                if (productId == "" || productmodel == "" || productbrand == "" || producttype == "" || txtprice.Text == "")
                {
                    MessageBox.Show("Type,ID, Model, Brand and price must not be empty.");
                    return;
                }

                if (productprice <= 0)
                {
                    MessageBox.Show("Price must be a number bigger than 0.");
                    return;
                }

                if (cmbtype.SelectedIndex == 0)
                {
                    gbTV.Enabled = true;
                }
                else if (cmbtype.SelectedIndex == 1)
                {
                    gbfridge.Enabled = true;
                }
                else if (cmbtype.SelectedIndex == 2)
                {
                    gbstove.Enabled = true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Could not proceed: " + ex.Message);
            }
        }

        private void btntomenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnaddTV_Click(object sender, EventArgs e)
        {
            try
            {
                bool smart;
                int size = 0;
                int responsetime = 0;

                if (chksmart.Checked == true)
                {
                    smart = true;
                }
                else
                {
                    smart = false;
                }

                if (txtsize.Text == "" || txttime.Text == "")
                {
                    MessageBox.Show("Size and Respond Time must be entered and bigger than 0.");
                    return;
                }
                if (Convert.ToInt32(txtsize.Text) <= 0 || Convert.ToInt32(txttime.Text) <= 0)
                {
                    MessageBox.Show("Size and Respond Time must be bigger than 0.");
                    return;
                }

                size = Convert.ToInt32(txtsize.Text);
                responsetime = Convert.ToInt32(txttime.Text);

                TV tv = new TV(productId, productmodel, productbrand, productprice, size, responsetime, smart);

                FileStream fs = new FileStream("Products.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine(producttype + ";" + productId + ";" + productmodel + ";" + productbrand + ";" + productprice
                     + ";" + tv.Size + ";" + tv.ResponseTime+";"+ tv.Smart);

                sw.Close();
                fs.Close();

                MessageBox.Show("New TV Added to the Products");
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the product: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void btnaddfridge_Click(object sender, EventArgs e)
        {
            try
            {
                int capacity = 0;
                int electricity = 0;
                int noise = 0;

                if (txtcapacity.Text == "" || txtelectricity.Text == "" || txtnoise.Text == "")
                {
                    MessageBox.Show("Capacity, Electricity and Noise must be entered.");
                    return;
                }
                if (Convert.ToInt32(txtcapacity.Text) <= 0 || Convert.ToInt32(txtelectricity.Text) <= 0 || Convert.ToInt32(txtnoise.Text) <= 0)
                {
                    MessageBox.Show("Capacity, Electricity and Noise must be bigger than 0.");
                    return;
                }

                capacity = Convert.ToInt32(txtcapacity.Text);
                electricity = Convert.ToInt32(txtelectricity.Text);
                noise = Convert.ToInt32(txtnoise.Text);

                Fridge fridge = new Fridge(productId, productmodel, productbrand, productprice, capacity, electricity, noise);

                FileStream fs = new FileStream("Products.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine(producttype + ";" + productId + ";" + productmodel + ";" + productbrand + ";" + productprice + ";"
                    + fridge.Capacity + ";" + fridge.Electricity + ";" + fridge.Noise);

                sw.Close();
                fs.Close();
                MessageBox.Show("New fridge Added to the Products");
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the product: " + ex.Message);
            }
        }

        private void btnaddstove_Click(object sender, EventArgs e)
        {
            try
            {
                int heaters;
                bool gas;
                bool oven;

                if (txtheaters.Text == "")
                {
                    MessageBox.Show("Number of heaters must be entered and bigger than 0.");
                    return;
                }

                if (chkoven.Checked == true)
                {
                    oven = true;
                }
                else
                {
                    oven = false;
                }

                if (chkgas.Checked == true)
                {
                    gas = true;
                }
                else
                {
                    gas = false;
                }

                heaters = Convert.ToInt32(txtheaters.Text);
                Stove stove = new Stove(productId, productmodel, productbrand, productprice, heaters, oven, gas);

                FileStream fs = new FileStream("Products.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine(producttype + ";" + productId + ";" + productmodel + ";" + productbrand + ";" + productprice + ";"
                    + stove.NumberOfHeaters + ";" + stove.Oven + ";" + stove.Gas);

                sw.Close();
                fs.Close();

                MessageBox.Show("New Stove Added to the Products");
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the product: " + ex.Message);
            }
        }
    }
}
