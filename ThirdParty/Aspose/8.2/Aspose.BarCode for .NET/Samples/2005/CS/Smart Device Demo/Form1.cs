using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Aspose.BarCodeRecognition;

namespace SmartDevice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.textBox1.Text = "123";
            this.comboBox1.SelectedIndex = 0;
            this.Encode();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Encode();
        }

        private void btnEncode_Click(object sender, EventArgs e)
        {
            this.Encode();
        }
        private void btnDecode_Click(object sender, EventArgs e)
        {
            this.Decode();
        }
        private void Encode()
        {
            try
            {
                this.lbResult.Text = "Generating barcode image...";
                Application.DoEvents();

                Aspose.BarCode.BarCodeBuilder b;
                b = new Aspose.BarCode.BarCodeBuilder();
                b.xDimension = 2;
                b.yDimension = 8;
                b.CodeText = this.textBox1.Text;
                b.SymbologyType = (Aspose.BarCode.Symbology)(Enum.Parse(
                    typeof(Aspose.BarCode.Symbology),
                    this.comboBox1.Items[this.comboBox1.SelectedIndex] as string,
                    true));
                this.pictureBox1.Image = b.BarCodeImage;
                this.pictureBox1.Width = this.pictureBox1.Image.Width;
                this.pictureBox1.Height = this.pictureBox1.Image.Height;

                this.lbResult.Text = "BarCode image generated";
            }
            catch (Exception ex)
            {
                this.lbResult.Text = ex.Message;
            }
        }

        private void Decode()
        {
            Aspose.BarCodeRecognition.License lic = new License();
            lic.SetLicense(@"Aspose.Total.lic");
            
            this.lbResult.Text = "Recognising barcode image...";
            Application.DoEvents();

            BarCodeReader r;
            bool isSucess = false;
            try
            {
                //try using the symbology user provided:
                BarCodeReadType rt =
                    BarCodeReadType.FromString(
                        this.comboBox1.Items[this.comboBox1.SelectedIndex] as string);
                r = new BarCodeReader(new System.Drawing.Bitmap(this.pictureBox1.Image), rt);
            
                StringBuilder builder = new StringBuilder();
                int count = 0;
                while(r.Read())
                {
                    count++;
                    builder.Append("Found BarCode[").Append(count).Append("] = ").Append(r.GetCodeText()).Append(".\n");
                    isSucess = true;
                }
               this.lbResult.Text = builder.ToString();
            }
            catch (Exception ex)
            {
                this.lbResult.Text = "error:" + ex.Message;
                Application.DoEvents();
            }

            if (!isSucess)
            {
                try
                {
                    this.lbResult.Text = "not found, trying all symbologies..";
                    
                    r = new BarCodeReader(new System.Drawing.Bitmap(this.pictureBox1.Image), BarCodeReadType.AllSupportedTypes);
                    //try using unkown symbology:
                    StringBuilder builder = new StringBuilder();
                    int count = 0;
                    while (r.Read())
                    {
                        count++;
                        builder.Append("Found BarCode[").Append(count).Append("] = ").Append(r.GetCodeText()).Append(".\n");
                        isSucess = true;
                    }
                    this.lbResult.Text = builder.ToString();
                }
                catch (Exception ex)
                {
                    this.lbResult.Text = "error:" + ex.Message;
                }
            }

        }
    }
}