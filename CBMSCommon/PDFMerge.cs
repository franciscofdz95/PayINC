using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using iTextSharp.text.pdf;
using System.IO;
using iTextSharp.text;

namespace CBMSCommon
{
 
    // taken from http://alex.buayacorp.com/merge-pdf-files-with-itext-and-net.html
    public class PDFMerge
    {
        private BaseFont baseFont;
        private bool enablePagination = false;
        private readonly List<PdfReader> documents;
        private int totalPages;

        public BaseFont BaseFont
        {
            get { return baseFont; }
            set { baseFont = value; }
        }

        private string _HeaderText = "";

        public string HeaderText
        {
            get { return _HeaderText; }
            set { _HeaderText = value; }
        }

        public bool EnablePagination
        {
            get { return enablePagination; }
            set
            {
                enablePagination = value;
                if (value && baseFont == null)
                {
                    baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                }
            }
        }

        //public List<int> ListPageCount = null;

        public List<PdfReader> Documents
        {
            get { return documents; }
        }

        public void AddDocument(string filename)
        {
            documents.Add(new PdfReader(filename));
        }
        public void AddDocument(Stream pdfStream)
        {
            documents.Add(new PdfReader(pdfStream));
        }
        public void AddDocument(byte[] pdfContents)
        {
            documents.Add(new PdfReader(pdfContents));
        }
        public void AddDocument(PdfReader pdfDocument)
        {
            documents.Add(pdfDocument);
        }

        public void Merge(string outputFilename)
        {
            Merge(new FileStream(outputFilename, FileMode.Create));
        }
        public void Merge(Stream outputStream)
        {
            if (outputStream == null || !outputStream.CanWrite)
            {
                throw new Exception("OutputStream error. cannot write.");
            }

            Document newDocument = null;
            try
            {
                newDocument = new Document();

                PdfWriter pdfWriter = PdfWriter.GetInstance(newDocument, outputStream);

                newDocument.Open();
                PdfContentByte pdfContentByte = pdfWriter.DirectContent;

                //newDocument.AddHeader("myname", "myheader");


                documents.ForEach(delegate(PdfReader doc)
                {
                    if (EnablePagination)
                    {
                        totalPages += doc.NumberOfPages;
                    }
                    //this.ListPageCount.Add(doc.NumberOfPages);
                });




                int currentPage = 1;
                foreach (PdfReader pdfReader in documents)
                {

                    //if (!pdfReader.IsOpenedWithFullPermissions)
                    //{
                    //    PdfEncryptor.Encrypt(pdfReader,
                    //}


                    if (pdfReader.IsOpenedWithFullPermissions)
                    {
                        for (int page = 1; page <= pdfReader.NumberOfPages; page++)
                        {
                            PdfImportedPage importedPage = pdfWriter.GetImportedPage(pdfReader, page);

                            // detect orientation, and then create new page.
                            newDocument.SetPageSize(new Rectangle(0.0F, 0.0F, importedPage.Width, importedPage.Height));
                            newDocument.NewPage();

                            pdfContentByte.AddTemplate(importedPage, 0, 0);


                            if (this._HeaderText != "")
                            {
                                pdfContentByte.BeginText();
                                pdfContentByte.SetFontAndSize(baseFont, 12);
                                pdfContentByte.ShowTextAligned(PdfContentByte.ALIGN_LEFT, this._HeaderText, importedPage.Width - 200, importedPage.Height - 30, 0);
                                pdfContentByte.EndText();
                            }

                            if (EnablePagination)
                            {
                                pdfContentByte.BeginText();
                                pdfContentByte.SetFontAndSize(baseFont, 9);

                                string footer = string.Format("Page {0} of {1}", currentPage, totalPages);

                                if (this._HeaderText != "")
                                {
                                    footer = string.Format("{0} - {1}", this._HeaderText, footer);
                                }

                                pdfContentByte.ShowTextAligned(PdfContentByte.ALIGN_LEFT, footer, 20, 10, 0);

                                pdfContentByte.EndText();
                            }
                            currentPage++;
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                string hey = ex.Message;
            }
            finally
            {
                outputStream.Flush();
                if (newDocument != null)
                {
                    newDocument.Close();
                }
                outputStream.Close();
            }
        }

        public PDFMerge()
        {
            documents = new List<PdfReader>();
            //this.ListPageCount = new List<int>();
        }
    }
}
