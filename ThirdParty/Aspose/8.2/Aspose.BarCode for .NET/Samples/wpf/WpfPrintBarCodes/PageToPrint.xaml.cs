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

namespace WpfPrintBarCodes
{
    /// <summary>
    /// Interaction logic for PageToPrint.xaml
    /// </summary>
    public partial class PageToPrint : UserControl
    {
        
        /// <summary>
        /// Default constructor that will set default ID, name and address
        /// </summary>
        public PageToPrint() : this("Demo123", "Name of Person", "Address goes here")
        {
            // call the parameterize constructor with default parameters
            // InitializeComponent would also be called there
        }

        /// <summary>
        /// Parameterized constructor that will set the ID, Name and Address
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Name"></param>
        /// <param name="Address"></param>
        public PageToPrint(string ID, string Name, string Address)
        {
            InitializeComponent();

            // set the ID, name and address labels
            lblID.Content = ID;
            lblName.Content = Name;
            lblAddress.Content = Address;
            // set the codetext of the barcode
            barCodeControl1.CodeText = ID;
        }
    }
}
