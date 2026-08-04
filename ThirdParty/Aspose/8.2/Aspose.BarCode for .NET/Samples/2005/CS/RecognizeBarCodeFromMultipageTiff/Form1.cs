using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;
using Aspose.BarCode;
using Aspose.BarCodeRecognition;

namespace RecognizeBarCodeFromMultipageTiff
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeFormUIElements();
        }

        private void InitializeFormUIElements()
        {
            // symbology listbox
            // ================================================
            Array arrSymbologyValues = Enum.GetValues(typeof(Symbology));
            cmbSymbology.DataSource = arrSymbologyValues;
            // set default as Code39Standard
            cmbSymbology.SelectedItem = Symbology.Code39Standard;
        }

        private void btnRecognize_Click(object sender, EventArgs e)
        {
            try
            {
                lstCodeText.DataSource = null;
                lstCodeText.Items.Clear();
                // get the image path using windows open file dialog
                string strImagePath;
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = @"Tiff Images (*.tif)|*.tif|Tiff Images (*.tiff)|*.tiff";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                    strImagePath = openFileDialog.FileName;
                else
                {
                    MessageBox.Show("No file was selected.");
                    return;
                }

                // create the object of the recognition class and pass parameters
                MultipageTiffBarcodeRecognition demo = new MultipageTiffBarcodeRecognition(
                    strImagePath,
                    BarCodeReadType.FromString(cmbSymbology.SelectedItem.ToString()));
                // call the recognition function and save the return value in string array
                string[] arrCodeText = demo.DoRecognition();
                // show the values of the return codetext in listbox control
                lstCodeText.DataSource = arrCodeText;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}