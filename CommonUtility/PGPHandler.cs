using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Configuration;
using System.Threading;
using System.Security.Cryptography.X509Certificates;
using System.Linq;

namespace CommonUtility
{
    public class PGPHandler
    {
        static string m_DecryptedFile = "";
        private static Mutex mutex = new Mutex();  
        public static bool Decrypt(string Src, string Dest, ref string ErrorMessage)
        {
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            m_DecryptedFile = Dest;
            if (!File.Exists(Src))
                throw new Exception("PGPDecrypt -> Source File Does Not Exist");
            SBPGPKeys.TElPGPKeyring keyring = new SBPGPKeys.TElPGPKeyring();
            SBPGP.TElPGPReader pgpReader = new SBPGP.TElPGPReader();
            string publicKey = ConfigurationManager.AppSettings["PublicKey"];
            string secretKey = ConfigurationManager.AppSettings["SecretKey"];

            keyring.Load(publicKey, secretKey, true);

            pgpReader.DecryptingKeys = keyring;
            pgpReader.VerifyingKeys = keyring;

            pgpReader.OnCreateOutputStream += new SBPGP.TSBPGPCreateOutputStreamEvent(OnCreateOutputStream);
            pgpReader.OnKeyPassphrase += new SBPGPStreams.TSBPGPKeyPassphraseEvent(OnKeyPassphrase);

            System.IO.FileStream oInFile = null;
            oInFile = new System.IO.FileStream(Src, FileMode.Open);
            try
            {
                pgpReader.DecryptAndVerify(oInFile, 0);
                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = "ErrorMessage: " + ex.Message + " : " + ex.StackTrace;
                return false;
            }
            finally
            {
                oInFile.Close();
                mutex.ReleaseMutex();    // Release the Mutex.  
                //File.Delete(Src);
            }
        }

        public static FileStream Decrypt2FileStream(string Src, string Dest, ref string ErrorMessage)
        {
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            m_DecryptedFile = Dest;
            if (!File.Exists(Src))
                throw new Exception("PGPDecrypt -> Source File Does Not Exist");
            SBPGPKeys.TElPGPKeyring keyring = new SBPGPKeys.TElPGPKeyring();
            SBPGP.TElPGPReader pgpReader = new SBPGP.TElPGPReader();
            string publicKey = ConfigurationManager.AppSettings["PublicKey"];
            string secretKey = ConfigurationManager.AppSettings["SecretKey"];

            keyring.Load(publicKey, secretKey, true);

            pgpReader.DecryptingKeys = keyring;
            pgpReader.VerifyingKeys = keyring;

            pgpReader.OnCreateOutputStream += new SBPGP.TSBPGPCreateOutputStreamEvent(OnCreateOutputStream);
            pgpReader.OnKeyPassphrase += new SBPGPStreams.TSBPGPKeyPassphraseEvent(OnKeyPassphrase);

            System.IO.FileStream oInFile = null;
            oInFile = new System.IO.FileStream(Src, FileMode.Open);
            try
            {
                pgpReader.DecryptAndVerify(oInFile, 0);
                //return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = "ErrorMessage: " + ex.Message + " : " + ex.StackTrace;
                //return false;
            }
            finally
            {
                //oInFile.Close();
                //File.Delete(Src);
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

            return oInFile;
        }

        public static bool Encrypt(string Src, string Dest, ref string ErrorMessage)
        {
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            string message = string.Empty;

            m_DecryptedFile = Dest;
            if (!File.Exists(Src))
                throw new Exception("Encrypt -> Source File Does Not Exist");


            System.IO.FileStream oInFile, oOutFile;
            System.IO.FileInfo info;

            SBPGPKeys.TElPGPKeyring keyring = new SBPGPKeys.TElPGPKeyring();
            SBPGP.TElPGPWriter pgpWriter = new SBPGP.TElPGPWriter();
            string publicKey = ConfigurationManager.AppSettings["PublicKey"];
            string secretKey = ConfigurationManager.AppSettings["SecretKey"];

            keyring.Load(publicKey, secretKey, true);

            pgpWriter.Compress = false;
            pgpWriter.EncryptingKeys = keyring;
            pgpWriter.SigningKeys = keyring;
            pgpWriter.EncryptionType = SBPGP.TSBPGPEncryptionType.etPublicKey;

            info = new System.IO.FileInfo(Src);
            pgpWriter.Filename = info.Name;
            pgpWriter.InputIsText = false;
            pgpWriter.Passphrases.Clear();
            pgpWriter.Passphrases.Add("");
            pgpWriter.Protection = SBPGPConstants.TSBPGPProtectionType.ptNormal;
            pgpWriter.SignBufferingMethod = SBPGP.TSBPGPSignBufferingMethod.sbmRewind;
            pgpWriter.SymmetricKeyAlgorithm = SBPGPConstants.Unit.SB_PGP_ALGORITHM_SK_CAST5;

            pgpWriter.Timestamp = DateTime.Now;
            pgpWriter.UseNewFeatures = false;
            pgpWriter.UseOldPackets = false;

            oInFile = new FileStream(Src, FileMode.Open);
            oOutFile = new FileStream(Dest, FileMode.Create);
            try
            {
                pgpWriter.Encrypt(oInFile, oOutFile, 0);
                return true;
            }
            catch (Exception exc)
            {
                ErrorMessage = "ErrorMessage: " + exc.Message + " : " + exc.StackTrace;
                return false;
            }
            finally
            {
                oOutFile.Close();
                oInFile.Close();
                mutex.ReleaseMutex();    // Release the Mutex.  
            }

        }

        public static bool Encrypt(string Src, string Dest, string publicKey, string secretKey, ref string ErrorMessage)
        {
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            //SBUtils.Unit.SetLicenseKey("D84FD80E2C510DE7D554A2B5B448FE3CC9C2073B16A57C36B1D1341DBC421A9F0D1D2D1F8920917BAB06A4EDE0A33071C66133F5A0587B7CE3ABBC1AD8F17A085C0EC324E154068595C215108ACDB81853F2A14CCCF6EAE571F690CFCB6DEE4A8BF99216C24167A4E4D6FCDE948FF2D611E985A32670AFB60ABA7B62278485DBD14BE247294D0F404F9455ACD37CC112F7555F802E81D6B979585AC75E6D2EA4E63D01CC793355F57F716133491342FCECE333046A395723B7DD23BB2F3299B75D62315A3B789C93903E713121B4A3BAC41906994DBDE3F32B697E5418B09F512555A7C3B5C4B47B9B680B5C8671B937C7956A49D944EA147B46D5F9B9C0AA93");
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            string message = string.Empty;

            m_DecryptedFile = Dest;
            if (!File.Exists(Src))
                throw new Exception("Encrypt -> Source File Does Not Exist");


            System.IO.FileStream oInFile, oOutFile;
            System.IO.FileInfo info;

            SBPGPKeys.TElPGPKeyring keyring = new SBPGPKeys.TElPGPKeyring();
            SBPGP.TElPGPWriter pgpWriter = new SBPGP.TElPGPWriter();

            
            keyring.Load(publicKey, secretKey, true);

            pgpWriter.Compress = false;
            pgpWriter.EncryptingKeys = keyring;
            pgpWriter.SigningKeys = keyring;
            pgpWriter.EncryptionType = SBPGP.TSBPGPEncryptionType.etPublicKey;

            info = new System.IO.FileInfo(Src);
            pgpWriter.Filename = info.Name;
            pgpWriter.InputIsText = false;
            pgpWriter.Passphrases.Clear();
            pgpWriter.Passphrases.Add("");
            pgpWriter.Protection = SBPGPConstants.TSBPGPProtectionType.ptNormal;
            pgpWriter.SignBufferingMethod = SBPGP.TSBPGPSignBufferingMethod.sbmRewind;
            pgpWriter.SymmetricKeyAlgorithm = SBPGPConstants.Unit.SB_PGP_ALGORITHM_SK_CAST5;

            pgpWriter.Timestamp = DateTime.Now;
            pgpWriter.UseNewFeatures = false;
            pgpWriter.UseOldPackets = false;

            oInFile = new FileStream(Src, FileMode.Open);
            oOutFile = new FileStream(Dest, FileMode.Create);
            try
            {                
                pgpWriter.Encrypt(oInFile, oOutFile, 0);
                return true;
            }
            catch (Exception exc)
            {
                ErrorMessage = "ErrorMessage: " + exc.Message + " : " + exc.StackTrace;
                return false;
            }
            finally
            {
                oOutFile.Close();
                oInFile.Close();
                mutex.ReleaseMutex();    // Release the Mutex.
            }

        }

        public static bool EncryptAndSign(string Src, string Dest, string publicKey, string secretKey, ref string ErrorMessage)
        {
            var result = false;
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter.  
            SBUtils.Unit.SetLicenseKey("7E1524A08819A0E194C7C1D955E3B8682961791AF92F660EF0F7ACF443F3FAD5292F808666F3585C9A23EEB065471848075FA21CC39B6497548EE15BFDEC02B32BBCFD8C9C3E28A7D86AE12CFA170E1CB4B325B8D0ACB77E9E00E2C2574B35A2C38979CEBAF4F302FA70EE3340AFA3BE1CA9FE9AAEC920BECE0035A676A2F502FC8C175E854C5F928522B2BC5E0F3748BF9063D4F9BBCF07F09CB43F94C88DD2C161BA51EF1BEEA4A2AB7F81A2AA8258CD33588F18CA25427A83473C382E757E55ADF41050C89AF5B4F11512C30A6E352DE0A8D86D2C432DFE280F78F849CFACD62CA0666CA13D3D3436905D0F4DAB6D97E7AD1FD0DBCC2E526BD61C354B7C09");
            string message = string.Empty;

            m_DecryptedFile = Dest;
            if (!File.Exists(Src))
                throw new Exception("Encrypt -> Source File Does Not Exist");


            System.IO.FileStream oInFile, oOutFile;
            System.IO.FileInfo info;

            SBPGPKeys.TElPGPKeyring keyring = new SBPGPKeys.TElPGPKeyring();
            SBPGP.TElPGPWriter pgpWriter = new SBPGP.TElPGPWriter();


            keyring.Load(publicKey, secretKey, true);

            pgpWriter.Compress = false;
            pgpWriter.EncryptingKeys = keyring;
            pgpWriter.SigningKeys = keyring;
            pgpWriter.EncryptionType = SBPGP.TSBPGPEncryptionType.etPublicKey;

            info = new System.IO.FileInfo(Src);
            pgpWriter.Filename = info.Name;
            pgpWriter.InputIsText = false;
            pgpWriter.Passphrases.Clear();
            pgpWriter.Passphrases.Add("");
            pgpWriter.OnKeyPassphrase += new SBPGPStreams.TSBPGPKeyPassphraseEvent(OnKeyPassphrase);
            pgpWriter.Protection = SBPGPConstants.TSBPGPProtectionType.ptNormal;
            pgpWriter.SignBufferingMethod = SBPGP.TSBPGPSignBufferingMethod.sbmRewind;
            pgpWriter.SymmetricKeyAlgorithm = SBPGPConstants.Unit.SB_PGP_ALGORITHM_SK_CAST5;

            pgpWriter.Timestamp = DateTime.Now;
            pgpWriter.UseNewFeatures = true;
            pgpWriter.UseOldPackets = false;

            oInFile = new FileStream(Src, FileMode.Open);
            oOutFile = new FileStream(Dest, FileMode.Create);
            try
            {
                pgpWriter.EncryptAndSign(oInFile, oOutFile, 0);
                result = true;
            }
            catch (Exception exc)
            {
                ErrorMessage = "ErrorMessage: " + exc.Message + " : " + exc.StackTrace;
                result = false;
            }
            finally
            {
                oOutFile.Close();
                oInFile.Close();
                mutex.ReleaseMutex();    // Release the Mutex.
            }
            return result;
        }
        public static bool EncryptAndSign(string Src, string Dest, ref string ErrorMessage)
        {
            string publicKey = ConfigurationManager.AppSettings.AllKeys.Contains("PublicKey") ? ConfigurationManager.AppSettings["PublicKey"] : "";            
            string secretKey = ConfigurationManager.AppSettings.AllKeys.Contains("SecretKey") ? ConfigurationManager.AppSettings["SecretKey"] : "";
            return EncryptAndSign(Src, Dest, publicKey, secretKey, ref ErrorMessage);
        }
        private static void OnCreateOutputStream(object Sender, string Filename, System.DateTime TimeStamp, ref System.IO.Stream Stream, ref bool FreeOnExit)
        {
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter. 
            Stream = new System.IO.FileStream(m_DecryptedFile, FileMode.Create);
            FreeOnExit = true;
            mutex.ReleaseMutex();    // Release the Mutex.  
        }


        private static void OnKeyPassphrase(object Sender, SBPGPKeys.TElPGPCustomSecretKey Key, ref string Passphrase, ref bool Cancel)
        {
            mutex.WaitOne();   // Wait until it is safe to enter.
            Thread.Sleep(500);    // Wait until it is safe to enter. 
            string pass = "primus9841";
            if (pass == "" || pass.Length <= 0)
                throw new Exception("OnKeyPassphrase -> Password Required for Decrypt");
            Passphrase = pass;
            mutex.ReleaseMutex();    // Release the Mutex.  
        }

    }
}
