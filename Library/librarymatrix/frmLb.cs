using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace librarymatrix
{
    public partial class frmLb : Form
    {
        public frmLb()
        {
            InitializeComponent();
        }

        private void frmLb_Load(object sender, EventArgs e)
        {
            label1.Text = "Welcome" + data.name.ToUpper();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int x = 0;
            Book b = new Book();
            if (txtcode.Text != "") { 
                b.code = txtcode.Text;
                x++;
            }
            if (txtname.Text != "")
            {
                b.name = txtname.Text;
                x++;
            }

            if (txtauthor.Text != "")
            {
                b.author = txtauthor.Text;
                x++;
            }

            if (txtpage.Text != "")
            {
                b.page = Convert.ToInt32(txtpage.Text);
                x++;
            }
            if(rbhorror.Checked) { b.type = Type.horror; }
            if (rbnovel.Checked){ b.type = Type.novel;}
            if (rbscifi.Checked){ b.type = Type.scifi;}
            if (x < 4) MessageBox.Show("you missed a value. check again");

            FileStream fs = new FileStream(data.name+".txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

            sw.WriteLine(b.code + "@" + b.name + "@" + b.author + "@" + b.page + "@" + (int)b.type);
            MessageBox.Show("one book is added");
            txtcode.Clear();
            txtauthor.Clear();
            txtname.Clear();
            txtpage.Clear();
            sw.Close();
            fs.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book b = new Book();
            List<Book> blist = new List<Book>();
            FileStream fs = new FileStream(data.name + ".txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);
            while (!sr.EndOfStream)
            {
                string[] str=sr.ReadLine().Split('@');
                b.code = str[0];
                b.name = str[1];
                b.author = str[2];
                b.page = Convert.ToInt32(str[3]);
                b.type = (Type)Convert.ToInt32(str[4]);
                blist.Add(b);
            }
            sr.Close();
            fs.Close();
            bool flag = false;

            for(int i=0;i<blist.Count;i++)
            {
                if (blist[i].code == txtsearch.Text)
                {
                    flag = true;
                    txtcode.Text=blist[i].code;
                    txtname.Text = blist[i].name;
                    txtauthor.Text = blist[i].author;
                    txtpage.Text = blist[i].page.ToString();
                    switch (blist[i].type)
                    {
                        case Type.novel:rbnovel.Checked = true;break;
                        case Type.horror: rbhorror.Checked = true; break;
                        case Type.scifi: rbscifi.Checked = true; break;
                    }
                }
            }

            if (!flag)  MessageBox.Show("no recoed found!");
            


        }

        private void button2_Click(object sender, EventArgs e)
        {

            string code = txtsearch.Text.Trim();
            string originalFile = data.name + ".txt";
            string tempFile = data.name + "temp.txt";

            if (code == "")
            {
                MessageBox.Show("Write the code of the book in the search box first.");
                
            }

            if (!File.Exists(originalFile))
            {
                MessageBox.Show("No file found!");
              
            }

            try
            {
                bool found = false;

                
                FileStream fs = new FileStream(originalFile, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                FileStream ft = new FileStream(tempFile, FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(ft);

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] parts = line.Split('@');

                    if (parts[0] == code)
                    {
                        found = true;         
                    }
                    else
                    {
                        sw.WriteLine(line);    
                    }
                }
                sw.Close();
                ft.Close();
                sr.Close();
                fs.Close();

                
                FileStream fr = new FileStream(tempFile, FileMode.Open, FileAccess.Read);
                StreamReader srTemp = new StreamReader(fr);
                FileStream fo = new FileStream(originalFile, FileMode.Create, FileAccess.Write);
                StreamWriter swOriginal = new StreamWriter(fo);

                while (!srTemp.EndOfStream)
                {
                    swOriginal.WriteLine(srTemp.ReadLine());
                }
                swOriginal.Close();
                fo.Close();
                srTemp.Close();
                fr.Close();

                
                File.Delete(tempFile);

                if (found)
                {
                    MessageBox.Show("Record deleted.");
                    txtcode.Clear();
                    txtname.Clear();
                    txtauthor.Clear();
                    txtpage.Clear();
                    txtsearch.Clear();
                }
                else
                {
                    MessageBox.Show("No record found with this code!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the record: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bool found = false;
            FileStream fs = new FileStream(data.name+".txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);
            FileStream ft = new FileStream(data.name + "temp.txt", FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(ft);

            while (!sr.EndOfStream)
            {
                
                string line = sr.ReadLine();
                string[] str = line.Split('@');

                if (str[0] != txtsearch.Text)
                {
                    sw.WriteLine(line);
                }
                else
                {
                    found = true;
                    int x = 0;
                    Book b = new Book();
                    if (txtcode.Text != "")
                    {
                        b.code = txtcode.Text;
                        x++;
                    }
                    if (txtname.Text != "")
                    {
                        b.name = txtname.Text;
                        x++;
                    }

                    if (txtauthor.Text != "")
                    {
                        b.author = txtauthor.Text;
                        x++;
                    }

                    if (txtpage.Text != "")
                    {
                        b.page = Convert.ToInt32(txtpage.Text);
                        x++;
                    }
                    if (rbhorror.Checked) { b.type = Type.horror; }
                    if (rbnovel.Checked) { b.type = Type.novel; }
                    if (rbscifi.Checked) { b.type = Type.scifi; }
                    if (x < 4) MessageBox.Show("you missed a value. check again");

                    sw.WriteLine(b.code + "@" + b.name + "@" + b.author + "@" + b.page + "@" + (int)b.type);
                }
            }
            sw.Close();
            ft.Close();
            sr.Close();
            fs.Close();

            FileStream fr = new FileStream(data.name+"temp.txt",FileMode.Open,FileAccess.Read);
            StreamReader se = new StreamReader(fr);
            FileStream fsw = new FileStream(data.name+".txt",FileMode.Create,FileAccess.Write);
            StreamWriter swo = new StreamWriter(fsw);

            while (!se.EndOfStream)
            {
                swo.WriteLine(se.ReadLine());
            }


            swo.Close();
            fsw.Close();
            se.Close();
            fr.Close();

            File.Delete(data.name + "temp.txt");

            if (found)
            {
                MessageBox.Show("Record updated.");
                txtcode.Clear();
                txtname.Clear();
                txtauthor.Clear();
                txtpage.Clear();
                txtsearch.Clear();
            }
            else
            {
                MessageBox.Show("No record found with this code!");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }  
}
