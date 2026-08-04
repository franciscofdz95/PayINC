using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Collections;
using SBSimpleFTPS;

using SBUtils;
using SBSftpCommon;
using SBSSHConstants;
using SBSimpleSftp;
using SBSSHKeyStorage;
using SBX509;
using SBCustomCertStorage;

namespace CommonUtility
{
    public class FTPSHandler
    {
        static SBSimpleFTPS.TElSimpleFTPSClient Client = new TElSimpleFTPSClient();


        public static void Download(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
        {
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 990;
            Client.Username = UserName;
            Client.Password = Password;
            Client.PassiveMode = false;
            Client.UseSSL = true;
            Client.EncryptDataChannel = true;
            Client.SSLMode = SBSSLCommon.TSBSSLMode.smImplicit;
            Client.AuthCmd = 2; //ssl

            //TElX509Certificate cert;
            //Client.CertStorage = new TElMemoryCertStorage();            
            //cert = new TElX509Certificate();
            //Client.CertStorage.Add(cert, true);


            //Client.OnCertificateValidate += new SBSSLCommon.TSBCertificateValidateEvent(Client_OnCertificateValidate);
            Client.OnTextDataLine += new SBSimpleFTPS.TSBFTPSTextDataEvent(Client_OnTextDataLine);

            try
            {
                Client.Open();
                Client.Login();

                ArrayList list = new ArrayList();
                //Client.ListDirectory("./", list, "", false, true, false);
                Client.DownloadFile("MerchantChbks20120501.xml", @"c:\BankFilesMonrovia\MerchantChbks20120501.xml");
                Client.DownloadFile(RemoteFileName, LocalFileName);
            }
            catch (Exception exc)
            {
                string msg = exc.Message;


            }
            finally
            {

            }
        }

        static private void Client_OnCertificateValidate(object Sender, TElX509Certificate Certificate, ref bool Validate)
        {
            //System.Console.WriteLine("Server certificate received");
            Validate = true; // NEVER do this. You MUST check the key validity somehow
        }

        static private void Client_OnTextDataLine(object Sender, byte[] TextLine)
        {
            string response = System.Text.UTF8Encoding.UTF8.GetString(TextLine);
            TSBFTPFileInfo FileInfo = new TSBFTPFileInfo();

            try
            {
                if (Client.ExtMLSTSupported)
                {
                    TElSimpleFTPSClient.ParseMLSDEntry(response, ref FileInfo);
                }
                else
                {
                    TElSimpleFTPSClient.ParseFileListEntry(response, ref FileInfo);
                }
                System.Console.WriteLine(FileInfo.FileName);
            }
            catch (Exception)
            {
                // Couldn't parse the entry, so just write what we've received
                System.Console.WriteLine(response);
            }
        }

        //static void Upload(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
        //{
        //    FileStream stream = new FileStream(parLocalName, FileMode.Open);
        //    try
        //    {
        //        Client.Send(stream, parRemoteName);
        //    }
        //    finally
        //    {
        //        stream.Close();
        //    }
        //}

    }
}
