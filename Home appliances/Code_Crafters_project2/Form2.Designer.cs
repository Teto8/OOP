namespace Code_Crafters_project2
{
    partial class Form2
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
            this.gbgeneral = new System.Windows.Forms.GroupBox();
            this.btnproceed = new System.Windows.Forms.Button();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.txtbrand = new System.Windows.Forms.TextBox();
            this.txtmodel = new System.Windows.Forms.TextBox();
            this.txtid = new System.Windows.Forms.TextBox();
            this.cmbtype = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbTV = new System.Windows.Forms.GroupBox();
            this.txttime = new System.Windows.Forms.TextBox();
            this.txtsize = new System.Windows.Forms.TextBox();
            this.chksmart = new System.Windows.Forms.CheckBox();
            this.btnaddTV = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.gbfridge = new System.Windows.Forms.GroupBox();
            this.txtnoise = new System.Windows.Forms.TextBox();
            this.txtelectricity = new System.Windows.Forms.TextBox();
            this.txtcapacity = new System.Windows.Forms.TextBox();
            this.btnaddfridge = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.gbstove = new System.Windows.Forms.GroupBox();
            this.chkgas = new System.Windows.Forms.CheckBox();
            this.txtheaters = new System.Windows.Forms.TextBox();
            this.chkoven = new System.Windows.Forms.CheckBox();
            this.btnaddstove = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.btntomenu = new System.Windows.Forms.Button();
            this.gbgeneral.SuspendLayout();
            this.gbTV.SuspendLayout();
            this.gbfridge.SuspendLayout();
            this.gbstove.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbgeneral
            // 
            this.gbgeneral.Controls.Add(this.btnproceed);
            this.gbgeneral.Controls.Add(this.txtprice);
            this.gbgeneral.Controls.Add(this.txtbrand);
            this.gbgeneral.Controls.Add(this.txtmodel);
            this.gbgeneral.Controls.Add(this.txtid);
            this.gbgeneral.Controls.Add(this.cmbtype);
            this.gbgeneral.Controls.Add(this.label5);
            this.gbgeneral.Controls.Add(this.label4);
            this.gbgeneral.Controls.Add(this.label3);
            this.gbgeneral.Controls.Add(this.label2);
            this.gbgeneral.Controls.Add(this.label1);
            this.gbgeneral.ForeColor = System.Drawing.Color.SaddleBrown;
            this.gbgeneral.Location = new System.Drawing.Point(13, 11);
            this.gbgeneral.Name = "gbgeneral";
            this.gbgeneral.Size = new System.Drawing.Size(773, 243);
            this.gbgeneral.TabIndex = 0;
            this.gbgeneral.TabStop = false;
            this.gbgeneral.Text = "General Information";
            // 
            // btnproceed
            // 
            this.btnproceed.BackColor = System.Drawing.Color.BurlyWood;
            this.btnproceed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproceed.Location = new System.Drawing.Point(35, 188);
            this.btnproceed.Name = "btnproceed";
            this.btnproceed.Size = new System.Drawing.Size(643, 34);
            this.btnproceed.TabIndex = 10;
            this.btnproceed.Text = "Proceed";
            this.btnproceed.UseVisualStyleBackColor = false;
            this.btnproceed.Click += new System.EventHandler(this.btnproceed_Click);
            // 
            // txtprice
            // 
            this.txtprice.Location = new System.Drawing.Point(530, 129);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(135, 26);
            this.txtprice.TabIndex = 9;
            // 
            // txtbrand
            // 
            this.txtbrand.Location = new System.Drawing.Point(529, 82);
            this.txtbrand.Name = "txtbrand";
            this.txtbrand.Size = new System.Drawing.Size(137, 26);
            this.txtbrand.TabIndex = 8;
            // 
            // txtmodel
            // 
            this.txtmodel.Location = new System.Drawing.Point(115, 135);
            this.txtmodel.Name = "txtmodel";
            this.txtmodel.Size = new System.Drawing.Size(138, 26);
            this.txtmodel.TabIndex = 7;
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(114, 92);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(140, 26);
            this.txtid.TabIndex = 6;
            // 
            // cmbtype
            // 
            this.cmbtype.FormattingEnabled = true;
            this.cmbtype.Items.AddRange(new object[] {
            "TV",
            "Fridge",
            "Stove"});
            this.cmbtype.Location = new System.Drawing.Point(115, 39);
            this.cmbtype.Name = "cmbtype";
            this.cmbtype.Size = new System.Drawing.Size(140, 28);
            this.cmbtype.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(456, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Price:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(456, 87);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Brand:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Model:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Type:";
            // 
            // gbTV
            // 
            this.gbTV.Controls.Add(this.txttime);
            this.gbTV.Controls.Add(this.txtsize);
            this.gbTV.Controls.Add(this.chksmart);
            this.gbTV.Controls.Add(this.btnaddTV);
            this.gbTV.Controls.Add(this.label7);
            this.gbTV.Controls.Add(this.label6);
            this.gbTV.Enabled = false;
            this.gbTV.ForeColor = System.Drawing.Color.SaddleBrown;
            this.gbTV.Location = new System.Drawing.Point(12, 272);
            this.gbTV.Name = "gbTV";
            this.gbTV.Size = new System.Drawing.Size(244, 254);
            this.gbTV.TabIndex = 1;
            this.gbTV.TabStop = false;
            this.gbTV.Text = "Add TV";
            // 
            // txttime
            // 
            this.txttime.Location = new System.Drawing.Point(135, 87);
            this.txttime.Name = "txttime";
            this.txttime.Size = new System.Drawing.Size(83, 26);
            this.txttime.TabIndex = 6;
            // 
            // txtsize
            // 
            this.txtsize.Location = new System.Drawing.Point(95, 42);
            this.txtsize.Name = "txtsize";
            this.txtsize.Size = new System.Drawing.Size(123, 26);
            this.txtsize.TabIndex = 5;
            // 
            // chksmart
            // 
            this.chksmart.AutoSize = true;
            this.chksmart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chksmart.Location = new System.Drawing.Point(16, 129);
            this.chksmart.Name = "chksmart";
            this.chksmart.Size = new System.Drawing.Size(83, 24);
            this.chksmart.TabIndex = 4;
            this.chksmart.Text = "Smart";
            this.chksmart.UseVisualStyleBackColor = true;
            // 
            // btnaddTV
            // 
            this.btnaddTV.BackColor = System.Drawing.Color.BurlyWood;
            this.btnaddTV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddTV.Location = new System.Drawing.Point(17, 185);
            this.btnaddTV.Name = "btnaddTV";
            this.btnaddTV.Size = new System.Drawing.Size(213, 36);
            this.btnaddTV.TabIndex = 3;
            this.btnaddTV.Text = "Add TV";
            this.btnaddTV.UseVisualStyleBackColor = false;
            this.btnaddTV.Click += new System.EventHandler(this.btnaddTV_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 87);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 20);
            this.label7.TabIndex = 1;
            this.label7.Text = "Respond Time:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(13, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Size:";
            // 
            // gbfridge
            // 
            this.gbfridge.Controls.Add(this.txtnoise);
            this.gbfridge.Controls.Add(this.txtelectricity);
            this.gbfridge.Controls.Add(this.txtcapacity);
            this.gbfridge.Controls.Add(this.btnaddfridge);
            this.gbfridge.Controls.Add(this.label11);
            this.gbfridge.Controls.Add(this.label10);
            this.gbfridge.Controls.Add(this.label9);
            this.gbfridge.Enabled = false;
            this.gbfridge.ForeColor = System.Drawing.Color.SaddleBrown;
            this.gbfridge.Location = new System.Drawing.Point(274, 272);
            this.gbfridge.Name = "gbfridge";
            this.gbfridge.Size = new System.Drawing.Size(248, 253);
            this.gbfridge.TabIndex = 2;
            this.gbfridge.TabStop = false;
            this.gbfridge.Text = "Add Fridge";
            // 
            // txtnoise
            // 
            this.txtnoise.Location = new System.Drawing.Point(118, 126);
            this.txtnoise.Name = "txtnoise";
            this.txtnoise.Size = new System.Drawing.Size(110, 26);
            this.txtnoise.TabIndex = 6;
            // 
            // txtelectricity
            // 
            this.txtelectricity.Location = new System.Drawing.Point(118, 82);
            this.txtelectricity.Name = "txtelectricity";
            this.txtelectricity.Size = new System.Drawing.Size(110, 26);
            this.txtelectricity.TabIndex = 5;
            // 
            // txtcapacity
            // 
            this.txtcapacity.Location = new System.Drawing.Point(118, 36);
            this.txtcapacity.Name = "txtcapacity";
            this.txtcapacity.Size = new System.Drawing.Size(110, 26);
            this.txtcapacity.TabIndex = 4;
            // 
            // btnaddfridge
            // 
            this.btnaddfridge.BackColor = System.Drawing.Color.BurlyWood;
            this.btnaddfridge.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddfridge.Location = new System.Drawing.Point(25, 183);
            this.btnaddfridge.Name = "btnaddfridge";
            this.btnaddfridge.Size = new System.Drawing.Size(203, 37);
            this.btnaddfridge.TabIndex = 3;
            this.btnaddfridge.Text = "Add Fridge";
            this.btnaddfridge.UseVisualStyleBackColor = false;
            this.btnaddfridge.Click += new System.EventHandler(this.btnaddfridge_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(19, 129);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(59, 20);
            this.label11.TabIndex = 2;
            this.label11.Text = "Noise:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(16, 85);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(92, 20);
            this.label10.TabIndex = 1;
            this.label10.Text = "Electricity:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(18, 41);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Capacity:";
            // 
            // gbstove
            // 
            this.gbstove.Controls.Add(this.chkgas);
            this.gbstove.Controls.Add(this.txtheaters);
            this.gbstove.Controls.Add(this.chkoven);
            this.gbstove.Controls.Add(this.btnaddstove);
            this.gbstove.Controls.Add(this.label12);
            this.gbstove.Enabled = false;
            this.gbstove.ForeColor = System.Drawing.Color.SaddleBrown;
            this.gbstove.Location = new System.Drawing.Point(537, 272);
            this.gbstove.Name = "gbstove";
            this.gbstove.Size = new System.Drawing.Size(249, 253);
            this.gbstove.TabIndex = 3;
            this.gbstove.TabStop = false;
            this.gbstove.Text = "Add Stove";
            // 
            // chkgas
            // 
            this.chkgas.AutoSize = true;
            this.chkgas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkgas.Location = new System.Drawing.Point(145, 129);
            this.chkgas.Name = "chkgas";
            this.chkgas.Size = new System.Drawing.Size(68, 24);
            this.chkgas.TabIndex = 5;
            this.chkgas.Text = "Gas";
            this.chkgas.UseVisualStyleBackColor = true;
            // 
            // txtheaters
            // 
            this.txtheaters.Location = new System.Drawing.Point(59, 79);
            this.txtheaters.Name = "txtheaters";
            this.txtheaters.Size = new System.Drawing.Size(105, 26);
            this.txtheaters.TabIndex = 4;
            // 
            // chkoven
            // 
            this.chkoven.AutoSize = true;
            this.chkoven.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkoven.Location = new System.Drawing.Point(19, 129);
            this.chkoven.Name = "chkoven";
            this.chkoven.Size = new System.Drawing.Size(76, 24);
            this.chkoven.TabIndex = 4;
            this.chkoven.Text = "Oven";
            this.chkoven.UseVisualStyleBackColor = true;
            // 
            // btnaddstove
            // 
            this.btnaddstove.BackColor = System.Drawing.Color.BurlyWood;
            this.btnaddstove.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddstove.Location = new System.Drawing.Point(19, 184);
            this.btnaddstove.Name = "btnaddstove";
            this.btnaddstove.Size = new System.Drawing.Size(219, 36);
            this.btnaddstove.TabIndex = 3;
            this.btnaddstove.Text = "Add Stove";
            this.btnaddstove.UseVisualStyleBackColor = false;
            this.btnaddstove.Click += new System.EventHandler(this.btnaddstove_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(38, 45);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(161, 20);
            this.label12.TabIndex = 0;
            this.label12.Text = "Number of Heaters";
            // 
            // btntomenu
            // 
            this.btntomenu.BackColor = System.Drawing.Color.AntiqueWhite;
            this.btntomenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntomenu.ForeColor = System.Drawing.Color.SaddleBrown;
            this.btntomenu.Location = new System.Drawing.Point(183, 547);
            this.btntomenu.Name = "btntomenu";
            this.btntomenu.Size = new System.Drawing.Size(398, 39);
            this.btntomenu.TabIndex = 4;
            this.btntomenu.Text = "Back To Menu";
            this.btntomenu.UseVisualStyleBackColor = false;
            this.btntomenu.Click += new System.EventHandler(this.btntomenu_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(804, 598);
            this.Controls.Add(this.btntomenu);
            this.Controls.Add(this.gbstove);
            this.Controls.Add(this.gbfridge);
            this.Controls.Add(this.gbTV);
            this.Controls.Add(this.gbgeneral);
            this.ForeColor = System.Drawing.Color.SaddleBrown;
            this.Name = "Form2";
            this.Text = "Form2";
            this.gbgeneral.ResumeLayout(false);
            this.gbgeneral.PerformLayout();
            this.gbTV.ResumeLayout(false);
            this.gbTV.PerformLayout();
            this.gbfridge.ResumeLayout(false);
            this.gbfridge.PerformLayout();
            this.gbstove.ResumeLayout(false);
            this.gbstove.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbgeneral;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnproceed;
        private System.Windows.Forms.TextBox txtprice;
        private System.Windows.Forms.TextBox txtbrand;
        private System.Windows.Forms.TextBox txtmodel;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.ComboBox cmbtype;
        private System.Windows.Forms.GroupBox gbTV;
        private System.Windows.Forms.GroupBox gbfridge;
        private System.Windows.Forms.GroupBox gbstove;
        private System.Windows.Forms.Button btnaddTV;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnaddfridge;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnaddstove;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txttime;
        private System.Windows.Forms.TextBox txtsize;
        private System.Windows.Forms.CheckBox chksmart;
        private System.Windows.Forms.TextBox txtnoise;
        private System.Windows.Forms.TextBox txtelectricity;
        private System.Windows.Forms.TextBox txtcapacity;
        private System.Windows.Forms.TextBox txtheaters;
        private System.Windows.Forms.CheckBox chkoven;
        private System.Windows.Forms.CheckBox chkgas;
        private System.Windows.Forms.Button btntomenu;
    }
}