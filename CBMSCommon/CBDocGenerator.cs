using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Collections;
using PaymentXP.DataObjects;
using System.Configuration;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Drawing.Imaging;

namespace CBMSCommon
{
    public class CBDocGenerator
    {

        private CBDocGenerator()
        {

        }

        /// <summary>
        /// given a response and case object, generates the 
        /// </summary>
        /// <param name="myCBCase"></param>
        /// <param name="myCBResponse"></param>
        /// <returns>returns the filename of where the new document lives</returns>
        public static byte[] ViewFinalChargebackDocument(CBCase myCBCase, CBResponse myCBResponse)
        {
            byte[] b = null;

            ChargebackFacade cbf = new ChargebackFacade(myCBCase.MerchantID);

            if (myCBResponse == null)
            {
                myCBResponse = ChargebackFacade.FillCBResponse(myCBCase);
            }


            if (myCBResponse != null)
            {

                MerchantApp ma = ChargebackFacade.GetMerchant(myCBCase);

                int MDocSourceID = (int)MDoc.eMDocSourceID.Chargebacks;
                if (ma.DisputeViaEResponse)
                    MDocSourceID = (int)MDoc.eMDocSourceID.CBeResponse;

                Hashtable prms2 = new Hashtable();

                prms2.Add("@MerchantID", Convert.ToInt32(ma.ID));
                prms2.Add("@PageSize", 100);
                prms2.Add("@CurrentPage", 1);
                prms2.Add("@SortOrder", "CBCaseID");
                prms2.Add("@SortDirection", 0);
                prms2.Add("@PrimaryKeyID", myCBCase.CBCaseID);
                prms2.Add("@MDocSourceID", MDocSourceID);

                int total_record_count = 0;
                List<MDoc> liDD = DataDocuments.GetInstance().GetDocuments_Paging(prms2, out total_record_count);

                if (ChargebackFacade.FillFinalVersionTemplate(myCBCase, myCBResponse, ma, liDD) == true)
                {
                    string upload_dir = ConfigurationManager.AppSettings["TempUploadDir"];

                    if (!Directory.Exists(upload_dir))
                    {
                        Directory.CreateDirectory(upload_dir);
                    }

                    string filename = string.Format(@"{0}\final_chargeback_{1}_{2}.pdf", upload_dir, CommonUtility.Util.GetDateTimeStamp(), myCBCase.CBCaseUID);

                    WriteToPDF(filename, myCBResponse.FinalVersionCover, myCBResponse.FinalVersionDispute, liDD, myCBCase);

                    b = CommonUtility.FileHandling.ReadFromDisk(filename);
                }
            }
            else
            {
                // match not found.
            }

            return b;
        }

        /// <summary>
        /// given an already uploaded CBDocument object, covert it to PDF and write to filesystem
        /// </summary>
        /// <param name="obj">the file to be converted to PDF </param>
        /// <returns>returns</returns>
        private static string WriteCBDocumentToPDF(MDoc obj)
        {
            string ret = "";

            bool isImage = false;
            bool isText = false;
            bool isPdf = false;

            MDocWS.FileUpload objFU = new MDocWS.FileUpload();

            objFU.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];

            MDocWS.MDoc objMD = objFU.GetFile(obj.DocID, obj.MerchantID, obj.AgentID, obj.PrimaryKeyID);

            string temp_path_full = string.Format("{0}\\mdoc_{1}", ConfigurationManager.AppSettings["TempUploadDir"], Guid.NewGuid().ToString());

            CommonUtility.Util.ByteArrayToFile(temp_path_full, objMD.FileBinary);

            Document document = null;

            string path = String.Format("{0}\\pdf_{1}", ConfigurationManager.AppSettings["TempUploadDir"], Guid.NewGuid().ToString());

            switch (obj.MimeType.ToLower().Trim())
            {
                case "image/jpeg":
                case "image/gif":
                case "image/png":
                case "image/tiff":
                case "image/bmp":
                    isImage = true;
                    break;

                case "text/plain":
                    isText = true;
                    break;

                case "application/pdf":
                    isPdf = true;
                    break;

                case "application/unknown":

                    if (objMD.OrigName.Trim().ToUpper().EndsWith(".PDF"))
                    {
                        isPdf = true;
                    }
                    break;

                default:
                    throw new Exception("unrecognized filetype. only accepts: jpg, gif, png, tiff, pdf, and plain text");
            }

            if (isImage)
            {
                //create document
                document = new Document(PageSize.LETTER);

                try
                {

                    StyleSheet styles = new StyleSheet();

                    PdfWriter.GetInstance(document, new FileStream(path, FileMode.Create));
                    document.Open();

                    using (FileStream fs = new FileStream(temp_path_full, FileMode.Open))
                    {
                        iTextSharp.text.Image newdoc = null;

                        switch (obj.MimeType.ToLower().Trim())
                        {
                            case "image/jpeg":
                                newdoc = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), ImageFormat.Jpeg);
                                break;

                            case "image/gif":
                                newdoc = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), ImageFormat.Gif);
                                break;

                            case "image/png":
                                newdoc = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), ImageFormat.Png);
                                break;

                            case "image/tiff":
                                newdoc = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), ImageFormat.Tiff);
                                break;

                            case "image/bmp":
                                newdoc = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), ImageFormat.Bmp);
                                break;
                        }

                        if (newdoc != null)
                        {

                            //int page_height = 842;
                            //int page_width = 595;

                            int page_height = 792;
                            int page_width = 612;

                            if (newdoc.Height > page_height || newdoc.Width > page_width)
                            {
                                // we need to do some scaling.
                                newdoc.ScaleToFit(page_width - 100, page_height);
                            }

                            document.Add(newdoc);
                            document.Close();

                            ret = path;
                        }


                    }


                }
                catch (Exception ex)
                {
                    string exc = ex.Message;
                }
            }
            else if (isPdf)
            {
                string scaled_pdf = string.Format("{0}ispdf_{1}", path, Guid.NewGuid().ToString());
                ScaleToLetterV2(temp_path_full, scaled_pdf);
                string copied_file = string.Format("{0}ispdf_{1}", path, Guid.NewGuid().ToString());
                File.Copy(scaled_pdf, copied_file);
                File.Delete(scaled_pdf);
                ret = copied_file;

                

                //string copied_file = string.Format("{0}ispdf_{1}", path, Guid.NewGuid().ToString());
                //File.Copy(temp_path_full, copied_file);
                //ret = copied_file;

            }
            else if (isText)
            {
                //create document
                document = new Document();

                StyleSheet styles = new StyleSheet();

                PdfWriter.GetInstance(document, new FileStream(path, FileMode.Create));
                document.Open();

                using (StreamReader fs = new StreamReader(temp_path_full))
                {
                    string mytext = fs.ReadToEnd();
                    document.Add(new Paragraph(mytext));
                    ret = path;
                }

                document.Close();

            }

            // pdfmerge will fail if we delete the file
            // delete the raw file we just got from mdocws
            if (File.Exists(temp_path_full))
            {
                File.Delete(temp_path_full);
            }

            return ret;

        }


        /// <summary>
        /// this function takes the value of "text" and turns that into a PDF, turns each value in liDoc into a PDF, then combines everything into 1 pdf. 
        /// </summary>
        /// <param name="full_filename">the final location of where the file is written to</param>
        /// <param name="text">the html code of the dispute document</param>
        /// <param name="liDoc">list of CBDocument objects to combine in the PDF.</param>
        private static void WriteToPDF(string full_filename, string cover, string dispute, List<MDoc> liDoc, CBCase myCBCase)
        {
            //create document
            Document document = new Document(PageSize.LETTER);

            // first, we write out first pdf.

            // second, then we create pdfs of all the was uploaded.

            // third, we combine into one pdf.

            try
            {
                //writer - have our own path!!! and see you have write permissions...

                string path = full_filename;

                string temp_path = string.Format("{0}\\WriteToPDF_{1}", ConfigurationManager.AppSettings["TempUploadDir"], Guid.NewGuid().ToString());

                //start
                StyleSheet styles = new StyleSheet();

                // does not work.
                //styles.LoadTagStyle(HtmlTags.BODY, "font-size", "20px");

                PdfWriter.GetInstance(document, new FileStream(temp_path, FileMode.Create));
                document.Open();


                //make an arraylist ....with STRINGREADER since its no IO reading file...
                List<IElement> htmlarraylist = iTextSharp.text.html.simpleparser.HTMLWorker.ParseToList(new StringReader(cover), styles);
                //add the collection to the document
                for (int k = 0; k < htmlarraylist.Count; k++)
                {
                    document.Add((IElement)htmlarraylist[k]);
                }

                document.NewPage();

                htmlarraylist = iTextSharp.text.html.simpleparser.HTMLWorker.ParseToList(new StringReader(dispute), styles);

                for (int k = 0; k < htmlarraylist.Count; k++)
                {
                    document.Add((IElement)htmlarraylist[k]);
                }
                document.Close();



                List<string> lipdfs = new List<string>();

                // always add the first doc
                lipdfs.Add(temp_path);

                if (liDoc != null)
                {
                    foreach (MDoc obj in liDoc)
                    {

                        string pdf = WriteCBDocumentToPDF(obj);

                        if (pdf != "")
                        {
                            lipdfs.Add(pdf);
                        }
                        else
                        {
                            throw new Exception("Could not convert this document to PDF: " + obj.OrigName);
                        }
                    }
                }

                if (lipdfs.Count > 0)
                {
                    PDFMerge pm = new PDFMerge();

                    pm.HeaderText = string.Format("Case Number: {0}", myCBCase.CaseNumber);

                    pm.EnablePagination = true;

                    foreach (string f in lipdfs)
                    {
                        pm.AddDocument(f);
                    }

                    pm.Merge(full_filename);
                    //pm.Merge2(full_filename);

                    // perform cleanup.
                    foreach (string myfile in lipdfs)
                    {
                        if (File.Exists(myfile))
                        {
                            File.Delete(myfile);
                        }
                    }
                }
                else
                {
                    // do nothing. already written to file
                }

            }
            catch (Exception ex)
            {
                string exc = ex.Message;
            }
        }

        // thank you! http://stackoverflow.com/questions/3606826/how-do-i-scale-a-pdf-page-while-maintaining-orientation-with-itextsharp
        private static void ScaleToLetter(string inPDF, string outPDF)
        {
            PdfReader reader = new PdfReader(inPDF);
            Document doc = new Document(PageSize.LETTER);
            Document.Compress = true;
            PdfWriter writer = PdfWriter.GetInstance(doc,
                new FileStream(outPDF, FileMode.Create));
            doc.Open();
            PdfContentByte cb = writer.DirectContent;
            int rotation;

            PdfImportedPage page;
            for (int pageNumber = 1; pageNumber <= reader.NumberOfPages; pageNumber++)
            {
                page = writer.GetImportedPage(reader, pageNumber);
                rotation = reader.GetPageRotation(pageNumber);

                cb.AddTemplate(page,
                    PageSize.LETTER.Width / reader.GetPageSize(pageNumber).Width,
                    0, 0,
                    PageSize.LETTER.Height / reader.GetPageSize(pageNumber).Height,
                    0, 0);
                doc.NewPage();
            }
            doc.Close();
        }

        // rotate page if it's wider than shorter
        private static void ScaleToLetterV2(string inPDF, string outPDF)
        {

            //////////////// stamp first!

            string flatfile = inPDF;

            Aspose.Pdf.Facades.Form pdfForm = new Aspose.Pdf.Facades.Form(inPDF);

            //flatten fields
            pdfForm.FlattenAllFields();

            //save output
            pdfForm.Save(outPDF);

            // close file
            pdfForm.Close();

            byte[] b = CommonUtility.FileHandling.ReadFromDisk(outPDF);

            File.Delete(outPDF);

            ////////////// re-arrange second!!!

            PdfReader reader = new PdfReader(b);

            Document doc = new Document(PageSize.LETTER);
            Document.Compress = true;

            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outPDF, FileMode.Create));
            doc.Open();
            PdfContentByte cb = writer.DirectContent;


            PdfImportedPage page1;
            for (int pageNumber = 1; pageNumber <= reader.NumberOfPages; pageNumber++)
            {
                page1 = writer.GetImportedPage(reader, pageNumber);

                if (page1.Width <= page1.Height)
                    doc.SetPageSize(PageSize.LETTER);
                else
                    doc.SetPageSize(PageSize.LETTER.Rotate());
                doc.NewPage();

                cb.AddTemplate(page1,
                    doc.PageSize.Width / reader.GetPageSize(pageNumber).Width,
                    0, 0,
                    doc.PageSize.Height / reader.GetPageSize(pageNumber).Height,
                    0, 0);
            }

            doc.Close();



        }

        /// <summary>
        /// get final response document without uploaded supporting documents for EResponse.
        /// </summary>
        /// <param name="myCBCase"></param>
        /// <param name="myCBResponse"></param>
        /// <returns>returns the filename of where the new document lives</returns>
        public static byte[] GetFinalEResponseCBDocument(CBCase myCBCase, CBResponse myCBResponse)
        {
            byte[] b = null;

            ChargebackFacade cbf = new ChargebackFacade(myCBCase.MerchantID);

            if (myCBResponse == null)
            {
                myCBResponse = ChargebackFacade.FillCBResponse(myCBCase);
            }


            if (myCBResponse != null)
            {
                MerchantApp ma = ChargebackFacade.GetMerchant(myCBCase);

                Hashtable prms2 = new Hashtable();
                prms2.Add("@MerchantID", Convert.ToInt32(ma.ID));
                prms2.Add("@PageSize", 100);
                prms2.Add("@CurrentPage", 1);
                prms2.Add("@SortOrder", "CBCaseID");
                prms2.Add("@SortDirection", 0);
                prms2.Add("@PrimaryKeyID", myCBCase.CBCaseID);
                prms2.Add("@MDocSourceID", (int)MDoc.eMDocSourceID.CBeResponse);

                int total_record_count = 0;
                List<MDoc> liDD = DataDocuments.GetInstance().GetDocuments_Paging(prms2, out total_record_count);

                if (ChargebackFacade.FillFinalVersionTemplate(myCBCase, myCBResponse, ma, liDD) == true)
                {
                    string upload_dir = ConfigurationManager.AppSettings["TempUploadDir"];

                    if (!Directory.Exists(upload_dir))
                    {
                        Directory.CreateDirectory(upload_dir);
                    }

                    string filename = string.Format(@"{0}\final_chargeback_eresponse_{1}_{2}.pdf", upload_dir, CommonUtility.Util.GetDateTimeStamp(), myCBCase.CBCaseUID);

                    liDD.Clear();//Remove Supporting document to exclude it from final PDF.

                    WriteToPDF(filename, myCBResponse.FinalVersionCover, myCBResponse.FinalVersionDispute, liDD, myCBCase);

                    b = CommonUtility.FileHandling.ReadFromDisk(filename);
                }
            }
            else
            {
                // match not found.
            }

            return b;
        }
    }
}
