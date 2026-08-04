using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Forms;
using Aspose.BarCode;
using System.Drawing.Printing;
using System.Reflection;
using System.Drawing;
using System.Text.RegularExpressions;
using System.IO;
using Aspose.BarCode.WPF;

namespace WpfBrowserApplication1
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        private SaveFileDialog saveFileDialog1;


        public Page1()
        {
            InitializeComponent();

            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog1.Filter = "Bitmap(*.bmp)| *.bmp|Jpeg(*.jpg)|*.jpg|Gif(*.gif)|*.gif|Png(*.png)|*.png|Tiff(*.t" +
                "if)|*.tif";

            PopulateBarCodeComboBoxes();
            PopulateColorComboBoxes();
            ResetAll();
            SetDefaultBarCode();
        }

        private void PopulateBarCodeComboBoxes()
        {
            this.cmbSymbology.Items.Add("PDF417");
            this.cmbSymbology.Items.Add("Code128");
            this.cmbSymbology.Items.Add("Code39Extended");
            this.cmbSymbology.Items.Add("Code39Standard");
            this.cmbSymbology.Items.Add("Code93Extended");
            this.cmbSymbology.Items.Add("Code93Standard");
            this.cmbSymbology.Items.Add("Code11");
            this.cmbSymbology.Items.Add("Codabar");
            this.cmbSymbology.Items.Add("EAN13");
            this.cmbSymbology.Items.Add("EAN8");
            this.cmbSymbology.Items.Add("Interleaved2of5");
            this.cmbSymbology.Items.Add("MSI");
            this.cmbSymbology.Items.Add("Standard2of5");
            this.cmbSymbology.Items.Add("UPCA");
            this.cmbSymbology.Items.Add("UPCE");

            this.cmbRotation.Items.Add("Zero_Degree");
            this.cmbRotation.Items.Add("90_Degree");
            this.cmbRotation.Items.Add("180_Degree");
            this.cmbRotation.Items.Add("270_Degree");

            this.cmbStyle.Items.Add("Compact");
            this.cmbStyle.Items.Add("Show CaptionAbove");
            this.cmbStyle.Items.Add("Show CaptionBelow");
            this.cmbStyle.Items.Add("Show All");

//            this.cmbImageQuality.Items.Add("Default");
//            this.cmbImageQuality.Items.Add("AntiAlias");

            this.cmbCodeLocation.Items.Add("Above");
            this.cmbCodeLocation.Items.Add("Below");
            this.cmbCodeLocation.Items.Add("None");
        }

        private void PopulateColorComboBoxes()
        {
            Type colorsType = typeof(Colors);

            foreach (PropertyInfo property in colorsType.GetProperties())
            {
                cmbBackColor.Items.Add(property.Name);
                cmbForeColor.Items.Add(property.Name);
                cmbBorderColor.Items.Add(property.Name);
                cmbCodeColor.Items.Add(property.Name);
            }


        }

        /// <summary>
        /// Reset the components status.
        /// </summary>
        private void ResetAll()
        {
            cmbSymbology.SelectedIndex = 0;
            cmbCodeLocation.SelectedIndex = 1;
            cmbRotation.SelectedIndex = 0;
            cmbStyle.SelectedIndex = 0;
//            cmbImageQuality.SelectedIndex = 0;
            txtCodeText.Text = "12345678";

        }

        /// <summary>
        /// Initialize or reset the appearance of the barcode.
        /// </summary>
        private void SetDefaultBarCode()
        {
            barCodeControl1.CaptionAbove.Visible = false;
            barCodeControl1.CaptionBelow.Visible = false;

            Font font = new Font("Microsoft Sans Serif", 8f);
            //barCodeControl1.CodeTextFont = font;
            barCodeControl1.BackColor = System.Drawing.Color.White;
            barCodeControl1.ForeColor = System.Drawing.Color.Black;
            barCodeControl1.CodeTextColor = System.Drawing.Color.Black;
            barCodeControl1.BorderColor = System.Drawing.Color.Black;


            barCodeControl1.SymbologyType = Symbology.Pdf417;
            barCodeControl1.CodeText = "12345678";
            barCodeControl1.RotationAngleF = 0;
            barCodeControl1.CodeLocation = CodeLocation.Below;
            barCodeControl1.ImageQuality = ImageQualityMode.Default;
            barCodeControl1.BorderVisible = false;
        }

        private void cmbSymbology_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Windows.Controls.ComboBox o = (System.Windows.Controls.ComboBox)sender;

            if (CheckCodeText())
            {
                barCodeControl1.SymbologyType = (Symbology)Enum.Parse(typeof(Symbology), o.SelectedItem.ToString(), true);
            }
        }

        /// <summary>
        /// When a symbology type was selected,check if the code text is valid code to the specify,
        /// if the specify include supplemental barcode,allow input the supplement data and space.
        /// </summary>
        /// <returns>True if code text is valid,else return false and display error message on the bottom of form.</returns>
        private bool CheckCodeText()
        {
            Symbology symbology;
            if (cmbSymbology.SelectedItem == null)
            {
                symbology = Symbology.Code128;
            }
            else
            {
                symbology = (Symbology)Enum.Parse(typeof(Symbology), cmbSymbology.SelectedItem.ToString(), true);
            }

            if (symbology == Symbology.EAN13)
            {
                if (txtCodeText.Text.Length != 12)
                {
                    labelMsg.Visibility = Visibility.Visible;
                    labelMsg.Content =
                        "The valid characters set of EAN13 Standard Specification is limited to 0-9, and contains 13 digits (12 data, 1 check sum digit) only.";
                    return false;
                }
                txtSupplement.IsEnabled = true;
                numSpace.IsEnabled = true;
            }
            else if (symbology == Symbology.EAN8)
            {
                if (txtCodeText.Text.Length != 7)
                {
                    labelMsg.Visibility = Visibility.Visible;
                    labelMsg.Content =
                        "The valid characters set of EAN8 Standard Specification is limited to 0-9, and contains 8 digits (7 for data, 1 check sum digit) only.";
                    return false;
                }
                txtSupplement.IsEnabled = true;
                numSpace.IsEnabled = true;
            }
            else if (symbology == Symbology.UPCA)
            {
                if (txtCodeText.Text.Length != 10)
                {
                    labelMsg.Visibility = Visibility.Visible;
                    labelMsg.Content =
                        "The valid characters set of UPCA Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only.";
                    return false;
                }
                txtSupplement.IsEnabled = true;
                numSpace.IsEnabled = true;
            }
            else if (symbology == Symbology.UPCE)
            {
                if (txtCodeText.Text.Length != 10)
                {
                    labelMsg.Visibility = Visibility.Visible;
                    labelMsg.Content =
                        "The valid characters set of UPCE Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only.";
                    return false;
                }
                txtSupplement.IsEnabled = false;
                numSpace.IsEnabled = false;
            }
            else
            {
                txtSupplement.IsEnabled = false;
                numSpace.IsEnabled = false;
                labelMsg.Visibility = Visibility.Visible;
            }
            return true;
        }

        private void txtCodeText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CheckCodeText())
            {
                labelMsg.Visibility = Visibility.Visible;
                barCodeControl1.SymbologyType =
                    (Symbology)Enum.Parse(typeof(Symbology), cmbSymbology.SelectedItem.ToString(), true);
                ;
                try
                {
                    barCodeControl1.CodeText = ((System.Windows.Controls.TextBox)sender).Text.Trim();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtSupplement_TextChanged(object sender, TextChangedEventArgs e)
        {
            string supplementData = ((System.Windows.Controls.TextBox)sender).Text.Trim();
            if (Regex.IsMatch(txtSupplement.Text.Trim(), @"^\d{2}$") ||
                Regex.IsMatch(txtSupplement.Text.Trim(), @"^\d{5}$"))
            {
                labelMsg.Visibility = Visibility.Visible;
                barCodeControl1.SupplementData = supplementData;
                barCodeControl1.SupplementSpace = float.Parse(numSpace.Text);
            }
            else
            {
                labelMsg.Visibility = Visibility.Visible;
                labelMsg.Content = "The supplement data should be 2 or 5 digits.";
            }
        }

        private void numSpace_TextChanged(object sender, TextChangedEventArgs e)
        {
            barCodeControl1.SupplementSpace = float.Parse(numSpace.Text);
        }

        private void cmbCodeLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Windows.Controls.ComboBox o = (System.Windows.Controls.ComboBox)sender;
            switch (o.SelectedIndex)
            {
                case 0:
                    barCodeControl1.CodeLocation = CodeLocation.Above;
                    break;
                case 1:
                    barCodeControl1.CodeLocation = CodeLocation.Below;
                    break;
                case 2:
                    barCodeControl1.CodeLocation = CodeLocation.None;
                    break;
                default:
                    barCodeControl1.CodeLocation = CodeLocation.Above;
                    break;
            }
        }

        private void cmbStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Windows.Controls.ComboBox o = (System.Windows.Controls.ComboBox)sender;
            int index = o.SelectedIndex;


            switch (index)
            {
                case 0: //Compact.Neither above or below captions is show.
                    SetCaptionAbove(barCodeControl1.CaptionAbove);
                    SetCaptionBelow(barCodeControl1.CaptionBelow);
                    barCodeControl1.CaptionAbove.Visible = false;
                    barCodeControl1.CaptionBelow.Visible = false;
                    break;
                case 1: //Show above caption only.

                    SetCaptionAbove(barCodeControl1.CaptionAbove);
                    SetCaptionBelow(barCodeControl1.CaptionBelow);
                    barCodeControl1.CaptionAbove.Visible = true;
                    barCodeControl1.CaptionBelow.Visible = false;
                    break;
                case 2: //Show below caption only.
                    SetCaptionAbove(barCodeControl1.CaptionAbove);
                    SetCaptionBelow(barCodeControl1.CaptionBelow);
                    barCodeControl1.CaptionAbove.Visible = false;
                    barCodeControl1.CaptionBelow.Visible = true;
                    break;
                case 3: //Show both above and below captions.
                    SetCaptionAbove(barCodeControl1.CaptionAbove);
                    SetCaptionBelow(barCodeControl1.CaptionBelow);
                    barCodeControl1.CaptionAbove.Visible = true;
                    barCodeControl1.CaptionBelow.Visible = true;
                    break;
            }
        }

        /// <summary>
        /// Sets the appearance of above caption.
        /// </summary>
        /// <param name="caption">The caption reference to BarCode.CaptionAbove</param>
        private void SetCaptionAbove(Caption caption)
        {
            Font font = new Font("Microsoft Sans Sefir", 8f);

            caption.Visible = true;
            caption.Font = font;
            caption.Text = "AboveCaption";
            caption.TextAlign = StringAlignment.Center;
        }

        /// <summary>
        /// Sets the appearance of below caption.
        /// </summary>
        /// <param name="caption">The caption reference to BarCode.CaptionBelow</param>
        private void SetCaptionBelow(Caption caption)
        {
            Font font = new Font("Microsoft Sans Sefir", 8f);

            caption.Visible = true;
            caption.Font = font;
            caption.Text = "BelowCaption";
            caption.TextAlign = StringAlignment.Center;
        }

        private void cmbRotation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Windows.Controls.ComboBox o = (System.Windows.Controls.ComboBox)sender;

            switch (o.SelectedIndex)
            {
                case 0: //Rotate the barcode to horizontal.
                    barCodeControl1.RotationAngleF = 0;
                    break;
                case 1: //Rotate the barcode by 90 degree to horizontal,clockwise
                    barCodeControl1.RotationAngleF = 90;
                    break;
                case 2: //Rotate the barcode by 180 degree to horizontal
                    barCodeControl1.RotationAngleF = 180;
                    break;
                case 3: //Rotate the barcode by 90 degree to horizontal,anticlockwise(270 degree clockwise)
                    barCodeControl1.RotationAngleF = 270;
                    break;
                default: //Default,rotate the barcode to horizontal.
                    barCodeControl1.RotationAngleF = 0;
                    break;
            }
        }

        private void cmbImageQuality_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Windows.Controls.ComboBox o = (System.Windows.Controls.ComboBox)sender;
            switch (o.SelectedIndex)
            {
                case 0:
                    barCodeControl1.ImageQuality = ImageQualityMode.Default;
                    break;
                case 1:
                    barCodeControl1.ImageQuality = ImageQualityMode.AntiAlias;
                    break;
                default:
                    barCodeControl1.ImageQuality = ImageQualityMode.Default;
                    break;
            }
        }

        private void btnBackColor_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cmbBackColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            barCodeControl1.BackColor = System.Drawing.Color.FromName(cmbBackColor.SelectedValue.ToString());
        }

        private void cmbForeColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            barCodeControl1.ForeColor = System.Drawing.Color.FromName(cmbForeColor.SelectedValue.ToString());
        }

        private void cmbBorderColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            barCodeControl1.BorderVisible = true;
            barCodeControl1.BorderColor = System.Drawing.Color.FromName(cmbBorderColor.SelectedValue.ToString());
        }

        private void cmbCodeColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            barCodeControl1.CodeTextColor = System.Drawing.Color.FromName(cmbCodeColor.SelectedValue.ToString());
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
            SetDefaultBarCode();
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(printDoc_PrintPage);
            try
            {
                printDoc.Print();
            }
            catch (InvalidPrinterException)
            {
                System.Windows.MessageBox.Show("Invalid printer or printer not found!", "Printer Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Print the barcode image.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(barCodeControl1.GenerateBarCodeImage(), 0, 0);
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            DialogResult result = saveFileDialog1.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    FileInfo file = new FileInfo(saveFileDialog1.FileName);
                    if (file.Exists)
                    {
                        file.Delete();
                    }

                    barCodeControl1.Save(saveFileDialog1.FileName);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("IO Error: " + ex.Message);
                }
            }
        }
    }
}
