using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Aspose.BarCodeRecognition;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Tasks;

namespace WP7_Sample
{
    public partial class MainPage : PhoneApplicationPage
    {
        private PhotoChooserTask photoTask = new PhotoChooserTask();
        private CameraCaptureTask cameraTask = new CameraCaptureTask();
        // Constructor
        public MainPage()
        {
            InitializeComponent();
            this.cameraTask.Completed += this.cameraTask_Completed;
            this.photoTask.Completed += this.photoTask_Completed;
            string licenseContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><License><Data><LicensedTo>Aspose</LicensedTo>..........";
            License lic = new License();
            //lic.SetLicense("Aspose.Total.Product.Family.lic");
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage bmp = new BitmapImage();
            bmp.UriSource = new Uri("code39-1.png", UriKind.Relative);
            this.image1.Source = bmp;
        }

        private void btnCamera_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.cameraTask.Show();
            }
            catch (Exception)
            {
            }
        }
        private void photoTask_Completed(object sender, PhotoResult e)
        {
            if (e.TaskResult == TaskResult.OK)
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.SetSource(e.ChosenPhoto);
                this.image1.Source = (bitmap);
                
            }
        }
        private void cameraTask_Completed(object sender, PhotoResult e)
        {
            if (e.TaskResult == TaskResult.OK)
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.SetSource(e.ChosenPhoto);
                this.image1.Source = (bitmap);
                
            }
        }
        private void TryReading(BitmapImage bmp)
        {
            try
            {
                this.txtStatus.Text = "Reading....";
                
                BarCodeReader reader = new BarCodeReader(bmp, BarCodeReadType.Code39Standard);


                if (reader.Read())
                {
                    string tmp = string.Concat("Type:", reader.GetReadType(), ",\r\nCode=", reader.GetCodeText());
                    this.txtStatus.Text = tmp;
                }
                else
                {
                    this.txtStatus.Text = "Unabled to read.";
                }
            }
            catch (Exception ex)
            {
                this.txtStatus.Text = ex.Message;
            }

        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {

            BitmapImage bitmap = this.image1.Source as BitmapImage;
            this.TryReading(bitmap);
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                this.photoTask.Show();
            }
            catch (Exception)
            {
            }
        }
    }
}