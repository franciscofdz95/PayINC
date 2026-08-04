using PaymentXP.DataObjects;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace pxp.NotLoggedIn
{
    public partial class PageImageCaptcha : System.Web.UI.Page
    {
       // public bool HasError { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            //CreateImageCaptcha();
        }
        //private void CreateImageCaptcha()
        //{
        //    Bitmap objBitmap = new Bitmap(130, 80);
        //    Graphics objGraphics = Graphics.FromImage(objBitmap);
        //    objGraphics.Clear(Color.White);
        //    Random objRandom = new Random();
        //    objGraphics.DrawLine(Pens.Black, objRandom.Next(0, 50), objRandom.Next(10, 30), objRandom.Next(0, 200), objRandom.Next(0, 50));
        //    objGraphics.DrawRectangle(Pens.Blue, objRandom.Next(0, 20), objRandom.Next(0, 20), objRandom.Next(50, 80), objRandom.Next(0, 20));
        //    objGraphics.DrawLine(Pens.Blue, objRandom.Next(0, 20), objRandom.Next(10, 50), objRandom.Next(100, 200), objRandom.Next(0, 80));
        //    Brush objBrush =
        //        default(Brush);
        //    //create background style
        //    HatchStyle[] aHatchStyles = new HatchStyle[] {
        //        HatchStyle.BackwardDiagonal, HatchStyle.Cross, HatchStyle.DashedDownwardDiagonal, HatchStyle.DashedHorizontal, HatchStyle.DashedUpwardDiagonal, HatchStyle.DashedVertical,
        //            HatchStyle.DiagonalBrick, HatchStyle.DiagonalCross, HatchStyle.Divot, HatchStyle.DottedDiamond, HatchStyle.DottedGrid, HatchStyle.ForwardDiagonal, HatchStyle.Horizontal,
        //            HatchStyle.HorizontalBrick, HatchStyle.LargeCheckerBoard, HatchStyle.LargeConfetti, HatchStyle.LargeGrid, HatchStyle.LightDownwardDiagonal, HatchStyle.LightHorizontal
        //    };
        //    //create a rectangular area
        //    RectangleF oRectangleF = new RectangleF(0, 0, 300, 300);
        //    objBrush = new HatchBrush(aHatchStyles[objRandom.Next(aHatchStyles.Length - 3)], Color.FromArgb((objRandom.Next(100, 255)), (objRandom.Next(100, 255)), (objRandom.Next(100, 255))), Color.White);
        //    objGraphics.FillRectangle(objBrush, oRectangleF);
        //    //Generate the image for captcha
        //    string captchaText = GetValueFromCaptcha(objRandom);
        //    if (!HasError)
        //    {
        //        //add the captcha value in session
        //        Session["CaptchaVerify"] = captchaText.ToLower();
        //        Font objFont = new Font("Courier New", 15, FontStyle.Bold);
        //        //Draw the image for captcha
        //        objGraphics.DrawString(captchaText, objFont, Brushes.Black, 20, 20);
        //        objBitmap.Save(Response.OutputStream, ImageFormat.Gif);
        //    }
        //}
        //private string GetValueFromCaptcha(Random objRandom)
        //{
        //    string captchaValue = string.Empty;
        //    bool looping = true;
        //    do
        //    {
        //        var captchaTmp = string.Format("{0:X}", objRandom.Next(1000000, 9999999));
        //        var val = DataSecurity.GetInstance().ValidateCaptchaCodeAtLoad(captchaTmp);

        //        if(val == -1)
        //        {
        //            looping = false;
        //        }
        //        else if (val == 1)
        //        {
        //            looping = false;
        //            captchaValue = captchaTmp;
        //        }
        //    } while (looping);
        //    return captchaValue;
        //}
    }
}