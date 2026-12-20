using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_Crafters_project2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        List<TV> tvList = new List<TV>();
        List<Fridge> fridgeList = new List<Fridge>();
        List<Stove> stoveList = new List<Stove>();

        string choice = "";

        private void LoadProducts()
        {
            tvList.Clear();
            fridgeList.Clear();
            stoveList.Clear();

            if (File.Exists("Products.txt") == false)
            {
                MessageBox.Show("This file could not be found.");
                return;
            }

            try
            {
                FileStream fs = new FileStream("Products.txt", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] str = line.Split(';');

                    if (str.Length != 8)
                    {
                        continue;   
                    }
                    
                    if (str[0] == "TV")
                    {
                        TV tv = new TV(str[1], str[2], str[3],Convert.ToDouble (str[4]),
                                       Convert.ToInt32(str[5]), Convert.ToInt32(str[6]), Convert.ToBoolean (str[7]));
                        tvList.Add(tv);
                    }
                    else if (str[0] == "Fridge")
                    {
                        Fridge fridge = new Fridge(str[1], str[2], str[3], Convert.ToDouble(str[4]),
                                                   Convert.ToInt32(str[5]), Convert.ToInt32(str[6]), Convert.ToInt32(str[7]));
                        fridgeList.Add(fridge);
                    }
                    else if (str[0] == "Stove")
                    {
                        Stove stove = new Stove(str[1], str[2], str[3], Convert.ToDouble(str[4]),
                                                Convert.ToInt32(str[5]), Convert.ToBoolean(str[6]), Convert.ToBoolean(str[7]));
                        stoveList.Add(stove);
                    }
                    
                }

                sr.Close();
                fs.Close();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read the products file: " + ex.Message);
            }
        }

        private void btnshow_Click(object sender, EventArgs e)
        {
            if (cmbtype2.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose a type.");
                return;
            }

            LoadProducts();

            listBox1.Items.Clear();
            
            choice = cmbtype2.Text;

            if (choice == "TV")
            {
                for (int i = 0; i < tvList.Count; i++)
                {
                    listBox1.Items.Add(tvList[i].Brand + ": " + tvList[i].Model);
                }
            }
            else if (choice == "Fridge")
            {
                for (int i = 0; i < fridgeList.Count; i++)
                {
                    listBox1.Items.Add(fridgeList[i].Brand + ": " + fridgeList[i].Model);
                }
            }
            else if (choice == "Stove")
            {
                for (int i = 0; i < stoveList.Count; i++)
                {
                    listBox1.Items.Add(stoveList[i].Brand + ": " + stoveList[i].Model);
                }
            }

            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("There are no products of this type.");
            }
        }

         private void btnshowinfo_Click(object sender, EventArgs e)
        {
            int item = listBox1.SelectedIndex;

            if (item == -1)
            {
                MessageBox.Show("Please select a product from the list.");
                return;
            }

            if (choice == "TV")
            {
                label2.Text = tvList[item].Getdata();
                label3.Text = tvList[item].Gettv();
            }
            else if (choice == "Fridge")
            {
                label2.Text = fridgeList[item].Getdata();
                label3.Text = fridgeList[item].Getfridge();
            }
            else if (choice == "Stove")
            {
                label2.Text = stoveList[item].Getdata();
                label3.Text = stoveList[item].Getstove();
            }
        }
        private void btnmainmenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
