using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using Aspose.BarCode.Windows.Forms;

namespace Aspose.BarCode.OleDemoWin.CS
{
	/// <summary>
	/// Form1 Summary
	/// </summary>
	public class Form1 : Form
	{
		private DataGrid dataGrid1;
		
		private OleDbDataAdapter oleDbDataAdapter1;
		private OleDbCommand oleDbSelectCommand1;
		private OleDbCommand oleDbInsertCommand1;
		private OleDbCommand oleDbUpdateCommand1;
		private OleDbCommand oleDbDeleteCommand1;
		private OleDbConnection oleDbConnection1;
		private System.Windows.Forms.Button btnSave;
		private System.Windows.Forms.Button btnSet;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtCode;
		private Aspose.BarCode.Windows.Forms.BarCodeControl barCodeControl1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.PictureBox pictureBox1;
		DataSet ds = new DataSet() ;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Label lblCode;
		/// <summary>
		/// 
		/// </summary>
		private Container components = null;

		public Form1()
		{
			
			//
			// Windows 
			//
			InitializeComponent();

			//
			// TODO: 
			//
		}

		/// <summary>
		/// 
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows
		/// <summary>
		/// 
		/// </summary>
		private void InitializeComponent()
		{
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(Form1));
			this.dataGrid1 = new System.Windows.Forms.DataGrid();
			this.oleDbDataAdapter1 = new System.Data.OleDb.OleDbDataAdapter();
			this.oleDbDeleteCommand1 = new System.Data.OleDb.OleDbCommand();
			this.oleDbConnection1 = new System.Data.OleDb.OleDbConnection();
			this.oleDbInsertCommand1 = new System.Data.OleDb.OleDbCommand();
			this.oleDbSelectCommand1 = new System.Data.OleDb.OleDbCommand();
			this.oleDbUpdateCommand1 = new System.Data.OleDb.OleDbCommand();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnSet = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.txtCode = new System.Windows.Forms.TextBox();
			this.barCodeControl1 = new Aspose.BarCode.Windows.Forms.BarCodeControl();
			this.label2 = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.panel2 = new System.Windows.Forms.Panel();
			this.panel3 = new System.Windows.Forms.Panel();
			this.lblCode = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).BeginInit();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.SuspendLayout();
			// 
			// dataGrid1
			// 
			this.dataGrid1.DataMember = "";
			this.dataGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid1.Location = new System.Drawing.Point(0, 0);
			this.dataGrid1.Name = "dataGrid1";
			this.dataGrid1.ReadOnly = true;
			this.dataGrid1.Size = new System.Drawing.Size(552, 168);
			this.dataGrid1.TabIndex = 13;
			this.dataGrid1.CurrentCellChanged += new System.EventHandler(this.dataGrid1_CurrentCellChanged);
			// 
			// oleDbDataAdapter1
			// 
			this.oleDbDataAdapter1.DeleteCommand = this.oleDbDeleteCommand1;
			this.oleDbDataAdapter1.InsertCommand = this.oleDbInsertCommand1;
			this.oleDbDataAdapter1.SelectCommand = this.oleDbSelectCommand1;
			this.oleDbDataAdapter1.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
																										new System.Data.Common.DataTableMapping("Table", "barcodes", new System.Data.Common.DataColumnMapping[] {
																																																					new System.Data.Common.DataColumnMapping("id", "id"),
																																																					new System.Data.Common.DataColumnMapping("picture", "picture"),
																																																					new System.Data.Common.DataColumnMapping("codetext", "codetext")})});
			this.oleDbDataAdapter1.UpdateCommand = this.oleDbUpdateCommand1;
			// 
			// oleDbDeleteCommand1
			// 
			this.oleDbDeleteCommand1.CommandText = "DELETE FROM barcodes WHERE (id = ?) AND (codetext = ?)";
			this.oleDbDeleteCommand1.Connection = this.oleDbConnection1;
			this.oleDbDeleteCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("Original_id", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, false, ((System.Byte)(10)), ((System.Byte)(0)), "id", System.Data.DataRowVersion.Original, null));
			this.oleDbDeleteCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("Original_codetext", System.Data.OleDb.OleDbType.VarWChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "codetext", System.Data.DataRowVersion.Original, null));
			// 
			// oleDbConnection1
			// 
			this.oleDbConnection1.ConnectionString = @"Jet OLEDB:Global Partial Bulk Ops=2;Jet OLEDB:Registry Path=;Jet OLEDB:Database Locking Mode=1;Jet OLEDB:Database Password=;Data Source="".\..\..\barcodeImages.mdb"";Password=;Jet OLEDB:Engine Type=5;Jet OLEDB:Global Bulk Transactions=1;Provider=""Microsoft.Jet.OLEDB.4.0"";Jet OLEDB:System database=;Jet OLEDB:SFP=False;Extended Properties=;Mode=Share Deny None;Jet OLEDB:New Database Password=;Jet OLEDB:Create System Database=False;Jet OLEDB:Don't Copy Locale on Compact=False;Jet OLEDB:Compact Without Replica Repair=False;User ID=Admin;Jet OLEDB:Encrypt Database=False";
			// 
			// oleDbInsertCommand1
			// 
			this.oleDbInsertCommand1.CommandText = "INSERT INTO barcodes(picture, codetext) VALUES (?, ?)";
			this.oleDbInsertCommand1.Connection = this.oleDbConnection1;
			this.oleDbInsertCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("picture", System.Data.OleDb.OleDbType.VarBinary, 0, "picture"));
			this.oleDbInsertCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("codetext", System.Data.OleDb.OleDbType.VarWChar, 20, "codetext"));
			// 
			// oleDbSelectCommand1
			// 
			this.oleDbSelectCommand1.CommandText = "SELECT id, codetext,picture FROM barcodes";
			this.oleDbSelectCommand1.Connection = this.oleDbConnection1;
			// 
			// oleDbUpdateCommand1
			// 
			this.oleDbUpdateCommand1.CommandText = "UPDATE barcodes SET id = ?, picture = ?, codetext = ? WHERE (id = ?) AND (codetex" +
				"t = ?)";
			this.oleDbUpdateCommand1.Connection = this.oleDbConnection1;
			this.oleDbUpdateCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("id", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, false, ((System.Byte)(10)), ((System.Byte)(0)), "id", System.Data.DataRowVersion.Current, null));
			this.oleDbUpdateCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("picture", System.Data.OleDb.OleDbType.VarBinary, 0, "picture"));
			this.oleDbUpdateCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("codetext", System.Data.OleDb.OleDbType.VarWChar, 20, "codetext"));
			this.oleDbUpdateCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("Original_id", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, false, ((System.Byte)(10)), ((System.Byte)(0)), "id", System.Data.DataRowVersion.Original, null));
			this.oleDbUpdateCommand1.Parameters.Add(new System.Data.OleDb.OleDbParameter("Original_codetext", System.Data.OleDb.OleDbType.VarWChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "codetext", System.Data.DataRowVersion.Original, null));
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point(80, 32);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(63, 21);
			this.btnSave.TabIndex = 17;
			this.btnSave.Text = "Save";
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// btnSet
			// 
			this.btnSet.Location = new System.Drawing.Point(8, 32);
			this.btnSet.Name = "btnSet";
			this.btnSet.Size = new System.Drawing.Size(63, 21);
			this.btnSet.TabIndex = 16;
			this.btnSet.Text = "Set";
			this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(8, 8);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(54, 21);
			this.label1.TabIndex = 15;
			this.label1.Text = "CodeText:";
			// 
			// txtCode
			// 
			this.txtCode.Location = new System.Drawing.Point(80, 8);
			this.txtCode.Name = "txtCode";
			this.txtCode.Size = new System.Drawing.Size(84, 20);
			this.txtCode.TabIndex = 14;
			this.txtCode.Text = "12345678";
			// 
			// barCodeControl1
			// 
			this.barCodeControl1.AspectRatio = 0.5F;
			this.barCodeControl1.AutoSize = true;
			this.barCodeControl1.BarHeight = 10F;
			this.barCodeControl1.BorderColor = System.Drawing.Color.Black;
			this.barCodeControl1.BorderDashStyle = Aspose.BarCode.BorderDashStyle.Solid;
			this.barCodeControl1.BorderVisible = false;
			this.barCodeControl1.BorderWidth = 0.1F;
			this.barCodeControl1.Code128CodeSet = Aspose.BarCode.Code128CodeSet.Auto;
			this.barCodeControl1.CodeLocation = Aspose.BarCode.CodeLocation.Below;
			this.barCodeControl1.CodeText = "12345678";
			this.barCodeControl1.CodeTextColor = System.Drawing.Color.Black;
			this.barCodeControl1.CodeTextFont = new System.Drawing.Font("Microsoft Sans Serif", 3.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter);
			this.barCodeControl1.CodeTextSpace = 0F;
			this.barCodeControl1.Columns = 0;
			this.barCodeControl1.EnableEscape = false;
			this.barCodeControl1.GraphicsUnit = System.Drawing.GraphicsUnit.Millimeter;
			this.barCodeControl1.ImageQuality = Aspose.BarCode.ImageQualityMode.Default;
			this.barCodeControl1.Location = new System.Drawing.Point(8, 56);
			this.barCodeControl1.Name = "barCodeControl1";
			this.barCodeControl1.PrinterName = "";
			this.barCodeControl1.Resolution = ((Aspose.BarCode.Resolution)(resources.GetObject("barCodeControl1.Resolution")));
			this.barCodeControl1.Size = new System.Drawing.Size(98, 61);
			this.barCodeControl1.SupplementData = "";
			this.barCodeControl1.SupplementSpace = 1F;
			this.barCodeControl1.SymbologyType = Aspose.BarCode.Symbology.Code128;
			this.barCodeControl1.TabIndex = 13;
			this.barCodeControl1.xDimension = 0.3F;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(16, 8);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(72, 23);
			this.label2.TabIndex = 20;
			this.label2.Text = "CodeText";
			// 
			// pictureBox1
			// 
			this.pictureBox1.Location = new System.Drawing.Point(8, 40);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(173, 118);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 19;
			this.pictureBox1.TabStop = false;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.dataGrid1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new System.Drawing.Point(0, 438);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(552, 168);
			this.panel1.TabIndex = 19;
			// 
			// panel2
			// 
			this.panel2.Controls.Add(this.lblCode);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.pictureBox1);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new System.Drawing.Point(256, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(296, 438);
			this.panel2.TabIndex = 20;
			// 
			// panel3
			// 
			this.panel3.Controls.Add(this.barCodeControl1);
			this.panel3.Controls.Add(this.label1);
			this.panel3.Controls.Add(this.txtCode);
			this.panel3.Controls.Add(this.btnSet);
			this.panel3.Controls.Add(this.btnSave);
			this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel3.Location = new System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(256, 438);
			this.panel3.TabIndex = 21;
			// 
			// lblCode
			// 
			this.lblCode.Location = new System.Drawing.Point(96, 8);
			this.lblCode.Name = "lblCode";
			this.lblCode.TabIndex = 21;
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(552, 606);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.panel1);
			this.Name = "Form1";
			this.Text = "Aspose. BarCode OleDb Demo";
			this.Load += new System.EventHandler(this.Form2_Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		#endregion
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}
		private void Form2_Load(object sender, EventArgs e)
		{
			this.oleDbDataAdapter1.Fill(ds) ;
			this.dataGrid1.DataSource = ds.Tables ["barcodes"];
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			MemoryStream ms = new MemoryStream() ;
			
			this.barCodeControl1.BarCodeImage.Save(ms,ImageFormat.Bmp  );
			
			this.oleDbDataAdapter1.InsertCommand.Parameters ["codetext"].Value =  this.barCodeControl1.CodeText;
			this.oleDbDataAdapter1.InsertCommand.Parameters ["picture"].OleDbType = OleDbType.VarBinary;
			this.oleDbDataAdapter1.InsertCommand.Parameters ["picture"].Size = ms.GetBuffer() .Length ;
			this.oleDbDataAdapter1.InsertCommand.Parameters ["picture"].Value =  ms.GetBuffer() ;
			if (this.oleDbConnection1.State == ConnectionState.Closed )
			{
				this.oleDbConnection1.Open() ;
			}
			this.oleDbDataAdapter1.InsertCommand.ExecuteNonQuery() ;
			ds.Dispose();
			ds = new DataSet() ;
			this.oleDbDataAdapter1.Fill(ds) ;
			this.dataGrid1.DataSource = ds.Tables ["barcodes"];
		}

		
		//Retrieve barcode image from database
		private void dataGrid1_CurrentCellChanged(object sender, EventArgs e)
		{
		
			DataTable dt = this.dataGrid1.DataSource as DataTable;
			this.lblCode.Text =  dt.Rows[this.dataGrid1.CurrentCell.RowNumber ][1] as string;
			OleDbCommand cmd=new OleDbCommand("select picture from barcodes where id=" +  dt.Rows[this.dataGrid1.CurrentCell.RowNumber ][0]
				,this.oleDbConnection1 );
			if (this.oleDbConnection1.State == ConnectionState.Closed )
			{
				this.oleDbConnection1.Open() ;
			}
			OleDbDataReader reader=cmd.ExecuteReader();
			reader.Read();
			MemoryStream buf=new MemoryStream((byte[])reader[0]);
			Image image=Image.FromStream(buf,true);
			pictureBox1.Image=image;
			reader.Close() ;
		}

		private void btnSet_Click(object sender, System.EventArgs e)
		{
			this.barCodeControl1.CodeText = this.txtCode.Text;
		}

		

		
	}
}
