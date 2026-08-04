//------------------------------------------------------------------------------
/// <copyright from='2004' to='2005' company='Aspose Ltd'>
///    Copyright (c) Aspose Ltd. All Rights Reserved.
///
///    This source code is intended only as a supplement to Aspose
///    Components and/or on-line documentation.  See these other
///    materials for detailed information regarding Aspose code samples.
///    
///    www.aspose.com
/// </copyright>
//------------------------------------------------------------------------------

using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Aspose.BarCode;


namespace CrystalReportDemo
{
	/// <summary>
	/// Summary description for WebForm1.
	/// </summary>
	public class WebForm1 : System.Web.UI.Page
	{
		protected CrystalDecisions.Web.CrystalReportViewer CrystalReportViewer1;
		private ReportDocument myReport;

		private void Page_Load(object sender, System.EventArgs e)
		{
			this.myReport = new ReportDocument();

			this.myReport.Load(Server.MapPath("./BarCodeReport.rpt"));
			this.myReport.SetDataSource(this.CreateBarCodeDataset("123456789"));

			this.CrystalReportViewer1.ReportSource = myReport;
			
			this.CrystalReportViewer1.DataBind();

		}

		private DataSet CreateBarCodeDataset(string codeText)
		{
			//FileStream fileStream = new FileStream(Server.MapPath("./barcode.bmp"), FileMode.Open, FileAccess.Read);

			//Instantiate linear barcode object
			BarCodeBuilder bb=new BarCodeBuilder();


			//Set the Code text for the barcode
			bb.CodeText=codeText;
			bb.Resolution.DpiX = 200f;
			bb.Resolution.DpiY = 200f;

			//Set the symbology type to Code128
			bb.SymbologyType=Symbology.Code128;                                


			//Create a memory stream object that would store barcode image in binary form
			System.IO.MemoryStream mStream = new  System.IO.MemoryStream();


			//Call save method of BitmapImage to store Png barcode image to memory stream
			bb.BarCodeImage.Save(mStream,System.Drawing.Imaging.ImageFormat.Bmp);

			byte[] imageBytes = new byte[mStream.Length];
			
			BarCodeDataSet ds = new BarCodeDataSet();
			BarCodeDataSet.drBarCode dr = ds.dtBarCode.NewdrBarCode();

			//set the barcode image byte
			dr.BarCodeImage = mStream.GetBuffer();
			ds.dtBarCode.AdddrBarCode(dr);
			dr.ProductID = codeText;
			return ds;

		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    
			this.Load += new System.EventHandler(this.Page_Load);

		}
		#endregion
	}
}
