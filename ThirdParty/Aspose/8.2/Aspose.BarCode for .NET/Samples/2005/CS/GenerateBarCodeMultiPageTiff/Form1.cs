using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.IO;
using Aspose.BarCode;
using System.Diagnostics;

namespace GenerateBarCodeMultiPageTiff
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

        private void button1_Click(object sender, EventArgs e)
        {
            // if no item is in list, return
            if (lstCodeText.Items.Count == 0)
            {
                MessageBox.Show("Please add some items in the listbox for which barcodes should be generated");
                return;
            }
            // ask the user where to save the file
            string strOutputPath;

            
            if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                strOutputPath = saveFileDialog1.FileName;
            }
            else
            {
                MessageBox.Show("No path was selected.");
                return;
            }

            try
            {
                string[] strInputValues = new string[lstCodeText.Items.Count];
                int i = 0;
                foreach (string strItem in lstCodeText.Items)
                {
                    strInputValues[i] = strItem;
                    i++;
                }
                MultiPageTiffBarCodeGenerator demo = new MultiPageTiffBarCodeGenerator(
                    strInputValues, // array of codetext strings
                    strOutputPath, // output tiff image
                    EncoderValue.CompressionLZW, // tiff compression
                    (Symbology)cmbSymbology.SelectedItem // symbology type
                    );
                demo.GenerateBarCodes();
                MessageBox.Show("Barcodes generated successfully.");
                Process.Start(strOutputPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // add the codetext to listbox
            if (txtCodeText.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please enter some text.");
                return;
            }
            lstCodeText.Items.Add(txtCodeText.Text);
            txtCodeText.Text = "";
            txtCodeText.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // remove the selected item from codetext listbox
            if (lstCodeText.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item first.");
                return;
            }
            lstCodeText.Items.RemoveAt(lstCodeText.SelectedIndex);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}