////------------------------------------------------------------------------------
/// <copyright>
///		Copyright 2005 Aspose.
/// </copyright>
////------------------------------------------------------------------------------
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Aspose.BarCode.Windows.Forms;

namespace Aspose.BarCode.CSharpDemo
{
	/// <summary>
	/// This class demonstrates the Aspose.BarCode control.
	/// </summary>
	public class Form1 : Form
	{
		private SaveFileDialog saveFileDialog1;
		private GroupBox groupBox1;
		private Label label1;
		private Label label3;
		private Label label4;
		private ComboBox cmbStyle;
		private TextBox txtCode;
		private ComboBox cmbRotation;
		private GroupBox groupBox2;
		internal LinkLabel LinkLabel1;

		private Label label2;
		private Button btnReset;
		private Button btnPrint;
		private Button btnSave;
		private Label label5;
		private Label label6;
		private Label labelMsg;
		private ComboBox cmbCodeLoc;
		private ComboBox cmbSym;
		private BarCodeControl barCodeControl2;
		private TextBox txtSupplement;
		private Label label8;
		private NumericUpDown numSpace;
		private ColorDialog colorDialog1;
		private GroupBox groupBox3;
		private LinkLabel lnkForeColor;
		private LinkLabel lnkBackColor;
		private ComboBox cmbImgQuality;
		private Label label7;
		private LinkLabel lnkCodeColor;
		private LinkLabel lnkBorderColor;

		/// <summary>
		/// 
		/// </summary>
		private Container components = null;

		/// <summary>
		/// Sets the appearance of above caption.
		/// </summary>
		/// <param name="caption">The caption reference to BarCode.CaptionAbove</param>
		private void SetCaptionAbove(Caption caption)
		{
			Font font = new Font(FontFamily.GenericSerif, 8f);

			caption.Visible = true;
			caption.Font = font;
			caption.Text = "AboveCaption";
			caption.TextAlign = StringAlignment.Center;
		}

		/// <summary>
		/// Sets the appearance of below caption.
		/// </summary>
		/// <param name="caption">The caption reference to BarCode.CaptionBelow</param>
		private void SetCaptionBelow(Caption caption)
		{
			Font font = new Font(FontFamily.GenericSerif, 8f);

			caption.Visible = true;
			caption.Font = font;
			caption.Text = "BelowCaption";
			caption.TextAlign = StringAlignment.Center;
		}

		/// <summary>
		/// Initialize or reset the appearance of the barcode.
		/// </summary>
		private void SetDefaultBarCode()
		{
			barCodeControl2.CaptionAbove.Visible = false;
			barCodeControl2.CaptionBelow.Visible = false;

			Font font = new Font(FontFamily.GenericSerif, 8f);
			barCodeControl2.CodeTextFont = font;
			barCodeControl2.BackColor = Color.White;
			barCodeControl2.ForeColor = Color.Black;
			barCodeControl2.CodeTextColor  = Color.Black;
			barCodeControl2.BorderColor = Color.Black;


			barCodeControl2.SymbologyType = Symbology.Pdf417;
			barCodeControl2.CodeText = "12345678";
			barCodeControl2.RotationAngleF = 0;
			barCodeControl2.CodeLocation = CodeLocation.Below;
			barCodeControl2.ImageQuality = ImageQualityMode.Default;
			barCodeControl2.BorderVisible = false;
		}

		/// <summary>
		/// Reset the components status.
		/// </summary>
		private void ResetAll()
		{
			cmbSym.SelectedIndex = 0;
			cmbCodeLoc.SelectedIndex = 1;
			cmbRotation.SelectedIndex = 0;
			cmbStyle.SelectedIndex = 0;
			cmbImgQuality.SelectedIndex = 0;
			txtCode.Text = "12345678";
		}

		/// <summary>
		/// When a symbology type was selected,check if the code text is valid code to the specify,
		/// if the specify include supplemental barcode,allow input the supplement data and space.
		/// </summary>
		/// <returns>True if code text is valid,else return false and display error message on the bottom of form.</returns>
		private bool CheckCodeText()
		{
			Symbology symbology;
			if (cmbSym.SelectedItem == null)
			{
				symbology = Symbology.Code128;
			}
			else
			{
				symbology = (Symbology) Enum.Parse(typeof (Symbology), cmbSym.SelectedItem.ToString(), true);
			}

			if (symbology == Symbology.EAN13)
			{
				if (txtCode.Text.Length != 12)
				{
					labelMsg.Visible = true;
					labelMsg.Text =
						"The valid characters set of EAN13 Standard Specification is limited to 0-9, and contains 13 digits (12 data, 1 check sum digit) only.";
					return false;
				}
				txtSupplement.Enabled = true;
				numSpace.Enabled = true;
			}
			else if (symbology == Symbology.EAN8)
			{
				if (txtCode.Text.Length != 7)
				{
					labelMsg.Visible = true;
					labelMsg.Text =
						"The valid characters set of EAN8 Standard Specification is limited to 0-9, and contains 8 digits (7 for data, 1 check sum digit) only.";
					return false;
				}
				txtSupplement.Enabled = true;
				numSpace.Enabled = true;
			}
			else if (symbology == Symbology.UPCA)
			{
				if (txtCode.Text.Length != 10)
				{
					labelMsg.Visible = true;
					labelMsg.Text =
						"The valid characters set of UPCA Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only.";
					return false;
				}
				txtSupplement.Enabled = true;
				numSpace.Enabled = true;
			}
			else if (symbology == Symbology.UPCE)
			{
				if (txtCode.Text.Length != 10)
				{
					labelMsg.Visible = true;
					labelMsg.Text =
						"The valid characters set of UPCE Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only.";
					return false;
				}
				txtSupplement.Enabled = false;
				numSpace.Enabled = false;
			}
			else
			{
				txtSupplement.Enabled = false;
				numSpace.Enabled = false;
				labelMsg.Visible = false;
			}
			return true;
		}

		public Form1()
		{
			InitializeComponent();
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		#region Windows 

		/// <summary>	
		/// </summary>
		private void InitializeComponent()
		{
			this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.numSpace = new System.Windows.Forms.NumericUpDown();
			this.label8 = new System.Windows.Forms.Label();
			this.txtSupplement = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.cmbCodeLoc = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.cmbSym = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.cmbRotation = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtCode = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.cmbStyle = new System.Windows.Forms.ComboBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.barCodeControl2 = new Aspose.BarCode.Windows.Forms.BarCodeControl();
			this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
			this.btnReset = new System.Windows.Forms.Button();
			this.btnPrint = new System.Windows.Forms.Button();
			this.btnSave = new System.Windows.Forms.Button();
			this.labelMsg = new System.Windows.Forms.Label();
			this.colorDialog1 = new System.Windows.Forms.ColorDialog();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.lnkBorderColor = new System.Windows.Forms.LinkLabel();
			this.lnkCodeColor = new System.Windows.Forms.LinkLabel();
			this.lnkForeColor = new System.Windows.Forms.LinkLabel();
			this.lnkBackColor = new System.Windows.Forms.LinkLabel();
			this.cmbImgQuality = new System.Windows.Forms.ComboBox();
			this.label7 = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numSpace)).BeginInit();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.SuspendLayout();
			// 
			// saveFileDialog1
			// 
			this.saveFileDialog1.Filter = "Bitmap(*.bmp)| *.bmp|Jpeg(*.jpg)|*.jpg|Gif(*.gif)|*.gif|Png(*.png)|*.png|Tiff(*.t" +
				"if)|*.tif";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.numSpace);
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.txtSupplement);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.cmbCodeLoc);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.cmbSym);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.cmbRotation);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.txtCode);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.cmbStyle);
			this.groupBox1.Location = new System.Drawing.Point(7, 7);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(257, 208);
			this.groupBox1.TabIndex = 6;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Setting";
			// 
			// numSpace
			// 
			this.numSpace.DecimalPlaces = 1;
			this.numSpace.Enabled = false;
			this.numSpace.Location = new System.Drawing.Point(200, 89);
			this.numSpace.Name = "numSpace";
			this.numSpace.Size = new System.Drawing.Size(46, 20);
			this.numSpace.TabIndex = 38;
			this.numSpace.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.numSpace.Value = new System.Decimal(new int[] {
																   10,
																   0,
																   0,
																   65536});
			this.numSpace.ValueChanged += new System.EventHandler(this.numSpace_ValueChanged);
			// 
			// label8
			// 
			this.label8.Location = new System.Drawing.Point(160, 89);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(40, 21);
			this.label8.TabIndex = 37;
			this.label8.Text = "Space";
			// 
			// txtSupplement
			// 
			this.txtSupplement.Enabled = false;
			this.txtSupplement.Location = new System.Drawing.Point(96, 89);
			this.txtSupplement.Name = "txtSupplement";
			this.txtSupplement.Size = new System.Drawing.Size(60, 20);
			this.txtSupplement.TabIndex = 2;
			this.txtSupplement.Text = "";
			this.txtSupplement.TextChanged += new System.EventHandler(this.txtSupplement_TextChanged);
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(13, 89);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(75, 21);
			this.label6.TabIndex = 33;
			this.label6.Text = "Supplement";
			// 
			// cmbCodeLoc
			// 
			this.cmbCodeLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCodeLoc.Items.AddRange(new object[] {
															"Above",
															"Below",
															"None"});
			this.cmbCodeLoc.Location = new System.Drawing.Point(96, 119);
			this.cmbCodeLoc.Name = "cmbCodeLoc";
			this.cmbCodeLoc.Size = new System.Drawing.Size(101, 21);
			this.cmbCodeLoc.TabIndex = 3;
			this.cmbCodeLoc.SelectedIndexChanged += new System.EventHandler(this.cmbCodeLoc_SelectedIndexChanged);
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(7, 119);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(81, 21);
			this.label5.TabIndex = 31;
			this.label5.Text = "Code Location";
			// 
			// cmbSym
			// 
			this.cmbSym.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbSym.Items.AddRange(new object[] {
														"PDF417",
														"Code128",
														"Code39Extended",
														"Code39Standard",
														"Code93Extended",
														"Code93Standard",
														"Code11",
														"Codabar",
														"EAN13",
														"EAN8",
														"Interleaved2of5",
														"MSI",
														"Standard2of5",
														"UPCA",
														"UPCE"});
			this.cmbSym.Location = new System.Drawing.Point(96, 30);
			this.cmbSym.Name = "cmbSym";
			this.cmbSym.Size = new System.Drawing.Size(101, 21);
			this.cmbSym.TabIndex = 1;
			this.cmbSym.SelectedIndexChanged += new System.EventHandler(this.cmbSym_SelectedIndexChanged);
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(7, 30);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(81, 21);
			this.label2.TabIndex = 28;
			this.label2.Text = "SymboloyType";
			// 
			// cmbRotation
			// 
			this.cmbRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbRotation.Items.AddRange(new object[] {
															 "Zero_Degree",
															 "90_Degree",
															 "180_Degree",
															 "270_Degree"});
			this.cmbRotation.Location = new System.Drawing.Point(96, 178);
			this.cmbRotation.Name = "cmbRotation";
			this.cmbRotation.Size = new System.Drawing.Size(153, 21);
			this.cmbRotation.TabIndex = 5;
			this.cmbRotation.SelectedIndexChanged += new System.EventHandler(this.cmbRotation_SelectedIndexChanged);
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(13, 59);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(56, 22);
			this.label4.TabIndex = 8;
			this.label4.Text = "Code Text";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(24, 176);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(47, 22);
			this.label3.TabIndex = 7;
			this.label3.Text = "Rotation";
			// 
			// txtCode
			// 
			this.txtCode.Location = new System.Drawing.Point(96, 59);
			this.txtCode.MaxLength = 20;
			this.txtCode.Name = "txtCode";
			this.txtCode.Size = new System.Drawing.Size(153, 20);
			this.txtCode.TabIndex = 0;
			this.txtCode.Text = "12345678";
			this.txtCode.TextChanged += new System.EventHandler(this.txtCode_TextChanged);
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(24, 149);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(40, 21);
			this.label1.TabIndex = 3;
			this.label1.Text = "Style";
			// 
			// cmbStyle
			// 
			this.cmbStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbStyle.Items.AddRange(new object[] {
														  "Compact",
														  "Show CaptionAbove",
														  "Show CaptionBelow",
														  "Show All"});
			this.cmbStyle.Location = new System.Drawing.Point(96, 149);
			this.cmbStyle.Name = "cmbStyle";
			this.cmbStyle.Size = new System.Drawing.Size(153, 21);
			this.cmbStyle.TabIndex = 4;
			this.cmbStyle.SelectedIndexChanged += new System.EventHandler(this.cmbStyle_SelectedIndexChanged);
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.barCodeControl2);
			this.groupBox2.Controls.Add(this.LinkLabel1);
			this.groupBox2.Location = new System.Drawing.Point(272, 7);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(264, 268);
			this.groupBox2.TabIndex = 8;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Bar Code";
			// 
			// barCodeControl2
			// 
			this.barCodeControl2.AspectRatio = 0.5F;
			this.barCodeControl2.AutoSize = true;
			this.barCodeControl2.BarHeight = 10F;
			this.barCodeControl2.BorderColor = System.Drawing.Color.Black;
			this.barCodeControl2.BorderDashStyle = Aspose.BarCode.BorderDashStyle.Solid;
			this.barCodeControl2.BorderVisible = false;
			this.barCodeControl2.BorderWidth = 0.1F;
			this.barCodeControl2.CaptionAbove = new Aspose.BarCode.Caption("", false, System.Drawing.StringAlignment.Center, 0F, System.Drawing.Color.Black, new System.Drawing.Font("Microsoft Sans Serif", 3.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter));
			this.barCodeControl2.CaptionBelow = new Aspose.BarCode.Caption("Aspose.Demo", true, System.Drawing.StringAlignment.Center, 0F, System.Drawing.Color.OrangeRed, new System.Drawing.Font("Microsoft Sans Serif", 3.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter));
			this.barCodeControl2.CodabarStartSymbol = Aspose.BarCode.CodabarSymbol.A;
			this.barCodeControl2.CodabarStopSymbol = Aspose.BarCode.CodabarSymbol.A;
			this.barCodeControl2.Code128CodeSet = Aspose.BarCode.Code128CodeSet.Auto;
			this.barCodeControl2.CodeLocation = Aspose.BarCode.CodeLocation.Below;
			this.barCodeControl2.CodeText = "12345678";
			this.barCodeControl2.CodeTextAlignment = System.Drawing.StringAlignment.Center;
			this.barCodeControl2.CodeTextColor = System.Drawing.Color.Black;
			this.barCodeControl2.CodeTextFont = new System.Drawing.Font("Microsoft Sans Serif", 3.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter);
			this.barCodeControl2.CodeTextSpace = 0F;
			this.barCodeControl2.Columns = 0;
			this.barCodeControl2.EnableChecksum = false;
			this.barCodeControl2.EnableEscape = false;
			this.barCodeControl2.GraphicsUnit = System.Drawing.GraphicsUnit.Millimeter;
			this.barCodeControl2.ImageHeight = 29.89792F;
			this.barCodeControl2.ImageQuality = Aspose.BarCode.ImageQualityMode.Default;
			this.barCodeControl2.ImageWidth = 47.625F;
			this.barCodeControl2.Location = new System.Drawing.Point(16, 16);
			this.barCodeControl2.Margins = new Aspose.BarCode.MarginsF(1F, 1F, 1F, 1F);
			this.barCodeControl2.Name = "barCodeControl2";
			this.barCodeControl2.Pdf417CompactionMode = Aspose.BarCode.Pdf417CompactionMode.Auto;
			this.barCodeControl2.Pdf417ErrorLevel = Aspose.BarCode.Pdf417ErrorLevel.Level0;
			this.barCodeControl2.Pdf417Truncate = false;
			this.barCodeControl2.PostnetShortBarHeight = 5F;
			this.barCodeControl2.PrinterName = "";
			this.barCodeControl2.Resolution = new Aspose.BarCode.Resolution(96F, 96F, Aspose.BarCode.ResolutionMode.Customized);
			this.barCodeControl2.RotationAngleF = 0F;
			this.barCodeControl2.Rows = 0;
			this.barCodeControl2.Size = new System.Drawing.Size(180, 113);
			this.barCodeControl2.SupplementData = "";
			this.barCodeControl2.SupplementSpace = 1F;
			this.barCodeControl2.SymbologyType = Aspose.BarCode.Symbology.Pdf417;
			this.barCodeControl2.TabIndex = 11;
			this.barCodeControl2.WideNarrowRatio = 3F;
			this.barCodeControl2.xDimension = 0.3F;
			this.barCodeControl2.yDimension = 2F;
			// 
			// LinkLabel1
			// 
			this.LinkLabel1.AutoSize = true;
			this.LinkLabel1.Location = new System.Drawing.Point(167, 245);
			this.LinkLabel1.Name = "LinkLabel1";
			this.LinkLabel1.Size = new System.Drawing.Size(94, 16);
			this.LinkLabel1.TabIndex = 10;
			this.LinkLabel1.TabStop = true;
			this.LinkLabel1.Text = "www.Aspose.com";
			this.LinkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel1_LinkClicked);
			// 
			// btnReset
			// 
			this.btnReset.Location = new System.Drawing.Point(304, 288);
			this.btnReset.Name = "btnReset";
			this.btnReset.Size = new System.Drawing.Size(53, 23);
			this.btnReset.TabIndex = 6;
			this.btnReset.Text = "&Reset";
			this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
			// 
			// btnPrint
			// 
			this.btnPrint.Location = new System.Drawing.Point(376, 288);
			this.btnPrint.Name = "btnPrint";
			this.btnPrint.Size = new System.Drawing.Size(54, 23);
			this.btnPrint.TabIndex = 7;
			this.btnPrint.Text = "&Print";
			this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point(440, 288);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(53, 23);
			this.btnSave.TabIndex = 8;
			this.btnSave.Text = "&Save";
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// labelMsg
			// 
			this.labelMsg.ForeColor = System.Drawing.Color.Red;
			this.labelMsg.Location = new System.Drawing.Point(7, 334);
			this.labelMsg.Name = "labelMsg";
			this.labelMsg.Size = new System.Drawing.Size(529, 37);
			this.labelMsg.TabIndex = 36;
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.lnkBorderColor);
			this.groupBox3.Controls.Add(this.lnkCodeColor);
			this.groupBox3.Controls.Add(this.lnkForeColor);
			this.groupBox3.Controls.Add(this.lnkBackColor);
			this.groupBox3.Controls.Add(this.cmbImgQuality);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Location = new System.Drawing.Point(7, 223);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(257, 93);
			this.groupBox3.TabIndex = 37;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Image Setting";
			// 
			// lnkBorderColor
			// 
			this.lnkBorderColor.Location = new System.Drawing.Point(176, 59);
			this.lnkBorderColor.Name = "lnkBorderColor";
			this.lnkBorderColor.Size = new System.Drawing.Size(67, 15);
			this.lnkBorderColor.TabIndex = 46;
			this.lnkBorderColor.TabStop = true;
			this.lnkBorderColor.Text = "BorderColor";
			this.lnkBorderColor.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBorderColor_LinkClicked);
			// 
			// lnkCodeColor
			// 
			this.lnkCodeColor.Location = new System.Drawing.Point(120, 59);
			this.lnkCodeColor.Name = "lnkCodeColor";
			this.lnkCodeColor.Size = new System.Drawing.Size(64, 15);
			this.lnkCodeColor.TabIndex = 45;
			this.lnkCodeColor.TabStop = true;
			this.lnkCodeColor.Text = "CodeColor";
			this.lnkCodeColor.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCodeColor_LinkClicked);
			// 
			// lnkForeColor
			// 
			this.lnkForeColor.Location = new System.Drawing.Point(64, 59);
			this.lnkForeColor.Name = "lnkForeColor";
			this.lnkForeColor.Size = new System.Drawing.Size(60, 15);
			this.lnkForeColor.TabIndex = 44;
			this.lnkForeColor.TabStop = true;
			this.lnkForeColor.Text = "ForeColor";
			this.lnkForeColor.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForeColor_LinkClicked);
			// 
			// lnkBackColor
			// 
			this.lnkBackColor.Location = new System.Drawing.Point(7, 59);
			this.lnkBackColor.Name = "lnkBackColor";
			this.lnkBackColor.Size = new System.Drawing.Size(57, 15);
			this.lnkBackColor.TabIndex = 43;
			this.lnkBackColor.TabStop = true;
			this.lnkBackColor.Text = "BackColor";
			this.lnkBackColor.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBackColor_LinkClicked);
			// 
			// cmbImgQuality
			// 
			this.cmbImgQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbImgQuality.Items.AddRange(new object[] {
															   "Default",
															   "AntiAlias"});
			this.cmbImgQuality.Location = new System.Drawing.Point(96, 24);
			this.cmbImgQuality.Name = "cmbImgQuality";
			this.cmbImgQuality.Size = new System.Drawing.Size(100, 21);
			this.cmbImgQuality.TabIndex = 42;
			this.cmbImgQuality.SelectedIndexChanged += new System.EventHandler(this.cmbImgQuality_SelectedIndexChanged);
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(13, 24);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(75, 21);
			this.label7.TabIndex = 41;
			this.label7.Text = "ImageQality";
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(544, 376);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.labelMsg);
			this.Controls.Add(this.btnReset);
			this.Controls.Add(this.btnPrint);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Location = new System.Drawing.Point(50, 50);
			this.Name = "Form1";
			this.Text = "Bar Code Demo";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numSpace)).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		/// <summary>
		/// Application entry point.
		/// </summary>
		[STAThread]
		private static void Main()
		{
			Application.Run(new Form1());
		}

		/// <summary>
		/// Handle cmbStyle.SelectedIndexChanged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void cmbStyle_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox o = (ComboBox) sender;
			int index = o.SelectedIndex;


			switch (index)
			{
				case 0: //Compact.Neither above or below captions is show.
					SetCaptionAbove(barCodeControl2.CaptionAbove);
					SetCaptionBelow(barCodeControl2.CaptionBelow);
					barCodeControl2.CaptionAbove.Visible = false;
					barCodeControl2.CaptionBelow.Visible = false;
					break;
				case 1: //Show above caption only.

					SetCaptionAbove(barCodeControl2.CaptionAbove);
					SetCaptionBelow(barCodeControl2.CaptionBelow);
					barCodeControl2.CaptionAbove.Visible = true;
					barCodeControl2.CaptionBelow.Visible = false;
					break;
				case 2: //Show below caption only.
					SetCaptionAbove(barCodeControl2.CaptionAbove);
					SetCaptionBelow(barCodeControl2.CaptionBelow);
					barCodeControl2.CaptionAbove.Visible = false;
					barCodeControl2.CaptionBelow.Visible = true;
					break;
				case 3: //Show both above and below captions.
					SetCaptionAbove(barCodeControl2.CaptionAbove);
					SetCaptionBelow(barCodeControl2.CaptionBelow);
					barCodeControl2.CaptionAbove.Visible = true;
					barCodeControl2.CaptionBelow.Visible = true;
					break;
			}
			Refresh();
		}

		/// <summary>
		/// Set the componets to default status when the form is loaded.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Form1_Load(object sender, EventArgs e)
		{
			ResetAll();
			SetDefaultBarCode();
		}

		/// <summary>
		/// Handle cmbRotation.SelectedIndexChanged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void cmbRotation_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox o = (ComboBox) sender;

			switch (o.SelectedIndex)
			{
				case 0: //Rotate the barcode to horizontal.
					barCodeControl2.RotationAngleF = 0;
					break;
				case 1: //Rotate the barcode by 90 degree to horizontal,clockwise
					barCodeControl2.RotationAngleF = 90;
					break;
				case 2: //Rotate the barcode by 180 degree to horizontal
					barCodeControl2.RotationAngleF = 180;
					break;
				case 3: //Rotate the barcode by 90 degree to horizontal,anticlockwise(270 degree clockwise)
					barCodeControl2.RotationAngleF = 270;
					break;
				default: //Default,rotate the barcode to horizontal.
					barCodeControl2.RotationAngleF = 0;
					break;
			}
		}

		/// <summary>
		/// Handle txtCode.TextChanged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void txtCode_TextChanged(object sender, EventArgs e)
		{
			if (CheckCodeText())
			{
				labelMsg.Visible = false;
				barCodeControl2.SymbologyType =
					(Symbology) Enum.Parse(typeof (Symbology), cmbSym.SelectedItem.ToString(), true);
				;
				try
				{
					barCodeControl2.CodeText = ((TextBox) sender).Text.Trim();
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		/// <summary>
		/// Handle btnSave.Click.Save the barcode to specified file.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnSave_Click(object sender, EventArgs e)
		{
			DialogResult result = saveFileDialog1.ShowDialog(this);
			if (result == DialogResult.OK)
			{
				try
				{
					FileInfo file = new FileInfo(saveFileDialog1.FileName);
					if (file.Exists)
					{
						file.Delete();
					}

					int filterIndex = saveFileDialog1.FilterIndex;
					switch (filterIndex)
					{
						case 1: //BMP
							barCodeControl2.Save(saveFileDialog1.FileName, ImageFormat.Bmp);
							break;
						case 2: //JPEG
							barCodeControl2.Save(saveFileDialog1.FileName, ImageFormat.Jpeg);
							break;
						case 3: //GIF
							barCodeControl2.Save(saveFileDialog1.FileName, ImageFormat.Gif);
							break;
						case 4: //PNG
							barCodeControl2.Save(saveFileDialog1.FileName, ImageFormat.Png);
							break;
						case 5: //TIFF
							barCodeControl2.Save(saveFileDialog1.FileName, ImageFormat.Tiff);
							break;
						default:
							barCodeControl2.Save(saveFileDialog1.FileName, ImageFormat.Bmp);
							break;
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("IO Error: " + ex.Message);
				}
			}
		}

		/// <summary>
		/// Handle btnPrint.Click.Print the barcode.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnPrint_Click(object sender, EventArgs e)
		{
			PrintDocument printDoc = new PrintDocument();
			printDoc.PrintPage += new PrintPageEventHandler(printDoc_PrintPage);
			try
			{
				printDoc.Print();
			}
			catch (InvalidPrinterException)
			{
				MessageBox.Show("Invalid printer or printer not found!", "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		/// <summary>
		/// Print the barcode image.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
		{
			e.Graphics.DrawImage(barCodeControl2.BarCodeImage , 0, 0);
		}

		private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("http://www.aspose.com");
		}

		/// <summary>
		/// Handle btnReset.Click
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnReset_Click(object sender, EventArgs e)
		{
			ResetAll();
			SetDefaultBarCode();
		}

		/// <summary>
		/// Handle cmbSym.SelectedIndexChanged
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void cmbSym_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox o = (ComboBox) sender;

			if (CheckCodeText())
			{
				barCodeControl2.SymbologyType = (Symbology) Enum.Parse(typeof (Symbology), o.SelectedItem.ToString(), true);
			}
		}

		/// <summary>
		/// Handle cmbCodeLoc.SelectedIndexChanged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void cmbCodeLoc_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox o = (ComboBox) sender;
			switch (o.SelectedIndex)
			{
				case 0:
					barCodeControl2.CodeLocation = CodeLocation.Above;
					break;
				case 1:
					barCodeControl2.CodeLocation = CodeLocation.Below;
					break;
				case 2:
					barCodeControl2.CodeLocation = CodeLocation.None;
					break;
				default:
					barCodeControl2.CodeLocation = CodeLocation.Above;
					break;
			}
		}

		/// <summary>
		/// Handle txtSupplement.TextChanged.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void txtSupplement_TextChanged(object sender, EventArgs e)
		{
			string supplementData = ((TextBox) sender).Text.Trim();
			if (Regex.IsMatch(txtSupplement.Text.Trim(), @"^\d{2}$") ||
			    Regex.IsMatch(txtSupplement.Text.Trim(), @"^\d{5}$"))
			{
				labelMsg.Visible = false;
				barCodeControl2.SupplementData = supplementData;
				barCodeControl2.SupplementSpace = (float) numSpace.Value;
			}
			else
			{
				labelMsg.Visible = true;
				labelMsg.Text = "The supplement data should be 2 or 5 digits.";
			}
		}

		private void numSpace_ValueChanged(object sender, EventArgs e)
		{
			barCodeControl2.SupplementSpace = (float) numSpace.Value;
		}

		/// <summary>
		/// Handle cmbImgQuality.SelectedIndexChanged to set the barcode image quality.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void cmbImgQuality_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox o = (ComboBox) sender;
			switch (o.SelectedIndex)
			{
				case 0:
					barCodeControl2.ImageQuality = ImageQualityMode.Default;
					break;
				case 1:
					barCodeControl2.ImageQuality = ImageQualityMode.AntiAlias;
					break;
				default:
					barCodeControl2.ImageQuality = ImageQualityMode.Default;
					break;
			}
		}

		/// <summary>
		/// Handle lnkBackColor.LinkClicked.
		/// Set the barcode's backcolor.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void lnkBackColor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			DialogResult result = colorDialog1.ShowDialog();
			if (result == DialogResult.OK)
			{
				barCodeControl2.BackColor = colorDialog1.Color;
			}
		}

		/// <summary>
		///  Handle lnkForeColor.LinkClicked.
		/// Set the barcode's forecolor.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void lnkForeColor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			DialogResult result = colorDialog1.ShowDialog();
			if (result == DialogResult.OK)
			{
				barCodeControl2.ForeColor = colorDialog1.Color;
			}
		}

		/// <summary>
		/// Handle lnkCodeColor.LinkClicked.
		/// Set the barcode's codecolor.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void lnkCodeColor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			DialogResult result = colorDialog1.ShowDialog();
			if (result == DialogResult.OK)
			{
				barCodeControl2.CodeTextColor = colorDialog1.Color;
			}
		}

		/// <summary>
		/// Handle lnkBorderColor.LinkClicked.
		/// Set the barcode's bordercolor.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void lnkBorderColor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			DialogResult result = colorDialog1.ShowDialog();
			if (result == DialogResult.OK)
			{
				barCodeControl2.BorderVisible = true;
				barCodeControl2.BorderColor = colorDialog1.Color;
			}
		}
	}
}