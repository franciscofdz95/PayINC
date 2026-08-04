using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using Aspose.BarCode;
using System.IO;
using System.Drawing;

namespace GenerateBarCodeMultiPageTiff
{
    /// <summary>
    /// This class takes an array of string and generates barcoede images in a multipage tiff file
    /// </summary>
    class MultiPageTiffBarCodeGenerator
    {
        // ==================================
        // public members
        // ==================================
        // the data to be encoded
        public string[] strInputValues;
        // path of output tiff file
        public string strOutputPath;
        // compression type
        public EncoderValue encCompressionType;
        // symbology
        public Symbology symbology;
        
        // ==================================
        // private members
        // ==================================
        // array to save image streams
        private MemoryStream[] stmImages;


        /// <summary>
        /// Default constructor
        /// Set public properties if default constructor is called
        /// </summary>
        public MultiPageTiffBarCodeGenerator()
        {

        }
        
        /// <summary>
        /// parameterized constructor that takes array of strings, array of image paths and
        /// compression type for storing the images in tiff file
        /// </summary>
        /// <param name="strInputValues"></param>
        /// <param name="strOutputPath"></param>
        /// <param name="encCompressionType"></param>
        /// <param name="symbology"></param>
        public MultiPageTiffBarCodeGenerator(string[] strInputValues, string strOutputPath, EncoderValue encCompressionType, Symbology symbology)
        {
            // assign the parameter values to the protected member variables
            this.strInputValues = strInputValues;
            this.strOutputPath = strOutputPath;
            this.encCompressionType = encCompressionType;
            this.symbology = symbology;
        }

        /// <summary>
        /// generate the barcodes for each value in the strInputValues array
        /// Place the barcodes in multi-page tiff file. e.g. if we pass array of 10,
        /// a 10 page tiff file will be created
        /// </summary>
        public void GenerateBarCodes()
        {
            // step 1. generate the barcode from the array of input data values
            // save the barcode images as array of streams
            GetImageStreams();

            // step 2. We've gor the images in stream array. Create the multipage tiff file
            CreateMultiPageTiffFile();
        }

        /// <summary>
        /// This function creates the multipage tiff file
        /// All the images in the Stream array are added as pages to the tiff file
        /// </summary>
        private void CreateMultiPageTiffFile()
        {
            try
            {
                //If only one page in the collection, convert the stream to bitmap and copy directly
                if (stmImages.Length == 1)
                {
                    Bitmap singleBitmap = new Bitmap(stmImages[0]);
                    singleBitmap.Save(strOutputPath);
                    return;
                }

                // use the save encoder flag
                Encoder enc = Encoder.SaveFlag;

                // declare encode parameters for multipage and compresstion
                EncoderParameters ep = new EncoderParameters(2);
                ep.Param[0] = new EncoderParameter(enc, (long)EncoderValue.MultiFrame);
                ep.Param[1] = new EncoderParameter(Encoder.Compression, (long)encCompressionType);

                // initialize pages with null
                Bitmap pages = null;
                int frame = 0;
                
                // get the encoder info
                ImageCodecInfo info = GetEncoderInfo("image/tiff");

                // add pages in the tiff file
                foreach (MemoryStream imageStream in stmImages)
                {
                    // first page
                    if (frame == 0)
                    {
                        pages = new Bitmap(imageStream);

                        // save the first frame
                        pages.Save(strOutputPath, info, ep);
                    }
                    else
                    {
                        // save the intermediate pages
                        ep.Param[0] = new EncoderParameter(enc, (long)EncoderValue.FrameDimensionPage);

                        Bitmap bm = new Bitmap(imageStream);
                        pages.SaveAdd(bm, ep);
                    }

                    if (frame == stmImages.Length - 1)
                    {
                        // flush and close.
                        ep.Param[0] = new EncoderParameter(enc, (long)EncoderValue.Flush);
                        pages.SaveAdd(ep);
                    }

                    frame++;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Getting the supported codec info.
        /// </summary>
        /// <param name="mimeType">description of mime type</param>
        /// <returns>image codec info</returns>
        private ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            ImageCodecInfo[] encoders = ImageCodecInfo.GetImageEncoders();
            for (int j = 0; j < encoders.Length; j++)
            {
                if (encoders[j].MimeType == mimeType)
                    return encoders[j];
            }

            throw new Exception(mimeType + " mime type not found in ImageCodecInfo");
        }

        /// <summary>
        /// This function generates the array of Stream for the generated barcodes
        /// </summary>
        private void GetImageStreams()
        {
            try
            {
                // create an array of System.IO.Stream class to save the image streams
                // length would be same as input values array
                stmImages = new MemoryStream[strInputValues.Length];

                // create object of BarCodeBuilder class for generating the barcodes
                BarCodeBuilder b = new BarCodeBuilder();
                // set the symbology type
                b.SymbologyType = symbology;

                // generate barcode for each item in the array
                for (int i = 0; i < strInputValues.Length; i++)
                {
                    stmImages[i] = new MemoryStream();
                    b.CodeText = strInputValues[i];
                    b.Save(stmImages[i], ImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
