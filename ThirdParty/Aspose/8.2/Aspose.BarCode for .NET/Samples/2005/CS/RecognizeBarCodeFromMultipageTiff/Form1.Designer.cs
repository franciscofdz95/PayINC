namespace RecognizeBarCodeFromMultipageTiff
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
            this.btnRecognize = new System.Windows.Forms.Button();
            this.lstCodeText = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbSymbology = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnRecognize
            // 
            this.btnRecognize.Location = new System.Drawing.Point(9, 48);
            this.btnRecognize.Name = "btnRecognize";
            this.btnRecognize.Size = new System.Drawing.Size(165, 23);
            this.btnRecognize.TabIndex = 0;
            this.btnRecognize.Text = "Barcode Recognition";
            this.btnRecognize.UseVisualStyleBackColor = true;
            this.btnRecognize.Click += new System.EventHandler(this.btnRecognize_Click);
            // 
            // lstCodeText
            // 
            this.lstCodeText.FormattingEnabled = true;
            this.lstCodeText.Location = new System.Drawing.Point(9, 96);
            this.lstCodeText.Name = "lstCodeText";
            this.lstCodeText.Size = new System.Drawing.Size(309, 95);
            this.lstCodeText.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Recognized BarCodes";
            // 
            // cmbSymbology
            // 
            this.cmbSymbology.FormattingEnabled = true;
            this.cmbSymbology.Location = new System.Drawing.Point(122, 12);
            this.cmbSymbology.Name = "cmbSymbology";
            this.cmbSymbology.Size = new System.Drawing.Size(199, 21);
            this.cmbSymbology.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Symbology Type";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(333, 201);
            this.Controls.Add(this.cmbSymbology);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstCodeText);
            this.Controls.Add(this.btnRecognize);
            this.Name = "Form1";
            this.Text = "Recognize BarCode from Multipage Tiff";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRecognize;
        private System.Windows.Forms.ListBox lstCodeText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbSymbology;
        private System.Windows.Forms.Label label2;
    }
}

