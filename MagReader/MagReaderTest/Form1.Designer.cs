namespace MagReaderTest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnGetString = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.txtEncryptedString = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.txtParseResult = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnFormat2 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbEncryption = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnGetString
            // 
            this.btnGetString.Location = new System.Drawing.Point(27, 200);
            this.btnGetString.Name = "btnGetString";
            this.btnGetString.Size = new System.Drawing.Size(75, 23);
            this.btnGetString.TabIndex = 0;
            this.btnGetString.Text = "Get String1";
            this.btnGetString.UseVisualStyleBackColor = true;
            this.btnGetString.Click += new System.EventHandler(this.btnGetString_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(27, 258);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(354, 79);
            this.txtResult.TabIndex = 1;
            // 
            // txtEncryptedString
            // 
            this.txtEncryptedString.Location = new System.Drawing.Point(27, 29);
            this.txtEncryptedString.Multiline = true;
            this.txtEncryptedString.Name = "txtEncryptedString";
            this.txtEncryptedString.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEncryptedString.Size = new System.Drawing.Size(354, 116);
            this.txtEncryptedString.TabIndex = 1;
            this.txtEncryptedString.Text = resources.GetString("txtEncryptedString.Text");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Input text";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 242);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Decrypted output";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Key";
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(27, 174);
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(218, 20);
            this.txtKey.TabIndex = 3;
            this.txtKey.Text = "0123456789ABCDEFFEDCBA9876543210";
            // 
            // txtParseResult
            // 
            this.txtParseResult.Location = new System.Drawing.Point(27, 364);
            this.txtParseResult.Multiline = true;
            this.txtParseResult.Name = "txtParseResult";
            this.txtParseResult.Size = new System.Drawing.Size(354, 174);
            this.txtParseResult.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 348);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Parsed output";
            // 
            // btnFormat2
            // 
            this.btnFormat2.Location = new System.Drawing.Point(134, 200);
            this.btnFormat2.Name = "btnFormat2";
            this.btnFormat2.Size = new System.Drawing.Size(75, 23);
            this.btnFormat2.TabIndex = 4;
            this.btnFormat2.Text = "Format2";
            this.btnFormat2.UseVisualStyleBackColor = true;
            this.btnFormat2.Click += new System.EventHandler(this.btnFormat2_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(263, 158);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Encryption Algorithm";
            // 
            // cmbEncryption
            // 
            this.cmbEncryption.FormattingEnabled = true;
            this.cmbEncryption.Items.AddRange(new object[] {
            "TDES",
            "AES"});
            this.cmbEncryption.Location = new System.Drawing.Point(260, 173);
            this.cmbEncryption.Name = "cmbEncryption";
            this.cmbEncryption.Size = new System.Drawing.Size(121, 21);
            this.cmbEncryption.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(431, 550);
            this.Controls.Add(this.cmbEncryption);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnFormat2);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEncryptedString);
            this.Controls.Add(this.txtParseResult);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnGetString);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGetString;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TextBox txtEncryptedString;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.TextBox txtParseResult;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnFormat2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbEncryption;
    }
}

