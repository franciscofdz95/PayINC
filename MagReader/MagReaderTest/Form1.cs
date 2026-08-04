using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MagReaderTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGetString_Click(object sender, EventArgs e)
        {
            txtResult.Text = "";
            txtParseResult.Text = "";
            string decryptedMessage = "";
            try
            {
                decryptedMessage = MagReader.MagReader.DecodeString(txtEncryptedString.Text.Trim(), txtKey.Text.Trim(), cmbEncryption.SelectedIndex + 1);
                txtResult.Text = decryptedMessage;
            }
            catch (Exception ex)
            {
                txtResult.Text = ex.ToString();
                return;
            }

            try
            {
                MagReader.CardInfo ci = MagReader.CardInfo.Parse(decryptedMessage);
                txtParseResult.Text = CardInfoToText(ci);
            }
            catch (Exception ex)
            {
                txtParseResult.Text = ex.ToString();
            }
        }

        private string CardInfoToText(MagReader.CardInfo ci)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Track1: " + ci.Track1);
            sb.AppendLine("Track2: " + ci.Track2);
            sb.AppendLine("PAN: " + ci.PAN);
            sb.AppendLine("Name: " + ci.Name);
            sb.AppendLine("ExpirationDate: " + ci.ExpirationDate);
            return sb.ToString();
        }

        private void btnFormat2_Click(object sender, EventArgs e)
        {
            txtEncryptedString.Text = "029101801F382700039B%*4167********4719^W/F^*******************************?*;4167********4719=*******************?*510054370DE33DA0F116BB36AA3CE9A1C1113B0CF656B5BAC9BF2178A1ECCB3825DCDAD8006AB98CF0F5D5EB91C051BA4AE793936C656BAE614EEAF28D0416FF63D7FB25DF2F12BF879D6CC3885915ADC7A2872F119E996EE63F4E39A137B5235283A70F987364E77D1F9227D58C0A1BDD0CCA208F48EBC88DC29329A21B635E585A38DCAF0D192A629949763C000000000C495F03";
            txtKey.Text = "9EE33DAD762F8FFD2C58B519734C615B";
        }
    }
}
