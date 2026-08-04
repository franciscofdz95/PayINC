using System;
using Aspose.BarCode;
using System.Drawing;
using Aspose.BarCodeRecognition;

namespace Recognition
{
	class Class1
	{
		[STAThread]
		static void Main(string[] args)
		{
			// Create an Code39 image
			BarCodeBuilder bb = new BarCodeBuilder();
			bb.SymbologyType = Symbology.Code39Extended;
			bb.CodeText = "1234567812345678";
			bb.BarCodeImage.Save("test39.bmp");

			//Read from this image
            BarCodeReader br = new BarCodeReader("test39.bmp", BarCodeReadType.Code39Extended);
			//Tips: You can use Or "|" operator to read mulitiple types of barcodes.
			//eg. BarCodeReader br = new BarCodeReader("test39.bmp", BarCodeReadType.Code39Extended | BarCodeReadType.Code128);
            while (br.Read())
            {
                Console.Out.WriteLine("BarCode Found:" + br.GetCodeText());
            }
			br.Close();
			
		}
	}
}
