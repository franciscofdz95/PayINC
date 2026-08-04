
using System;
using System.Drawing.Imaging;
using System.Threading;
using Aspose.BarCode;

namespace BarCodeConsoleDemo
{
	/// <summary>
	/// Summary of BarCodeConsole
	/// </summary>
	class BarCodeConsole
	{
		

		/// <summary>
		/// Application Entry.
		/// </summary>
		[STAThread]
		static void Main(string[] args)
		{
			SelectMode();
		}
		/// <summary>
		/// Display the main menu.
		/// </summary>
		private static void SelectMode()
		{
			string mode;
			Console.WriteLine() ;
			Console.WriteLine("Welcome to Aspose.BarCode Demo!") ;
			mode = GetChoice(prompt[0],desiredMode);
			switch(mode)
			{
				case "3":
					Console.WriteLine("Thank you for using Aspose.BarCode!") ;
					Thread.Sleep(1000) ;
					Console.WriteLine("Byebye!") ;
					Thread.Sleep(1000) ;
					break;
				case "2":
					DoAdvMode();
					break;
				default:
					DoQuickMode();
					break;
			}
		}
		/// <summary>
		/// Process Quick Mode
		/// </summary>
		private static void DoQuickMode()
		{
			SaveBarCodeImage(defaultSymbology,defaultCodeText,defaultFormat,defaultPath);
			SelectMode();
		}
		/// <summary>
		/// Process Advanced Mode
		/// </summary>
		private static void DoAdvMode()
		{
			string promptSym,promptFormat;
			string [ ] desiredSym = new string [symbologies.Length];
			string [ ] desiredFormat = new string [formats.Length];
			string sym,codeText,fpath,imgFormat;
			
			
			//Select Symbology
			Console.WriteLine("Advanced Setting:") ;
			promptSym = "	Select Symbology:\n		";
			for(int i = 0 ; i < symbologies.Length; i ++)
			{
				promptSym = promptSym + i + "." +symbologies[i] + "\n		";
				desiredSym[i] = i.ToString() ;
			}
			sym = GetChoice(promptSym + "Input your chioce here:",desiredSym);
			//Enter CodeText
			codeText = GetChoice(prompt[1]);
			if (codeText == "" )
			{
				codeText = defaultCodeText;
				Console.WriteLine("Use defaultCodeText " + defaultCodeText);
			}
			//Export Path
			fpath = GetChoice ("	Please enter the path to save the barcode image, default is " + defaultPath + ",please just press ENTER if you don't want to change it.\n	Enter new path here:");
			if (fpath == "" )
			{
				fpath = defaultPath;
			}
			promptFormat = "	Select image format:\n		";
			for(int i = 0; i < formats.Length; i++)
			{
				promptFormat = promptFormat + i + "." + formats[i] + "\n		";
				desiredFormat[i] = i.ToString() ;
			}
			imgFormat = GetChoice(promptFormat + "Input your chioce here:",desiredFormat);
			// Save Image
			SaveBarCodeImage(symbologies[int.Parse(sym)],codeText,formats[int.Parse(imgFormat)],fpath) ;
			//Back to main menu
			SelectMode();
		}
		/// <summary>
		/// Generate and save barcode image using Aspose.BarCode.
		/// </summary>
		/// <param name="sym"></param>
		/// <param name="codeText"></param>
		/// <param name="fpath"></param>
		private static void SaveBarCodeImage(Symbology sym,string codeText,ImageFormat imgFormat,string fpath)
		{
			string saveConfirm;
			saveConfirm = GetChoice("Do you want to save the BarCode image to " + fpath + "?(Y/N):",new string[] {"y","Y","n","N"});
			if(saveConfirm.ToUpper().Equals("Y") )
			{
				BarCodeBuilder barcode = new BarCodeBuilder(codeText,sym) ;
				

				
				fpath = fpath + "." + imgFormat;
				try
				{
					barcode.Save(fpath,imgFormat ) ;
					Console.WriteLine("The Aspose.BarCode generate the BarCode image as " + fpath + ".") ;
					Console.WriteLine("Symbology :" + sym +";	CodeText:" + codeText + ";	") ;
				}
				catch(Exception e)
				{
					Console.WriteLine("Exception occured while trying to save image,Exception is :\n") ;
					Console.WriteLine(e.StackTrace) ;
				}
				
			}
			else
			{
				Console.WriteLine("BarCode Image Not Save!") ;
			}
		}
		/// <summary>
		/// Fetch user input
		/// </summary>
		/// <param name="thePrompt"></param>
		/// <returns></returns>
		private static string GetChoice(string thePrompt)
		{
			Console.Write(thePrompt) ;
			return Console.ReadLine() ;
		}
		private static string GetChoice(string thePrompt,string [] desiredString)
		{
			string userInput = null;
			string ret = null;
			while (ret == null)
			{
				Console.Write(thePrompt) ;
				userInput = Console.ReadLine() ;	
				Console.WriteLine();
				foreach(string str in desiredString)
				{
					if(str.Equals(userInput) )
					{
						ret = userInput;
						break;
					}
				}
				if(ret == null)
				{
					Console.Write("Invalid Selection!\n") ;
				}
			}
			return userInput;
		}
		static string [] prompt = {
									  "Please select mode:\n	1.Quick mode\n	2.Advanced Setting Mode\n	3.Exit\nEnter your choice here:",
									  "	CodeText:"
								  };
		static Symbology[] symbologies = {
											 Symbology.Codabar,Symbology.Code11,Symbology.Code128,
											 Symbology.Code39Standard, Symbology.Code93Standard, Symbology.EAN13, 
											 Symbology.EAN8, Symbology.Interleaved2of5, Symbology.MSI, 
											 Symbology.Standard2of5, Symbology.UPCA, Symbology.UPCE,Symbology.BooklandEAN,Symbology.Code93Extended,
                                             Symbology.Code39Extended,Symbology.EAN128,Symbology.EAN14,Symbology.ITF14,
                                            Symbology.OneCode,Symbology.Planet,Symbology.Postnet,Symbology.Aztec,Symbology.DataMatrix,Symbology.Pdf417,
                                            Symbology.MacroPdf417,Symbology.QR
                                        
										 };
		static ImageFormat[] formats = {
										   ImageFormat.Bmp, ImageFormat.Emf, ImageFormat.Exif, 
										   ImageFormat.Gif, ImageFormat.Icon, ImageFormat.Jpeg, 
										   ImageFormat.Png, ImageFormat.Tiff, ImageFormat.Wmf 
									   };
		static string [] desiredMode = {"1","2","3"};
		static string defaultPath = "C:\\BarCode";
		private static string defaultCodeText = "123456";
		private static Symbology defaultSymbology = Symbology.Code128;
		private static ImageFormat defaultFormat = ImageFormat.Jpeg;
	}
}
