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
            this.btnMOTO = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLevel3
            // 
            this.btnLevel3.Location = new System.Drawing.Point(1099, 666);
            this.btnLevel3.Margin = new System.Windows.Forms.Padding(4);
            this.btnLevel3.Name = "btnLevel3";
            this.btnLevel3.Size = new System.Drawing.Size(100, 28);
            this.btnLevel3.TabIndex = 0;
            this.btnLevel3.Text = "Level 3";
            this.btnLevel3.UseVisualStyleBackColor = true;
            this.btnLevel3.Click += new System.EventHandler(this.btnLevel3_Click);
            // 
            // lstResults
            // 
            this.lstResults.FormattingEnabled = true;
            this.lstResults.ItemHeight = 16;
            this.lstResults.Location = new System.Drawing.Point(4, 2);
            this.lstResults.Margin = new System.Windows.Forms.Padding(4);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(1193, 644);
            this.lstResults.TabIndex = 1;
            // 
            // btnEcomm
            // 
            this.btnEcomm.Location = new System.Drawing.Point(991, 666);
            this.btnEcomm.Margin = new System.Windows.Forms.Padding(4);
            this.btnEcomm.Name = "btnEcomm";
            this.btnEcomm.Size = new System.Drawing.Size(100, 28);
            this.btnEcomm.TabIndex = 2;
            this.btnEcomm.Text = "Ecomm";
            this.btnEcomm.UseVisualStyleBackColor = true;
            this.btnEcomm.Click += new System.EventHandler(this.btnEcomm_Click);
            // 
            // btnMOTO
            // 
            this.btnMOTO.Location = new System.Drawing.Point(876, 668);
            this.btnMOTO.Name = "btnMOTO";
            this.btnMOTO.Size = new System.Drawing.Size(108, 25);
            this.btnMOTO.TabIndex = 3;
            this.btnMOTO.Text = "MOTO";
            this.btnMOTO.UseVisualStyleBackColor = true;
            this.btnMOTO.Click += new System.EventHandler(this.btnMOTO_Click);
            // 
            // CertificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1215, 713);
            this.Controls.Add(this.btnMOTO);
            this.Controls.Add(this.btnEcomm);
            this.Controls.Add(this.lstResults);
            this.Controls.Add(this.btnLevel3);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CertificationForm";
            this.Text = "TSYS Certification";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLevel3;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Button btnEcomm;
        private System.Windows.Forms.Button btnMOTO;
    }
}

