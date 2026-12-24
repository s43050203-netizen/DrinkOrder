namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            rdoLarge = new RadioButton();
            rdoMedium = new RadioButton();
            groupBox2 = new GroupBox();
            checkBox1 = new CheckBox();
            chkCoconut = new CheckBox();
            chkPearl = new CheckBox();
            chkPudding = new CheckBox();
            groupBox3 = new GroupBox();
            rdoSugarFree = new RadioButton();
            rdoSugarHalf = new RadioButton();
            rdoSugarFull = new RadioButton();
            groupBox4 = new GroupBox();
            rdoIceFree = new RadioButton();
            rdoIceLess = new RadioButton();
            rdoIceFull = new RadioButton();
            btnCalc = new Button();
            lblTotal = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox12 = new PictureBox();
            pictureBox13 = new PictureBox();
            pictureBox14 = new PictureBox();
            pictureBox15 = new PictureBox();
            pictureBox16 = new PictureBox();
            pictureBox17 = new PictureBox();
            pictureBox18 = new PictureBox();
            pictureBox19 = new PictureBox();
            pictureBox20 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox14).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox16).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox18).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox19).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox20).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoLarge);
            groupBox1.Controls.Add(rdoMedium);
            groupBox1.Location = new Point(56, 32);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(469, 84);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "1. 選擇杯型";
            // 
            // rdoLarge
            // 
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(315, 37);
            rdoLarge.Margin = new Padding(5);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(107, 24);
            rdoLarge.TabIndex = 1;
            rdoLarge.TabStop = true;
            rdoLarge.Text = "大杯 (55元)";
            rdoLarge.UseVisualStyleBackColor = true;
            // 
            // rdoMedium
            // 
            rdoMedium.AutoSize = true;
            rdoMedium.Location = new Point(31, 37);
            rdoMedium.Margin = new Padding(5);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(107, 24);
            rdoMedium.TabIndex = 0;
            rdoMedium.TabStop = true;
            rdoMedium.Text = "中杯 (40元)";
            rdoMedium.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBox1);
            groupBox2.Controls.Add(chkCoconut);
            groupBox2.Controls.Add(chkPearl);
            groupBox2.Controls.Add(chkPudding);
            groupBox2.Location = new Point(56, 150);
            groupBox2.Margin = new Padding(5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(5);
            groupBox2.Size = new Size(474, 97);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "2. 加料區 (可複選)";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(361, 47);
            checkBox1.Margin = new Padding(4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(108, 24);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "豆花  (+15)";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // chkCoconut
            // 
            chkCoconut.AutoSize = true;
            chkCoconut.Location = new Point(143, 47);
            chkCoconut.Margin = new Padding(4);
            chkCoconut.Name = "chkCoconut";
            chkCoconut.Size = new Size(104, 24);
            chkCoconut.TabIndex = 4;
            chkCoconut.Text = "椰果 (+10)";
            chkCoconut.UseVisualStyleBackColor = true;
            // 
            // chkPearl
            // 
            chkPearl.AutoSize = true;
            chkPearl.Location = new Point(31, 47);
            chkPearl.Margin = new Padding(4);
            chkPearl.Name = "chkPearl";
            chkPearl.Size = new Size(104, 24);
            chkPearl.TabIndex = 3;
            chkPearl.Text = "珍珠 (+10)";
            chkPearl.UseVisualStyleBackColor = true;
            // 
            // chkPudding
            // 
            chkPudding.AutoSize = true;
            chkPudding.Location = new Point(249, 47);
            chkPudding.Margin = new Padding(4);
            chkPudding.Name = "chkPudding";
            chkPudding.Size = new Size(104, 24);
            chkPudding.TabIndex = 5;
            chkPudding.Text = "布丁 (+20)";
            chkPudding.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rdoSugarFree);
            groupBox3.Controls.Add(rdoSugarHalf);
            groupBox3.Controls.Add(rdoSugarFull);
            groupBox3.Location = new Point(56, 273);
            groupBox3.Margin = new Padding(5);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(5);
            groupBox3.Size = new Size(474, 88);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "3. 甜度";
            // 
            // rdoSugarFree
            // 
            rdoSugarFree.AutoSize = true;
            rdoSugarFree.Location = new Point(319, 37);
            rdoSugarFree.Margin = new Padding(5);
            rdoSugarFree.Name = "rdoSugarFree";
            rdoSugarFree.Size = new Size(59, 24);
            rdoSugarFree.TabIndex = 2;
            rdoSugarFree.TabStop = true;
            rdoSugarFree.Text = "無糖";
            rdoSugarFree.UseVisualStyleBackColor = true;
            // 
            // rdoSugarHalf
            // 
            rdoSugarHalf.AutoSize = true;
            rdoSugarHalf.Location = new Point(169, 37);
            rdoSugarHalf.Margin = new Padding(5);
            rdoSugarHalf.Name = "rdoSugarHalf";
            rdoSugarHalf.Size = new Size(59, 24);
            rdoSugarHalf.TabIndex = 1;
            rdoSugarHalf.TabStop = true;
            rdoSugarHalf.Text = "半糖";
            rdoSugarHalf.UseVisualStyleBackColor = true;
            // 
            // rdoSugarFull
            // 
            rdoSugarFull.AutoSize = true;
            rdoSugarFull.Location = new Point(31, 37);
            rdoSugarFull.Margin = new Padding(5);
            rdoSugarFull.Name = "rdoSugarFull";
            rdoSugarFull.Size = new Size(75, 24);
            rdoSugarFull.TabIndex = 0;
            rdoSugarFull.TabStop = true;
            rdoSugarFull.Text = "正常糖";
            rdoSugarFull.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(rdoIceFree);
            groupBox4.Controls.Add(rdoIceLess);
            groupBox4.Controls.Add(rdoIceFull);
            groupBox4.Location = new Point(56, 384);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(474, 98);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "4. 冰塊";
            // 
            // rdoIceFree
            // 
            rdoIceFree.AutoSize = true;
            rdoIceFree.Location = new Point(319, 37);
            rdoIceFree.Margin = new Padding(5);
            rdoIceFree.Name = "rdoIceFree";
            rdoIceFree.Size = new Size(59, 24);
            rdoIceFree.TabIndex = 2;
            rdoIceFree.TabStop = true;
            rdoIceFree.Text = "去冰";
            rdoIceFree.UseVisualStyleBackColor = true;
            // 
            // rdoIceLess
            // 
            rdoIceLess.AutoSize = true;
            rdoIceLess.Location = new Point(169, 37);
            rdoIceLess.Margin = new Padding(5);
            rdoIceLess.Name = "rdoIceLess";
            rdoIceLess.Size = new Size(59, 24);
            rdoIceLess.TabIndex = 1;
            rdoIceLess.TabStop = true;
            rdoIceLess.Text = "少冰";
            rdoIceLess.UseVisualStyleBackColor = true;
            // 
            // rdoIceFull
            // 
            rdoIceFull.AutoSize = true;
            rdoIceFull.Location = new Point(31, 37);
            rdoIceFull.Margin = new Padding(5);
            rdoIceFull.Name = "rdoIceFull";
            rdoIceFull.Size = new Size(75, 24);
            rdoIceFull.TabIndex = 0;
            rdoIceFull.TabStop = true;
            rdoIceFull.Text = "正常冰";
            rdoIceFull.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(185, 545);
            btnCalc.Margin = new Padding(4);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(180, 43);
            btnCalc.TabIndex = 0;
            btnCalc.Text = "計算總價";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(56, 635);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(469, 109);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "請選擇飲料選項";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            lblTotal.Click += lblTotal_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(394, 510);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(107, 102);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(27, 490);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(134, 132);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(533, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(45, 62);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(3, 69);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(45, 62);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 9;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(533, 273);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(45, 62);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 10;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(3, 388);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(45, 62);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 11;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(4, 635);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(45, 62);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 12;
            pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(522, 570);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(45, 62);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 13;
            pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(103, 747);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(45, 62);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 14;
            pictureBox9.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(480, 747);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(25, 28);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 15;
            pictureBox10.TabStop = false;
            pictureBox10.Click += pictureBox10_Click;
            // 
            // pictureBox11
            // 
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(-10, 197);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(27, 40);
            pictureBox11.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox11.TabIndex = 16;
            pictureBox11.TabStop = false;
            // 
            // pictureBox12
            // 
            pictureBox12.Image = (Image)resources.GetObject("pictureBox12.Image");
            pictureBox12.Location = new Point(458, -6);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(27, 40);
            pictureBox12.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox12.TabIndex = 17;
            pictureBox12.TabStop = false;
            // 
            // pictureBox13
            // 
            pictureBox13.Image = (Image)resources.GetObject("pictureBox13.Image");
            pictureBox13.Location = new Point(276, 365);
            pictureBox13.Name = "pictureBox13";
            pictureBox13.Size = new Size(22, 27);
            pictureBox13.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox13.TabIndex = 18;
            pictureBox13.TabStop = false;
            // 
            // pictureBox14
            // 
            pictureBox14.Image = (Image)resources.GetObject("pictureBox14.Image");
            pictureBox14.Location = new Point(225, 490);
            pictureBox14.Name = "pictureBox14";
            pictureBox14.Size = new Size(27, 40);
            pictureBox14.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox14.TabIndex = 19;
            pictureBox14.TabStop = false;
            // 
            // pictureBox15
            // 
            pictureBox15.Image = (Image)resources.GetObject("pictureBox15.Image");
            pictureBox15.Location = new Point(394, 124);
            pictureBox15.Name = "pictureBox15";
            pictureBox15.Size = new Size(34, 34);
            pictureBox15.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox15.TabIndex = 20;
            pictureBox15.TabStop = false;
            // 
            // pictureBox16
            // 
            pictureBox16.Image = (Image)resources.GetObject("pictureBox16.Image");
            pictureBox16.Location = new Point(403, 369);
            pictureBox16.Name = "pictureBox16";
            pictureBox16.Size = new Size(25, 23);
            pictureBox16.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox16.TabIndex = 21;
            pictureBox16.TabStop = false;
            // 
            // pictureBox17
            // 
            pictureBox17.Image = (Image)resources.GetObject("pictureBox17.Image");
            pictureBox17.Location = new Point(67, -16);
            pictureBox17.Name = "pictureBox17";
            pictureBox17.Size = new Size(27, 40);
            pictureBox17.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox17.TabIndex = 22;
            pictureBox17.TabStop = false;
            // 
            // pictureBox18
            // 
            pictureBox18.Image = (Image)resources.GetObject("pictureBox18.Image");
            pictureBox18.Location = new Point(252, 0);
            pictureBox18.Name = "pictureBox18";
            pictureBox18.Size = new Size(34, 34);
            pictureBox18.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox18.TabIndex = 23;
            pictureBox18.TabStop = false;
            // 
            // pictureBox19
            // 
            pictureBox19.Image = (Image)resources.GetObject("pictureBox19.Image");
            pictureBox19.Location = new Point(333, 747);
            pictureBox19.Name = "pictureBox19";
            pictureBox19.Size = new Size(22, 27);
            pictureBox19.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox19.TabIndex = 24;
            pictureBox19.TabStop = false;
            // 
            // pictureBox20
            // 
            pictureBox20.Image = (Image)resources.GetObject("pictureBox20.Image");
            pictureBox20.Location = new Point(3, 734);
            pictureBox20.Name = "pictureBox20";
            pictureBox20.Size = new Size(27, 40);
            pictureBox20.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox20.TabIndex = 25;
            pictureBox20.TabStop = false;
            pictureBox20.Click += pictureBox20_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(579, 770);
            Controls.Add(pictureBox20);
            Controls.Add(pictureBox19);
            Controls.Add(pictureBox18);
            Controls.Add(pictureBox17);
            Controls.Add(pictureBox16);
            Controls.Add(pictureBox15);
            Controls.Add(pictureBox14);
            Controls.Add(pictureBox13);
            Controls.Add(pictureBox12);
            Controls.Add(pictureBox11);
            Controls.Add(pictureBox10);
            Controls.Add(pictureBox9);
            Controls.Add(pictureBox8);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(lblTotal);
            Controls.Add(btnCalc);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("微軟正黑體", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "飲料點餐計價器";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox14).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox16).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox18).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox19).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox20).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rdoLarge;
        private RadioButton rdoMedium;
        private GroupBox groupBox2;
        
        private GroupBox groupBox3;
        private RadioButton rdoSugarFree;
        private RadioButton rdoSugarHalf;
        private RadioButton rdoSugarFull;
        private GroupBox groupBox4;
        private RadioButton rdoIceFree;
        private RadioButton rdoIceLess;
        private RadioButton rdoIceFull;
        private Button btnCalc;
        private Label lblTotal;
        private CheckBox chkPudding;
        private CheckBox chkCoconut;
        private CheckBox chkPearl;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private PictureBox pictureBox12;
        private PictureBox pictureBox13;
        private PictureBox pictureBox14;
        private PictureBox pictureBox15;
        private PictureBox pictureBox16;
        private PictureBox pictureBox17;
        private PictureBox pictureBox18;
        private PictureBox pictureBox19;
        private PictureBox pictureBox20;
        private CheckBox checkBox1;
    }
}
