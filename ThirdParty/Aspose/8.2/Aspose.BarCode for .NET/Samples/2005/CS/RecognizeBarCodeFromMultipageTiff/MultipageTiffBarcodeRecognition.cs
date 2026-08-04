using System;
using System.Collections.Generic;
using System.Text;

using System.Drawing.Imaging;
using System.Drawing;
using Aspose.BarCodeRecognition;

namespace RecognizeBarCodeFromMultipageTiff
{
    /// <summary>
    /// This class reads a multipage tiff file
    /// and recognizes the barcodes in each page
    /// </summary>
    class MultipageTiffBarcodeRecognition
    {
        // ==================================
        // public members
        // ==================================
        // tiff image path
        string strImagePath;
        // symbology type - set Code39Standard as default
        BarCodeReadType readType = BarCodeReadType.Code39Standard;

        // ==================================
        // private members
        // ==================================
        
        
        /// <summary>
        /// Default constructor
        /// </summary>
        public MultipageTiffBarcodeRecognition()
        {

        }

        /// <summary>
        /// Parameterized constructor that takes the image path as argument
        /// </summary>
        /// <param name="strImagePath"></param>
        public MultipageTiffBarcodeRecognition(string strImagePath)
        {
            this.strImagePath = strImagePath;
        }

        /// <summary>
        /// parameterized constructor that takes image path and symbology as arguments
        /// </summary>
        /// <param name="strImagePath"></param>
        /// <param name="type"></param>
        public MultipageTiffBarcodeRecognition(string strImagePath, BarCodeReadType type)
        {
            this.strImagePath = strImagePath;
            this.readType = type;
        }

        /// <summary>
        /// read the tiff image and recognize the barcode images
        /// </summary>
        /// <returns></returns>
        public string[] DoRecognition()
        {
            try
            {
                // Calculate the pages count
                System.Drawing.Image img = Image.FromFile(strImagePath);
                Guid guid = img.FrameDimensionsList[0];
                FrameDimension dimension = new FrameDimension(guid);
                int totalFrame = img.GetFrameCount(dimension);

                // declare a string array to store the CodeText
                string[] arrCodeText = new string[totalFrame];

                //Feed the pages to BarCodeReader one by one
                
                
                
                for (int i = 0; i < totalFrame; i++)
                {
                    // Set the active page and feed it to the BarCodeReader
                    img.SelectActiveFrame(dimension, i);
                    BarCodeReader rd = new BarCodeReader(new Bitmap(img), this.readType);
                    while (rd.Read())
                    {
                        arrCodeText[i] = rd.GetCodeText();
                    }
                }
                // dispose the image object
                img.Dispose();
                // return the codetext array
                return arrCodeText;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
