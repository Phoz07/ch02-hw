namespace ch02_hw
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
            feetToMeterBtn = new Button();
            feetLabel = new Label();
            meterLabel = new Label();
            feetTextBox = new TextBox();
            meterTextBox = new TextBox();
            radiusToAreaBtn = new Button();
            radiusLabel = new Label();
            areaLabel = new Label();
            radiusTextBox = new TextBox();
            areaTextBox = new TextBox();
            counterLabel = new Label();
            textToCountTextBox = new TextBox();
            counterTextBox = new TextBox();
            pictureBox1 = new PictureBox();
            myLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // feetToMeterBtn
            // 
            feetToMeterBtn.Cursor = Cursors.Hand;
            feetToMeterBtn.Location = new Point(129, 187);
            feetToMeterBtn.Name = "feetToMeterBtn";
            feetToMeterBtn.Size = new Size(75, 23);
            feetToMeterBtn.TabIndex = 0;
            feetToMeterBtn.Text = "calculate";
            feetToMeterBtn.UseVisualStyleBackColor = true;
            feetToMeterBtn.Click += feetToMeterBtn_Click;
            // 
            // feetLabel
            // 
            feetLabel.AutoSize = true;
            feetLabel.Location = new Point(30, 92);
            feetLabel.Name = "feetLabel";
            feetLabel.Size = new Size(27, 15);
            feetLabel.TabIndex = 1;
            feetLabel.Text = "feet";
            // 
            // meterLabel
            // 
            meterLabel.AutoSize = true;
            meterLabel.Location = new Point(208, 92);
            meterLabel.Name = "meterLabel";
            meterLabel.Size = new Size(38, 15);
            meterLabel.TabIndex = 2;
            meterLabel.Text = "meter";
            // 
            // feetTextBox
            // 
            feetTextBox.Location = new Point(30, 117);
            feetTextBox.Name = "feetTextBox";
            feetTextBox.Size = new Size(100, 23);
            feetTextBox.TabIndex = 3;
            // 
            // meterTextBox
            // 
            meterTextBox.Enabled = false;
            meterTextBox.Location = new Point(208, 117);
            meterTextBox.Name = "meterTextBox";
            meterTextBox.Size = new Size(100, 23);
            meterTextBox.TabIndex = 4;
            // 
            // radiusToAreaBtn
            // 
            radiusToAreaBtn.Cursor = Cursors.Hand;
            radiusToAreaBtn.Location = new Point(523, 187);
            radiusToAreaBtn.Name = "radiusToAreaBtn";
            radiusToAreaBtn.Size = new Size(75, 23);
            radiusToAreaBtn.TabIndex = 5;
            radiusToAreaBtn.Text = "calculate";
            radiusToAreaBtn.UseVisualStyleBackColor = true;
            radiusToAreaBtn.Click += radiusToAreaBtn_Click;
            // 
            // radiusLabel
            // 
            radiusLabel.AutoSize = true;
            radiusLabel.Location = new Point(433, 92);
            radiusLabel.Name = "radiusLabel";
            radiusLabel.Size = new Size(39, 15);
            radiusLabel.TabIndex = 6;
            radiusLabel.Text = "radius";
            // 
            // areaLabel
            // 
            areaLabel.AutoSize = true;
            areaLabel.Location = new Point(582, 92);
            areaLabel.Name = "areaLabel";
            areaLabel.Size = new Size(29, 15);
            areaLabel.TabIndex = 7;
            areaLabel.Text = "area";
            areaLabel.Click += label2_Click;
            // 
            // radiusTextBox
            // 
            radiusTextBox.Location = new Point(433, 117);
            radiusTextBox.Name = "radiusTextBox";
            radiusTextBox.Size = new Size(100, 23);
            radiusTextBox.TabIndex = 8;
            // 
            // areaTextBox
            // 
            areaTextBox.Enabled = false;
            areaTextBox.Location = new Point(582, 117);
            areaTextBox.Name = "areaTextBox";
            areaTextBox.Size = new Size(100, 23);
            areaTextBox.TabIndex = 9;
            // 
            // counterLabel
            // 
            counterLabel.AutoSize = true;
            counterLabel.Location = new Point(874, 88);
            counterLabel.Name = "counterLabel";
            counterLabel.Size = new Size(41, 15);
            counterLabel.TabIndex = 10;
            counterLabel.Text = "count:";
            // 
            // textToCountTextBox
            // 
            textToCountTextBox.Location = new Point(874, 117);
            textToCountTextBox.Name = "textToCountTextBox";
            textToCountTextBox.Size = new Size(100, 23);
            textToCountTextBox.TabIndex = 11;
            textToCountTextBox.TextChanged += textToCountTextBox_TextChanged;
            // 
            // counterTextBox
            // 
            counterTextBox.Enabled = false;
            counterTextBox.Location = new Point(918, 85);
            counterTextBox.Name = "counterTextBox";
            counterTextBox.Size = new Size(56, 23);
            counterTextBox.TabIndex = 12;
            counterTextBox.Text = "0";
            counterTextBox.TextAlign = HorizontalAlignment.Center;
            counterTextBox.TextChanged += counterTextBox_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(32, 271);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(452, 372);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // myLabel
            // 
            myLabel.AutoSize = true;
            myLabel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            myLabel.Location = new Point(490, 566);
            myLabel.Name = "myLabel";
            myLabel.Size = new Size(347, 60);
            myLabel.TabIndex = 14;
            myLabel.Text = "Name: Sakditad Pinkaew\r\nStudent ID: 67070174\r\nGithub Repository: https://github.com/Phoz07/ch02-hw";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(61, 36);
            label1.Name = "label1";
            label1.Size = new Size(221, 29);
            label1.TabIndex = 15;
            label1.Text = "Convert Feet To Meter";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(446, 36);
            label2.Name = "label2";
            label2.Size = new Size(236, 29);
            label2.TabIndex = 16;
            label2.Text = "Convert Radius To Area";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(832, 36);
            label3.Name = "label3";
            label3.Size = new Size(176, 29);
            label3.TabIndex = 17;
            label3.Text = "Charater Counter";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 655);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(myLabel);
            Controls.Add(pictureBox1);
            Controls.Add(counterTextBox);
            Controls.Add(textToCountTextBox);
            Controls.Add(counterLabel);
            Controls.Add(areaTextBox);
            Controls.Add(radiusTextBox);
            Controls.Add(areaLabel);
            Controls.Add(radiusLabel);
            Controls.Add(radiusToAreaBtn);
            Controls.Add(meterTextBox);
            Controls.Add(feetTextBox);
            Controls.Add(meterLabel);
            Controls.Add(feetLabel);
            Controls.Add(feetToMeterBtn);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button feetToMeterBtn;
        private Label feetLabel;
        private Label meterLabel;
        private TextBox feetTextBox;
        private TextBox meterTextBox;
        private Button radiusToAreaBtn;
        private Button button1;
        private Label radiusLabel;
        private Label areaLabel;
        private TextBox radiusTextBox;
        private Label label2;
        private TextBox textBox1;
        private TextBox areaTextBox;
        private Label counterLabel;
        private TextBox textToCountTextBox;
        private Label myLabel;
        private TextBox textBox2;
        private TextBox counterTextBox;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label3;
    }
}
