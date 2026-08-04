namespace SmartDevice
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MainMenu mainMenu1;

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
            this.mainMenu1 = new System.Windows.Forms.MainMenu();
            this.btnEncode = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbResult = new System.Windows.Forms.Label();
            this.btnDecode = new System.Windows.Forms.Button();
            this.margins1 = new Aspose.BarCode.Margins();
            this.SuspendLayout();
            // 
            // btnEncode
            // 
            this.btnEncode.Location = new System.Drawing.Point(166, 144);
            this.btnEncode.Name = "btnEncode";
            this.btnEncode.Size = new System.Drawing.Size(57, 20);
            this.btnEncode.TabIndex = 1;
            this.btnEncode.Text = "Encode";
            this.btnEncode.Click += new System.EventHandler(this.btnEncode_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(92, 89);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(131, 21);
            this.textBox1.TabIndex = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.Items.Add("Codabar");
            this.comboBox1.Items.Add("Code11");
            this.comboBox1.Items.Add("Code128");
            this.comboBox1.Items.Add("Code39Standard");
            this.comboBox1.Items.Add("Code39Extended");
            this.comboBox1.Items.Add("Code93Standard");
            this.comboBox1.Items.Add("Code93Extended");
            this.comboBox1.Items.Add("EAN13");
            this.comboBox1.Items.Add("EAN8");
            this.comboBox1.Items.Add("Interleaved2of5");
            this.comboBox1.Items.Add("MSI");
            this.comboBox1.Items.Add("Standard2of5");
            this.comboBox1.Items.Add("UPCA");
            this.comboBox1.Items.Add("UPCE");
            this.comboBox1.Items.Add("BooklandEAN");
            this.comboBox1.Items.Add("DataMatrix");
            this.comboBox1.Items.Add("Pdf417");
            this.comboBox1.Items.Add("QR");
            this.comboBox1.Items.Add("Postnet");
            this.comboBox1.Items.Add("Planet");
            this.comboBox1.Items.Add("EAN128");
            this.comboBox1.Items.Add("Aztec");
            this.comboBox1.Location = new System.Drawing.Point(92, 116);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(131, 22);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(14, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 20);
            this.label1.Text = "CodeText:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(14, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 20);
            this.label2.Text = "Symbology:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(14, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(209, 83);
            // 
            // lbResult
            // 
            this.lbResult.Location = new System.Drawing.Point(14, 168);
            this.lbResult.Name = "lbResult";
            this.lbResult.Size = new System.Drawing.Size(209, 86);
            // 
            // btnDecode
            // 
            this.btnDecode.Location = new System.Drawing.Point(92, 144);
            this.btnDecode.Name = "btnDecode";
            this.btnDecode.Size = new System.Drawing.Size(68, 20);
            this.btnDecode.TabIndex = 6;
            this.btnDecode.Text = "Decode";
            this.btnDecode.Click += new System.EventHandler(this.btnDecode_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(240, 268);
            this.Controls.Add(this.btnDecode);
            this.Controls.Add(this.lbResult);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnEncode);
            this.Menu = this.mainMenu1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.Button btnEncode;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Aspose.BarCode.Margins margins1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbResult;
        private System.Windows.Forms.Button btnDecode;
    }
}

