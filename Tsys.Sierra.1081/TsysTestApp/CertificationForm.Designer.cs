namespace TsysTestApp
{
    partial class CertificationForm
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
            this.btnLevel3 = new System.Windows.Forms.Button();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.btnEcomm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLevel3
            // 
            this.btnLevel3.Location = new System.Drawing.Point(824, 541);
            this.btnLevel3.Name = "btnLevel3";
            this.btnLevel3.Size = new System.Drawing.Size(75, 23);
            this.btnLevel3.TabIndex = 0;
            this.btnLevel3.Text = "Level 3";
            this.btnLevel3.UseVisualStyleBackColor = true;
            this.btnLevel3.Click += new System.EventHandler(this.btnLevel3_Click);
            // 
            // lstResults
            // 
            this.lstResults.FormattingEnabled = true;
            this.lstResults.Location = new System.Drawing.Point(3, 2);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(896, 524);
            this.lstResults.TabIndex = 1;
            // 
            // btnEcomm
            // 
            this.btnEcomm.Location = new System.Drawing.Point(743, 541);
            this.btnEcomm.Name = "btnEcomm";
            this.btnEcomm.Size = new System.Drawing.Size(75, 23);
            this.btnEcomm.TabIndex = 2;
            this.btnEcomm.Text = "Ecomm";
            this.btnEcomm.UseVisualStyleBackColor = true;
            this.btnEcomm.Click += new System.EventHandler(this.btnEcomm_Click);
            // 
            // CertificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(911, 579);
            this.Controls.Add(this.btnEcomm);
            this.Controls.Add(this.lstResults);
            this.Controls.Add(this.btnLevel3);
            this.Name = "CertificationForm";
            this.Text = "TSYS Certification";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLevel3;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Button btnEcomm;
    }
}

