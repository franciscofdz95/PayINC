//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Collections;
//using System.Collections.Generic;
//using System.IO;

//using SBUtils;
//using SBSftpCommon;
//using SBSSHConstants;
//using SBSimpleSftp;
//using SBSSHKeyStorage;

//public class SFTPHandler
//{
//    private static TElSSHMemoryKeyStorage KeyStorage = new TElSSHMemoryKeyStorage();
//    private TElSimpleSFTPClient Client = new TElSimpleSFTPClient();


//    public SFTPHandler()
//    {
//        Client.OnKeyValidate += new SBSSHCommon.TSSHKeyValidateEvent(this.SftpClient_OnKeyValidate);
//    }


//    public void Download(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
//    {
//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            Client.DownloadFile(RemoteFileName, LocalFileName, TSBSFTPFileTransferMode.ftmOverwrite);
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }

//    }

//    public bool FileExists(string URL, string UserName, string Password, string Path)
//    {
//        bool perform = false;

//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            perform = Client.FileExists(Path); 
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }

//        return perform;
//    }

//    public byte[] DownloadStream(string URL, string UserName, string Password, string Path, int Size)
//    {
//        byte[] file = new byte[Size];


//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
       
//            //Client.(Path,@"c:\temp\hello4.txt");

//            Stream oStream = new MemoryStream();

//            Client.ASCIIMode = false;
//            Client.PipelineLength = 1;
//            Client.DownloadBlockSize = Size;
//            if (Client.FileExists(Path))
//                Client.DownloadStream(Path, oStream, TSBSFTPFileTransferMode.ftmOverwrite);


//            file = new byte[oStream.Length];
//            oStream.Read(file, 0, file.Length);
//            oStream.Close();
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }


//        return file;
//    }

//    public bool MakeDirectory(string URL, string UserName, string Password, string Path)
//    {
//        bool perform = false;

//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            TElSftpFileAttributes Attributes = new TElSftpFileAttributes();

//            Attributes.UserRead = true;
//            Attributes.UserWrite = true;
//            Attributes.UserExecute = false;
//            Attributes.GroupRead = true;
//            Attributes.GroupWrite = true;
//            Attributes.GroupExecute = false;
//            Attributes.OtherRead = true;
//            Attributes.OtherWrite = true;
//            Attributes.OtherExecute = false;
//            Attributes.ATime = DateTime.Now ;


//            if (!Client.FileExists(Path))
//            {
//                Client.MakeDirectory(Path, Attributes);
               
//                perform = true;
//            }
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }
        

//        return perform;
//    }

//    public ArrayList ListDirectory(string URL, string UserName, string Password, string Path)
//    {
//        ArrayList list = new ArrayList();

//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            Client.ListDirectory(Path, list);
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }

//        return list;
//    }


//    public void RenameFile(string URL, string UserName, string Password, string OldPath, string NewPath)
//    {
//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            Client.RenameFile(OldPath, NewPath);
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }

//    }
//    public void Upload(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
//    {
//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            Client.UploadFile(LocalFileName, RemoteFileName, TSBSFTPFileTransferMode.ftmOverwrite);
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }

//    }

//    public void UploadStream(string URL, string UserName, string Password, string RemoteFileName, Stream LocalStream)
//    {
//        SBUtils.Unit.SetLicenseKey(SBUtils.Unit.BytesOfString("BE628EB10014B07B9CAFED34531D37B1CC807F826E9E4BB8B0968573231A42081067CAA43221184C01667B4450B0109FFCFCCF73E5E77837B4E46F031D8CAFBA1B61541A5F4BCF89962C4D5D035DF170638FA38244F78C310BFA2D49023235C24B719C550CE0817F65400A106F4D236C52087F8B25CE37C3698FBC80165317252FC12084F3DA15E82BFF7B52F7BED737F1EBD212909CBD4DB40361C2C3C57A49B1026A097B3D19D9C13CA9A576FB98A664D942726B7A705CE1285D360481D048638F9A25FA147EAF80B72716751E5920C277E88887A5F92C774AF1CF927DFE1AEAFDB79B9F43F70B96233FF3A2F116EA04F070825CFC3FB2EEAD5044C3CBEC36"));
//        // set connection parameters 
//        Client.Address = URL;
//        Client.Port = 22;
//        Client.Username = UserName;
//        Client.Password = Password;

//        KeyStorage.Clear();
//        TElSSHKey Key = new TElSSHKey();
//        Client.KeyStorage = KeyStorage;
//        Client.AuthenticationTypes = Client.AuthenticationTypes & (~SBSSHConstants.Unit.SSH_AUTH_TYPE_PUBLICKEY);

//        try
//        {
//            Client.Open();
//            Client.UploadStream(LocalStream, RemoteFileName, TSBSFTPFileTransferMode.ftmOverwrite);
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//        finally
//        {
//            Client.Close(true);
//        }

//    }

//    private void SftpClient_OnAuthenticationFailed(object Sender, int AuthenticationType)
//    {
//        //Log("Authentication type [" + AuthenticationType.ToString() + "] failed", true);
//    }

//    private void SftpClient_OnAuthenticationSuccess(object Sender)
//    {
//        //Log("Authentication succeeded", false);
//    }

//    private void SftpClient_OnCloseConnection(object Sender)
//    {
//        //Log("SFTP connection closed", false);
//    }

//    private void SftpClient_OnError(object Sender, int ErrorCode)
//    {
//        //Log("Error " + ErrorCode.ToString(), true);
//    }

//    private void SftpClient_OnKeyValidate(object Sender, SBSSHKeyStorage.TElSSHKey ServerKey, ref bool Validate)
//    {
//        // Log("Server key [" + SBUtils.Unit.DigestToStr128(ServerKey.FingerprintMD5, true) + "] received", false);
//        Validate = true;
//    }


//    //public SFTPHandler()
//    //{
//    //}

//    //public static bool Download(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
//    //{
//    //    bool perform = false;
//    //    try
//    //    {
//    //        string exe = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase) + @"\pscp.exe";
//    //        //string exe = @"c:\temp\pscp.exe";
//    //        System.Diagnostics.Process proc = new System.Diagnostics.Process();
//    //        proc.EnableRaisingEvents = false;
//    //        proc.StartInfo.FileName = exe;
//    //        proc.StartInfo.Arguments = @"-pw Meritus@1901 mps@10.10.80.22:/Usr/mapp/hello.txt c:\temp\hello2.txt";
//    //        proc.Start();

//    //        perform = true;
//    //    }
//    //    catch (Exception ex)
//    //    {
//    //        throw ex;
//    //    }

//    //    return perform;
//    //}

//    //public static bool Upload(string URL, string UserName, string Password, string RemoteFileName, string LocalFileName)
//    //{
//    //    bool perform = false;
//    //    try
//    //    {
//    //        string exe = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase) + @"\pscp.exe";
//    //        //string exe = @"c:\temp\pscp.exe";
//    //        System.Diagnostics.Process proc = new System.Diagnostics.Process();
//    //        proc.EnableRaisingEvents = false;
//    //        proc.StartInfo.FileName = exe;
//    //        proc.StartInfo.Arguments = @"-pw Meritus@1901 c:\temp\hello.txt mps@10.10.80.22:/Usr/mapp";
//    //        proc.Start();

//    //        perform = true;
//    //    }
//    //    catch (Exception ex)
//    //    {
//    //        throw ex;
//    //    }
//    //    return perform;
//    //}




//}

    