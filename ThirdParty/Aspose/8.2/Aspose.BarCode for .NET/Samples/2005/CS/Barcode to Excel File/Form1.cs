using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Data;
using Aspose.Cells;
namespace InsertBarCodeToExcelfile
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private Aspose.BarCode.Windows.Forms.BarCodeControl barCodeControl1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.SaveFileDialog saveFileDialog1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox textBox1;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.barCodeControl1 = new Aspose.BarCode.Windows.Forms.BarCodeControl();
			this.button1 = new System.Windows.Forms.Button();
			this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// barCodeControl1
			// 
			this.barCodeControl1.AspectRatio = 0F;
			this.barCodeControl1.AutoSize = true;
			this.barCodeControl1.BarHeight = 10F;
			this.barCodeControl1.BorderColor = System.Drawing.Color.Black;
			this.barCodeControl1.BorderDashStyle = Aspose.BarCode.BorderDashStyle.Solid;
			this.barCodeControl1.BorderVisible = true;
			this.barCodeControl1.BorderWidth = 0.1F;
			this.barCodeControl1.CaptionAbove = new Aspose.BarCode.Caption("Aspose.Demo", true, System.Drawing.StringAlignment.Near, 0F, System.Drawing.Color.Black, new System.Drawing.Font("Verdana", 14F));
			this.barCodeControl1.CaptionBelow = new Aspose.BarCode.Caption("", false, System.Drawing.StringAlignment.Center, 0F, System.Drawing.Color.Black, new System.Drawing.Font("Microsoft Sans Serif", 3.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter));
			this.barCodeControl1.CodabarStartSymbol = Aspose.BarCode.CodabarSymbol.A;
			this.barCodeControl1.CodabarStopSymbol = Aspose.BarCode.CodabarSymbol.A;
			this.barCodeControl1.Code128CodeSet = Aspose.BarCode.Code128CodeSet.Auto;
			this.barCodeControl1.CodeLocation = Aspose.BarCode.CodeLocation.Below;
			this.barCodeControl1.CodeText = "12345678";
			this.barCodeControl1.CodeTextAlignment = System.Drawing.StringAlignment.Center;
			this.barCodeControl1.CodeTextColor = System.Drawing.Color.Black;
			this.barCodeControl1.CodeTextFont = new System.Drawing.Font("Arial", 8F);
			this.barCodeControl1.CodeTextSpace = 0F;
			this.barCodeControl1.Columns = 0;
			this.barCodeControl1.EnableChecksum = false;
			this.barCodeControl1.EnableEscape = false;
			this.barCodeControl1.GraphicsUnit = System.Drawing.GraphicsUnit.Millimeter;
			this.barCodeControl1.ImageHeight = 29.36875F;
			this.barCodeControl1.ImageQuality = Aspose.BarCode.ImageQualityMode.Default;
			this.barCodeControl1.ImageWidth = 29.10417F;
			this.barCodeControl1.Location = new System.Drawing.Point(128, 8);
			this.barCodeControl1.Margins = new Aspose.BarCode.MarginsF(4F, 4F, 2F, 2F);
			this.barCodeControl1.Name = "barCodeControl1";
			this.barCodeControl1.Pdf417CompactionMode = Aspose.BarCode.Pdf417CompactionMode.Auto;
			this.barCodeControl1.Pdf417ErrorLevel = Aspose.BarCode.Pdf417ErrorLevel.Level0;
			this.barCodeControl1.Pdf417Truncate = false;
			this.barCodeControl1.PostnetShortBarHeight = 5F;
			this.barCodeControl1.PrinterName = "";
			this.barCodeControl1.Resolution = new Aspose.BarCode.Resolution(96F, 96F, Aspose.BarCode.ResolutionMode.Customized);
			this.barCodeControl1.RotationAngleF = 0F;
			this.barCodeControl1.Rows = 0;
			this.barCodeControl1.Size = new System.Drawing.Size(110, 111);
			this.barCodeControl1.SupplementData = "";
			this.barCodeControl1.SupplementSpace = 1F;
			this.barCodeControl1.SymbologyType = Aspose.BarCode.Symbology.Code128;
			this.barCodeControl1.TabIndex = 0;
			this.barCodeControl1.WideNarrowRatio = 3F;
			this.barCodeControl1.xDimension = 0.3F;
			this.barCodeControl1.yDimension = 2F;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(8, 16);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(106, 24);
			this.button1.TabIndex = 1;
			this.button1.Text = "Insert to Excel";
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// saveFileDialog1
			// 
			this.saveFileDialog1.FileName = "BarCode.xls";
			this.saveFileDialog1.Filter = "Excel File|*.xls";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Location = new System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(120, 96);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Setting";
			// 
			// textBox1
			// 
			this.textBox1.Location = new System.Drawing.Point(8, 64);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(104, 20);
			this.textBox1.TabIndex = 2;
			this.textBox1.Text = "12345678";
			this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(8, 48);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(53, 22);
			this.label1.TabIndex = 1;
			this.label1.Text = "CodeText:";
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(264, 150);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.barCodeControl1);
			this.Name = "Form1";
			this.Text = "BarCodeToExcelFile";
			this.groupBox1.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		private void button1_Click(object sender, System.EventArgs e)
		{
			DialogResult result = saveFileDialog1.ShowDialog( this);
			if( result == DialogResult.OK)
			{
				try
				{
					FileInfo file = new FileInfo( saveFileDialog1.FileName);
					if( file.Exists)
					{
						file.Delete();					
					}

					//Set the resolution for the barcode image
					this.barCodeControl1.Resolution.DpiY =96f;
					this.barCodeControl1.Resolution.DpiX=96f;

					//Save to Memory
					System.IO.MemoryStream mstream = new System.IO.MemoryStream(); 
					barCodeControl1.BarCodeImage.Save(mstream,System.Drawing.Imaging.ImageFormat.Bmp); 
            
					//create workbook
					Aspose.Cells.Workbook workbook = new Workbook();
					int sheetIndex = workbook.Worksheets.Add();

					//insert picture
					Aspose.Cells.Worksheet worksheet = workbook.Worksheets[sheetIndex];
					worksheet.Pictures.Add(5, 5, mstream);

					//save excell files
					workbook.Save(this.saveFileDialog1.FileName);
					MessageBox.Show("Insert to Excel file finished!");
				}
				catch(Exception ex)
				{
					MessageBox.Show( "IO Error: " + ex.Message);
				}
			}
		}

		private void textBox1_TextChanged(object sender, System.EventArgs e)
		{
			this.barCodeControl1.CodeText = this.textBox1.Text;
		}
	}
}
