using System.Drawing;
using System.Drawing.Imaging;

public class Signature
{

    private struct tPoint
    {
        public int x;
        public int y;
    }

    private const long kSigPenUp = 0xffff;

    public Bitmap GetSignatureImage(string SignatureData, Color BackgroundColour, bool ShowUnderline)
    {

        int i = 0;
        int DataLen = 0;
        tPoint DataPoint;
        tPoint OldPoint;

        //Create Objects
        //Signature is 160 x 40 and is based on Palm OS 160 x 160 screen
        Bitmap objBitmap = new Bitmap(160, 40);
        Graphics objGraphic = Graphics.FromImage(objBitmap);

        //Create Colors
        Pen BluePen = new Pen(Color.SteelBlue, 2);
        Pen BlackPen = new Pen(Color.Black, 1);
        SolidBrush BlueBrush = new SolidBrush(Color.DarkBlue);
        SolidBrush myBackround = new SolidBrush(BackgroundColour);

        //Set Defaults
        objGraphic.FillRectangle(myBackround, 0, 0, 160, 40);

        if (SignatureData.Length > 0)
        {

            try
            {
                //Remove PPC Indicatorfor latency Software
                if (SignatureData.StartsWith("PPC")) SignatureData = SignatureData.Replace("PPC", "");
                if (SignatureData.StartsWith("ppc")) SignatureData = SignatureData.Replace("ppc", "");

                //System Tweak for Palm OS to Windows Mobile conversion
                SignatureData = SignatureData.Replace("239191191", "255");

                DataLen = SignatureData.Length;

                //Get rid of 194 repeats
                string myData2 = null;
                string myDataSegment = null;
                myData2 = "";
                for (i = 0; i < DataLen; i += 3)
                {
                    myDataSegment = SignatureData.Substring(i, 3);
                    if (myDataSegment != "194")
                    {
                        myData2 = myData2 + myDataSegment;
                    }
                }

                //Readjust for changes
                SignatureData = myData2;
                DataLen = SignatureData.Length;

                OldPoint.x = -1;
                OldPoint.y = -1;

                for (i = 0; i < DataLen; i += 3)
                {

                    DataPoint.x = int.Parse(SignatureData.Substring(i, 3));
                    if (DataPoint.x != 255)
                    {
                        i = i + 3;
                        DataPoint.y = int.Parse(SignatureData.Substring(i, 3));
                        if (OldPoint.x != -1)
                        {
                            objGraphic.DrawLine(BluePen, OldPoint.x, OldPoint.y, DataPoint.x, DataPoint.y);
                            //objGraphic.DrawLine(BluePen, OldPoint, DataPoint);
                        }
                        OldPoint = DataPoint;
                    }
                    else
                    {
                        if (OldPoint.x != -1)
                        {
                            objGraphic.FillEllipse(BlueBrush, OldPoint.x, OldPoint.y, 1, 1);
                        }
                        OldPoint.x = -1;
                        OldPoint.y = -1;
                    }
                }

                //Draw black underline

                if (ShowUnderline) objGraphic.DrawLine(BlackPen, 0, 39, 160, 39);
            }
            catch
            {

            }
        }

        return objBitmap;

    }


}
