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
using System.Windows.Shapes;
using Microsoft.Phone.Controls;

namespace WP7Builder
{
    using Aspose.BarCode;

    public partial class MainPage : PhoneApplicationPage
    {
        // Constructor
        public MainPage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            //License lic = new License();
            //lic.SetLicense("Aspose.Total.Product.Family.lic");
            BarCodeBuilder builder = new BarCodeBuilder("01234", Symbology.Code39Standard);
            image1.Source = builder.BarCodeImage;

            canvas1.Children.Add(builder.Canvas);
        }
    }
}