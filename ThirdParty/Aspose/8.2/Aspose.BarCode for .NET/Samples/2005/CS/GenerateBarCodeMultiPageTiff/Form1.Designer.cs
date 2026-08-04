namespace GenerateBarCodeMultiPageTiff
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbSymbology = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lstCodeText = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtCodeText = new System.Windows.Forms.TextBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 147);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(201, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Generate BarCode";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Symbology Type";
            // 
            // cmbSymbology
            // 
            this.cmbSymbology.FormattingEnabled = true;
            this.cmbSymbology.Location = new System.Drawing.Point(128, 6);
            this.cmbSymbology.Name = "cmbSymbology";
            this.cmbSymbology.Size = new System.Drawing.Size(256, 21);
            this.cmbSymbology.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Code Text";
            // 
            // lstCodeText
            // 
            this.lstCodeText.FormattingEnabled = true;
            this.lstCodeText.Items.AddRange(new object[] {
            "abc-123",
            "xyz-789"});
            this.lstCodeText.Location = new System.Drawing.Point(128, 33);
            this.lstCodeText.Name = "lstCodeText";
            this.lstCodeText.Size = new System.Drawing.Size(256, 95);
            this.lstCodeText.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 75);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 23);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtCodeText
            // 
            this.txtCodeText.Location = new System.Drawing.Point(12, 49);
            this.txtCodeText.Name = "txtCodeText";
            this.txtCodeText.Size = new System.Drawing.Size(100, 20);
            this.txtCodeText.TabIndex = 6;
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(12, 105);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(100, 23);
            this.btnRemove.TabIndex = 7;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.FileName = "BarcodesInTiff";
            this.saveFileDialog1.Filter = "Tiff files (*.tif)|*.tif|Tiff files (*.tif)|*.tiff|All files (*.*)|*.*";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(396, 183);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.txtCodeText);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lstCodeText);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbSymbology);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Generate Barcode and save to multipage tiff image";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbSymbology;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lstCodeText;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtCodeText;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}

