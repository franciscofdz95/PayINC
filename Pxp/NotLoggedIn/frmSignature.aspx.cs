using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.Drawing.Imaging;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;

public partial class frmSignature : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!this.IsPostBack)
        //{
        //    string sSign = "";
        //    //Sample to show end points 

        //    if (Request.QueryString["TransID"] != null)
        //    {
        //        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        //        SqlDataReader dr = facade.GetSignature(Convert.ToInt64(Request.QueryString["TransID"]));


        //        if (dr.Read())
        //        {
        //            sSign = dr["Signature"].ToString();
        //        }
                

        //        //Create the Signature Bitmap 
        //        Signature c = new Signature();
        //        Bitmap objBitmap = c.GetSignatureImage(sSign, Color.White,false );
        //        //Place the bitmap on the page 
        //        Response.ContentType = "image/jpeg";
        //        objBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);

        //    }

        //}

    }

        //    string sSign = "";
        ////Sample to show end points 
        //sSign = "012011012010011009011009011009010009009007009007008007008006007005007005006004005003005003004002003002003002002002001002255009024009025009025009025009026008027007027007027007027006029005029005029005030004030003031003031003032003033002033002033002034001035001035001036001037001037002037255138027139027140028141028142029143030145031145031147031147032147033148033149034149035150035151036152037153037154037155037255139014139013141013142013145012147012149011151010151009153009153009154008155008155007155007155006155005155005155004155003155003155002155001255";
        ////Create the Signature Bitmap 
        //Signature c = new Signature();
        //Bitmap objBitmap = c.GetSignatureImage(sSign, Color.White,true );
        ////Place the bitmap on the page 
        //Response.ContentType = "image/jpeg";
        //objBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);


}
