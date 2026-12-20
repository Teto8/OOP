using System.Windows.Forms;
using System.Drawing;

namespace MatrixCalculation
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            for(int i = 0; i < 3; i++){
                for(int j = 0;j < 3; j++)
                {
                   this.txtmatrixA[i, j] = new TextBox();
                   this.txtmatrixB[i, j] = new TextBox();
                   this.txtmatrixC[i, j] = new TextBox();

                }

            }
            this.button1 = new Button();
            this.SuspendLayout();
            // 
            // textBox1
            // 

            for(int i = 0; i < 3; i++)
            {
                for(int j = 0;j< 3; j++){
                    this.txtmatrixA[i,j].BackColor =Color.FromArgb(255,255,150);
                    this.txtmatrixA[i, j].Location = new Point(40+(50*i), 120+(50*j));
                    this.txtmatrixA[i, j].Multiline = true;
                    this.txtmatrixA[i, j].Name = "txtmatrixA"+i+j;
                    this.txtmatrixA[i, j].Size = new Size(50, 50);
                    this.txtmatrixA[i, j].TabIndex = 0;
                    this.txtmatrixA[i, j].Click += clk;

                    this.txtmatrixB[i, j].BackColor = Color.FromArgb(255,150,255);
                    this.txtmatrixB[i, j].Location = new Point(40 + (50 * i), 300 + (50 * j));
                    this.txtmatrixB[i, j].Multiline = true;
                    this.txtmatrixB[i, j].Name = "txtmatrixB" + i + j;
                    this.txtmatrixB[i, j].Size = new Size(50, 50);
                    this.txtmatrixB[i, j].TabIndex = 0;
                    this.txtmatrixB[i, j].Click += clk;

                    this.txtmatrixC[i, j].BackColor = Color.FromArgb(150,255,255);
                    this.txtmatrixC[i, j].Location = new Point(225 + (50 * i), 225 + (50 * j));
                    this.txtmatrixC[i, j].Multiline = true;
                    this.txtmatrixC[i, j].Name = "txtmatrixC" + i + j;
                    this.txtmatrixC[i, j].Size = new Size(50, 50);
                    this.txtmatrixC[i, j].TabIndex = 0;
                    this.txtmatrixC[i, j].Click += clk;
                }
            }
            
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(35, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(555, 30);
            this.button1.TabIndex = 1;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = true;

            this.button1.Click += clk;

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new SizeF(9F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.button1);
            for(int i = 0; i < 3; i++){
                for(int j = 0; j < 3; j++)
                {
                    this.Controls.Add(this.txtmatrixA[i,j]);
                    this.Controls.Add(this.txtmatrixB[i, j]);
                    this.Controls.Add(this.txtmatrixC[i, j]);

                }
            }
            
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        

        private TextBox[,] txtmatrixA=new TextBox[3,3];
        private TextBox[,] txtmatrixB = new TextBox[3, 3];
        private TextBox[,] txtmatrixC = new TextBox[3, 3];
        private Button button1;
    }
}

