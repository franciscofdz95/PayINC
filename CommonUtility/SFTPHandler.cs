using System;
using System.Data;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Collections;

using SBUtils;
using SBSftpCommon;
using SBSSHConstants;
using SBSimpleSftp;
using SBSSHKeyStorage;
using SBTypes;
using System.Threading;
using System.Configuration;

namespace CommonUtility
{
    public class SFTPHandler
    {
        private static TElSSHMemoryKeyStorage KeyStorage = new TElSSHMemoryKeyStorage();
        private static TElSimpleSFTPClient Client = new TElSimpleSFTPClient();

        private const string DEVELOPERS_EMAIL = "Irvine.developers@paysafe.com";
        private const string SFTP_EMAIL = "Irvine.SFTP@paysafe.com";
        private static Mutex mutex = new Mutex();

        /// <summary>
        /// SFTP Thread Wait Time 
        /// </summary>
        private static int FTPWaitTime
        {
            get
            {
                int _default = 15000; //set default 15 Secs
                int temp;
                try
                {
                    string _waitTime = ConfigurationManager.AppSettings["SFTP_WaitTime"].ToString();
                    if (!string.IsNullOrEmpty(_waitTime))
                        _default = int.TryParse(_waitTime, out temp) ? temp : _default;
                }
                catch (Exception ex)
                { }
                return _default;
            }
        }

        public SFTPHandler()
        {
        }
        public static bool Upload(string URL, string UserName, string Password)
        {


            bool perform = false;
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.
            //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            // SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09"); 
            // set connection parameters 
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            Client.Address = URL;
            Client.Port = 2222;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);
            try
            {
                Client.Open();
                // Client.UploadFile(LocalFileName, RemoteFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                throw ex;
                //Email.SendEmail("SFTP Upload Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }

        public static bool RenameFile(string URL, string UserName, string Password, string OldPath, string NewPath)
        {
            bool perform = false;
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            try
            {
                Client.Open();
                Client.RenameFile(OldPath, NewPath);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                throw ex;
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }

        public static bool UploadStream(string URL, string UserName, string Password, string RemoteFileName, Stream LocalStream)
        {
            bool perform = false;
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                Client.UploadStream(LocalStream, RemoteFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                throw ex;
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }

        public static bool FileExists(string URL, string UserName, string Password, string Path)
        {
            bool perform = false;
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                perform = Client.FileExists(Path);
            }
            catch (Exception ex)
            {
                perform = false;
                throw ex;
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }

        public static bool MakeDirectory(string URL, string UserName, string Password, string Path)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.
            // SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                TElSftpFileAttributes Attributes = new TElSftpFileAttributes();

                Attributes.UserRead = true;
                Attributes.UserWrite = true;
                Attributes.UserExecute = false;
                Attributes.GroupRead = true;
                Attributes.GroupWrite = true;
                Attributes.GroupExecute = false;
                Attributes.OtherRead = true;
                Attributes.OtherWrite = true;
                Attributes.OtherExecute = false;
                Attributes.ATime = DateTime.Now;


                if (!Client.FileExists(Path))
                {
                    Client.MakeDirectory(Path, Attributes);

                    perform = true;
                }
            }
            catch (Exception ex)
            {
                perform = false;
                throw ex;
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }


            return perform;
        }

        public static bool DeleteFile(string URL, string UserName, string Password, string RemoteFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            try
            {
                Client.Open();
                Client.RemoveFile(RemoteFileName);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Delete Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }

        public static bool DeleteFile(string URL, int Port, string UserName, string Password, string RemoteFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = Port;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            try
            {
                Client.Open();
                Client.RemoveFile(RemoteFileName);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Delete Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }
        public static ArrayList ListDirectory(string URL, string UserName, string Password, string RemotePath, string PrivateKeyFile)
        {
            ArrayList list = new ArrayList();
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            //Crypto c = new Crypto();
            //string licenseKey = c.Decrypt("AAAAB3NzaC1yc2EAAAADAQABAAACAQCnDiXBhRrufnd5qVIhsVe7S3RAXVvNfy/BBgo2sBASlxrUz7gxYWqUFfo7rWWn70QY42qtasHmUWWeC0o6WaXOAl639EOfmMEI+v/p6guJ8iAXLkuEavTg6q1qDrmjnC+BrkOVg7pnMbUD7SDn5QFO0bvfqYhF3vdAv+AnQYz0NVlwuNdf7ZBQ89NHPdzLgf71bFhoLSI+sCoZZS1LQAUImC6qqrMwd+CBZ6twvHAt+BQWSCofL+jO2BU2w2pJCeM52iTNUrNg+kJO6TchfQrS5JpOn0215ZlN7LItFYePaNF6d8aBbzPjEAXqoHkr7tpvuacQqQMZFg+dly6BbDGd2GJLpVFDSbZXT+e1/qWfyPqwLZkQ2NbcaWGL5hFgg3b6D0SKlbzwdyrDI8FJ9dvKrisUbO6+J39kyfXtXH65Hmiqsyn7lEZuv5EsWw9GI7rcSbiJfjrfBoTyEpRVx1lHNNoM/s4j5K72I4Oqllm/dk9ptljpW6Ojzsd9pYIbMImGMK7zlOJkqvleYS2eJxfSjXWN2P84kMqHaEj08xDxB57YdsC4BeVkSFIuGOXF2PtBLqlGWE+qWcP7GPj1b9uF3REz8JD0uxXF7Jfj6/cCfMSkzUM5qJ4/VN3ULAoamz5+8Mm67O4lTsUCeAOSgZQYRPiixfA9lhnM/qO/ZuQV2Q==");
            //SBUtils.Unit.SetLicenseKey(licenseKey);
            //SBUtils.Unit.SetLicenseKey("AAAAB3NzaC1yc2EAAAADAQABAAACAQCnDiXBhRrufnd5qVIhsVe7S3RAXVvNfy/BBgo2sBASlxrUz7gxYWqUFfo7rWWn70QY42qtasHmUWWeC0o6WaXOAl639EOfmMEI+v/p6guJ8iAXLkuEavTg6q1qDrmjnC+BrkOVg7pnMbUD7SDn5QFO0bvfqYhF3vdAv+AnQYz0NVlwuNdf7ZBQ89NHPdzLgf71bFhoLSI+sCoZZS1LQAUImC6qqrMwd+CBZ6twvHAt+BQWSCofL+jO2BU2w2pJCeM52iTNUrNg+kJO6TchfQrS5JpOn0215ZlN7LItFYePaNF6d8aBbzPjEAXqoHkr7tpvuacQqQMZFg+dly6BbDGd2GJLpVFDSbZXT+e1/qWfyPqwLZkQ2NbcaWGL5hFgg3b6D0SKlbzwdyrDI8FJ9dvKrisUbO6+J39kyfXtXH65Hmiqsyn7lEZuv5EsWw9GI7rcSbiJfjrfBoTyEpRVx1lHNNoM/s4j5K72I4Oqllm/dk9ptljpW6Ojzsd9pYIbMImGMK7zlOJkqvleYS2eJxfSjXWN2P84kMqHaEj08xDxB57YdsC4BeVkSFIuGOXF2PtBLqlGWE+qWcP7GPj1b9uF3REz8JD0uxXF7Jfj6/cCfMSkzUM5qJ4/VN3ULAoamz5+8Mm67O4lTsUCeAOSgZQYRPiixfA9lhnM/qO/ZuQV2Q==");

            // set connection parameters 
            Client.KeyStorage = KeyStorage;

            Client.Username = UserName;
            Client.Password = Password;
            Client.Address = URL;
            Client.Port = 22;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PASSWORD | SBSSHConstants.Unit.SSH_AUTH_TYPE_KEYBOARD;
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            int err = Key.LoadPrivateKey(PrivateKeyFile, "");
            if (err == 0)
            {
                KeyStorage.Add(Key);
                Client.AuthenticationTypes = Client.AuthenticationTypes | SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
            }
            else
            {
                Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            }



            try
            {
                Client.Open();
                Client.ListDirectory(RemotePath, list);
            }
            catch (Exception ex)
            {
                Email.SendEmail("SFTP ListDirectory Failed for " + UserName, RemotePath + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);

            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return list;

        }

        public static ArrayList ListDirectory(string URL, int port, string UserName, string Password, string RemotePath, string PrivateKeyFile)
        {
            ArrayList list = new ArrayList();

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            //Crypto c = new Crypto();
            //string licenseKey = c.Decrypt("AAAAB3NzaC1yc2EAAAADAQABAAACAQCnDiXBhRrufnd5qVIhsVe7S3RAXVvNfy/BBgo2sBASlxrUz7gxYWqUFfo7rWWn70QY42qtasHmUWWeC0o6WaXOAl639EOfmMEI+v/p6guJ8iAXLkuEavTg6q1qDrmjnC+BrkOVg7pnMbUD7SDn5QFO0bvfqYhF3vdAv+AnQYz0NVlwuNdf7ZBQ89NHPdzLgf71bFhoLSI+sCoZZS1LQAUImC6qqrMwd+CBZ6twvHAt+BQWSCofL+jO2BU2w2pJCeM52iTNUrNg+kJO6TchfQrS5JpOn0215ZlN7LItFYePaNF6d8aBbzPjEAXqoHkr7tpvuacQqQMZFg+dly6BbDGd2GJLpVFDSbZXT+e1/qWfyPqwLZkQ2NbcaWGL5hFgg3b6D0SKlbzwdyrDI8FJ9dvKrisUbO6+J39kyfXtXH65Hmiqsyn7lEZuv5EsWw9GI7rcSbiJfjrfBoTyEpRVx1lHNNoM/s4j5K72I4Oqllm/dk9ptljpW6Ojzsd9pYIbMImGMK7zlOJkqvleYS2eJxfSjXWN2P84kMqHaEj08xDxB57YdsC4BeVkSFIuGOXF2PtBLqlGWE+qWcP7GPj1b9uF3REz8JD0uxXF7Jfj6/cCfMSkzUM5qJ4/VN3ULAoamz5+8Mm67O4lTsUCeAOSgZQYRPiixfA9lhnM/qO/ZuQV2Q==");
            //SBUtils.Unit.SetLicenseKey(licenseKey);
            //SBUtils.Unit.SetLicenseKey("AAAAB3NzaC1yc2EAAAADAQABAAACAQCnDiXBhRrufnd5qVIhsVe7S3RAXVvNfy/BBgo2sBASlxrUz7gxYWqUFfo7rWWn70QY42qtasHmUWWeC0o6WaXOAl639EOfmMEI+v/p6guJ8iAXLkuEavTg6q1qDrmjnC+BrkOVg7pnMbUD7SDn5QFO0bvfqYhF3vdAv+AnQYz0NVlwuNdf7ZBQ89NHPdzLgf71bFhoLSI+sCoZZS1LQAUImC6qqrMwd+CBZ6twvHAt+BQWSCofL+jO2BU2w2pJCeM52iTNUrNg+kJO6TchfQrS5JpOn0215ZlN7LItFYePaNF6d8aBbzPjEAXqoHkr7tpvuacQqQMZFg+dly6BbDGd2GJLpVFDSbZXT+e1/qWfyPqwLZkQ2NbcaWGL5hFgg3b6D0SKlbzwdyrDI8FJ9dvKrisUbO6+J39kyfXtXH65Hmiqsyn7lEZuv5EsWw9GI7rcSbiJfjrfBoTyEpRVx1lHNNoM/s4j5K72I4Oqllm/dk9ptljpW6Ojzsd9pYIbMImGMK7zlOJkqvleYS2eJxfSjXWN2P84kMqHaEj08xDxB57YdsC4BeVkSFIuGOXF2PtBLqlGWE+qWcP7GPj1b9uF3REz8JD0uxXF7Jfj6/cCfMSkzUM5qJ4/VN3ULAoamz5+8Mm67O4lTsUCeAOSgZQYRPiixfA9lhnM/qO/ZuQV2Q==");
            // set connection parameters 
            Client.KeyStorage = KeyStorage;

            Client.Username = UserName;
            Client.Password = Password;
            Client.Address = URL;
            Client.Port = port;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PASSWORD | SBSSHConstants.Unit.SSH_AUTH_TYPE_KEYBOARD;
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            int err = Key.LoadPrivateKey(PrivateKeyFile, "");
            if (err == 0)
            {
                KeyStorage.Add(Key);
                Client.AuthenticationTypes = Client.AuthenticationTypes | SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
            }
            else
            {
                Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            }



            try
            {
                Client.Open();
                Client.ListDirectory(RemotePath, list);
            }
            catch (Exception ex)
            {
                Email.SendEmail("SFTP ListDirectory Failed for " + UserName, RemotePath + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);

            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return list;

        }

        private static void OnSocketConnectCallback(IAsyncResult asyncResult)
        {

        }

        public static ArrayList ListDirectory(string URL, string UserName, string Password, string RemoteFileName)
        {
            ArrayList list = new ArrayList();

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            try
            {
                Client.Open();
                Client.ListDirectory(RemoteFileName, list);
            }
            catch (Exception ex)
            {
                Email.SendEmail("SFTP ListDirectory Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);

            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return list;

        }

        public static ArrayList ListDirectory(string URL, int Port, string UserName, string Password, string RemoteFileName)
        {
            ArrayList list = new ArrayList();

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = Port;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            try
            {
                Client.Open();
                Client.ListDirectory(RemoteFileName, list);
            }
            catch (Exception ex)
            {
                Email.SendEmail("SFTP ListDirectory Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);

            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return list;

        }
        public static bool Download(string URL, string UserName, string Password, Dictionary<string, string> Files)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                foreach (KeyValuePair<string, string> file in Files)
                {
                    Client.DownloadFile(file.Key, file.Value, TSBFileTransferMode.ftmOverwrite);
                }

                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Download() 1 Failed for " + UserName, "Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }

        public static bool Download(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            // SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                Client.DownloadFile(RemoteFileName, LocalFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Download() 2 Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }

        public static bool Download(string URL, int Port, string UserName, string Password, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            // SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = Port;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                Client.DownloadFile(RemoteFileName, LocalFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Download() 2 Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }
        public static bool Download(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName, string PrivateKeyFile)
        {
            bool perform = false;
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.KeyStorage = KeyStorage;

            Client.Username = UserName;
            Client.Password = Password;
            Client.Address = URL;
            Client.Port = 22;
            //Client.CommandTimeout = 5;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PASSWORD | SBSSHConstants.Unit.SSH_AUTH_TYPE_KEYBOARD;
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            int err = Key.LoadPrivateKey(PrivateKeyFile, "");
            if (err == 0)
            {
                KeyStorage.Add(Key);
                Client.AuthenticationTypes = Client.AuthenticationTypes | SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
            }
            else
            {
                Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            }

            try
            {
                Client.Open();
                Client.DownloadFile(RemoteFileName, LocalFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Download() 3 Failed for " + UserName, RemoteFileName + ". Error StackTrace: " + ex.StackTrace + Environment.NewLine + " Error Message: " + ex.Message, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }

        public static bool Download(string URL, int port, string UserName, string Password, string privateKeyFilePath, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = port;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();

            TElSSHKey Key = new TElSSHKey();
            Key.LoadPrivateKey(privateKeyFilePath, "");
            KeyStorage.Add(Key);

            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                Client.DownloadFile(RemoteFileName, LocalFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Download() 4 Failed for " + UserName, RemoteFileName + " LocalFileName " + LocalFileName + " . Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex. 
            }

            return perform;

        }

        public static bool DownloadFiles(string url, int port, string userName, string password, string privateKeyFilePath, string remoteDirectory, string localDirectory, string fileMask)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = url;
            Client.Port = port;
            Client.Username = userName;
            Client.Password = password;

            KeyStorage.Clear();

            TElSSHKey Key = new TElSSHKey();
            Key.LoadPrivateKey(privateKeyFilePath, "");
            KeyStorage.Add(Key);

            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

            try
            {
                Client.Open();
                Client.DownloadFiles(remoteDirectory, fileMask, localDirectory, TSBFileTransferMode.ftmOverwrite, false, TSBCaseConversion.sccNone, false);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP DownloadFiles() 1 Failed for " + userName, remoteDirectory + " localDirectory " + localDirectory + " fileMask " + fileMask + " . Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex. 
            }

            return perform;

        }

        public static bool DownloadFiles(string url, int port, string userName, string password, string remoteDirectory, string localDirectory, string fileMask)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = url;
            Client.Port = port;
            Client.Username = userName;
            Client.Password = password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);


            try
            {
                Client.Open();
                Client.DownloadFiles(remoteDirectory, fileMask, localDirectory, TSBFileTransferMode.ftmOverwrite, false, TSBCaseConversion.sccNone, false);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP DownloadFiles() 2 Failed for " + userName, remoteDirectory + " localDirectory " + localDirectory + " fileMask " + fileMask + " . Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex. 
            }

            return perform;
        }

        public static bool DownloadFDFG(string url, int port, string userName, string password, string privateKeyFilePath, string remoteDirectory, string localDirectory, string fileMask)
        {
            bool perform = false;
            try
            {
                mutex.WaitOne();   // Wait until it is safe to enter.
                Thread.Sleep(FTPWaitTime);    // Wait until it is safe to enter.

                //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
                SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
                // set connection parameters 
                Client.Address = url;
                Client.Port = port;
                Client.Username = userName;
                Client.Password = password;

                KeyStorage.Clear();

                TElSSHKey Key = new TElSSHKey();
                Key.LoadPrivateKey(privateKeyFilePath, "");
                KeyStorage.Add(Key);

                Client.KeyStorage = KeyStorage;
                //Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
                Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

                Client.Open();
                Client.DownloadFiles(remoteDirectory, fileMask, localDirectory, TSBFileTransferMode.ftmOverwrite, false, TSBCaseConversion.sccNone, false);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP DownloadFiles() 1 Failed for " + userName, remoteDirectory + " localDirectory " + localDirectory + " fileMask " + fileMask + " . Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex. 
            }

            return perform;

        }
        public static bool Upload(string URL, string UserName, string Password, Dictionary<string, string> Files)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);
            try
            {
                Client.Open();
                foreach (KeyValuePair<string, string> file in Files)
                {
                    Client.UploadFile(file.Key, file.Value, TSBFileTransferMode.ftmOverwrite);
                }

                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Upload() 1 Failed for " + UserName, "Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex. 
            }

            return perform;

        }

        public static bool UploadWithNoKey(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.

            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);
            try
            {
                Client.Open();
                Client.UploadFile(LocalFileName, RemoteFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Upload() 2 Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex. 
            }

            return perform;

        }



        public static bool Upload(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;

            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            // set connection parameters 
            Client.Address = URL;
            Client.Port = 22;
            Client.Username = UserName;
            Client.Password = Password;

            KeyStorage.Clear();
            TElSSHKey Key = new TElSSHKey();
            Client.KeyStorage = KeyStorage;
            Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);
            Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);
            try
            {
                Client.Open();
                Client.UploadFile(LocalFileName, RemoteFileName, TSBFileTransferMode.ftmOverwrite);
                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Upload() 2 Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;

        }

        public static bool Upload(string URL, int port, string UserName, string Password, string privateKeyFilePath, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;
            try
            {
                mutex.WaitOne();   // Wait until it is safe to enter.
                Thread.Sleep(FTPWaitTime);    // Wait until it is safe to enter.

                //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
                SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
                // set connection parameters 
                Client.Address = URL;
                Client.Port = port;
                Client.Username = UserName;
                Client.Password = Password;

                KeyStorage.Clear();

                TElSSHKey Key = new TElSSHKey();
                Key.LoadPrivateKey(privateKeyFilePath, "");
                KeyStorage.Add(Key);

                Client.KeyStorage = KeyStorage;

                Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
                Client.SSHAuthOrder = SBSSHCommon.TSBSSHAuthOrder.aoKbdIntLast;
                Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

                Client.Open();
                Client.UploadFile(LocalFileName, RemoteFileName, TSBFileTransferMode.ftmOverwrite);

                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Upload() 3 Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }

        public static bool UploadFDFG(string URL, int port, string UserName, string Password, string privateKeyFilePath, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;
            try
            {
                mutex.WaitOne();   // Wait until it is safe to enter. 15000
                Thread.Sleep(FTPWaitTime); // Wait until it is safe to enter.

                //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
                SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
                // set connection parameters 
                Client.Address = URL;
                Client.Port = port;
                Client.Username = UserName;
                Client.Password = Password;

                KeyStorage.Clear();

                TElSSHKey Key = new TElSSHKey();
                Key.LoadPrivateKey(privateKeyFilePath, "");
                KeyStorage.Add(Key);

                Client.KeyStorage = KeyStorage;

                //Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
                Client.SSHAuthOrder = SBSSHCommon.TSBSSHAuthOrder.aoKbdIntLast;
                Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

                Client.Open();
                Client.UploadFile(LocalFileName, RemoteFileName, TSBFileTransferMode.ftmOverwrite);

                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("Settlement SFTP UploadFDFG() Failed for " + UserName, RemoteFileName + ". Error: " + ex.ToString() + ". StackTrace " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }
        public static bool Upload(string URL, int port, string UserName, string Password, string privateKeyFilePath, string KeyPassPhrase, string RemoteFileName, string LocalFileName)
        {
            bool perform = false;

            try
            {
                mutex.WaitOne();   // Wait until it is safe to enter.
                Thread.Sleep(500);    // Wait until it is safe to enter.  
                //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
                SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
                // set connection parameters 
                Client.Address = URL;
                Client.Port = port;
                Client.Username = UserName;
                Client.Password = Password;

                KeyStorage.Clear();

                TElSSHKey Key = new TElSSHKey();
                Key.LoadPrivateKey(privateKeyFilePath, KeyPassPhrase);
                KeyStorage.Add(Key);

                Client.KeyStorage = KeyStorage;

                Client.AuthenticationTypes = SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY;
                Client.SSHAuthOrder = SBSSHCommon.TSBSSHAuthOrder.aoKbdIntLast;
                Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(SftpClient_OnKeyValidate);

                Client.Open();
                Client.UploadFile(LocalFileName, RemoteFileName, TSBFileTransferMode.ftmOverwrite);

                perform = true;
            }
            catch (Exception ex)
            {
                perform = false;
                Email.SendEmail("SFTP Upload() 3 Failed for " + UserName, RemoteFileName + ". Error: " + ex.StackTrace, SFTP_EMAIL, DEVELOPERS_EMAIL);
            }
            finally
            {
                Client.Close(true);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return perform;
        }

        private static void SftpClient_OnAuthenticationFailed(object Sender, int AuthenticationType)
        {
            //Log("Authentication type [" + AuthenticationType.ToString() + "] failed", true);
        }

        private static void SftpClient_OnAuthenticationSuccess(object Sender)
        {
            //Log("Authentication succeeded", false);
        }

        private static void SftpClient_OnCloseConnection(object Sender)
        {
            //Log("SFTP connection closed", false);
        }

        private static void SftpClient_OnError(object Sender, int ErrorCode)
        {
            //Log("Error " + ErrorCode.ToString(), true);
        }

        private static void SftpClient_OnKeyValidate(object Sender, SBSSHKeyStorage.TElSSHKey ServerKey, ref bool Validate)
        {

            // Log("Server key [" + SBUtils.Unit.DigestToStr128(ServerKey.FingerprintMD5, true) + "] received", false);
            Validate = true;
        }
        public static void clearTElSimpleSFTPClient()
        {
            if (Client != null)
            {
                Client.Dispose();
                Client = new TElSimpleSFTPClient();
            }
        }
    }
}
