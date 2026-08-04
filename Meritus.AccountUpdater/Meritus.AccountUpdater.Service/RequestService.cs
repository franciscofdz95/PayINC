using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CommonUtility;
using Meritus.AccountUpdater;
using Meritus.AccountUpdater.Logging;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater.BridgePay;

namespace Meritus.AccountUpdater.Service
{
    public class RequestService
    {
        // snag: can there ever be a case where there are multiple open batches from different batchid's?

        public ServiceConfiguration Config;
        private ILog _Log = new Log();

        public RequestService()
        {
            this.Config = new ServiceConfiguration();
        }

        public RequestService(ILog myLogger)
            : this()
        {
            this.Config = new ServiceConfiguration();
            this._Log = myLogger;
        }

        /// <summary>
        /// responsible sending all open batches. 
        /// </summary>
        public void SendAURequest()
        {
            string reqPath = "";

            try
            {
                this._Log.Info("AU request process running......");

                BatchService bs = new BatchService(new BatchRepository(this._Log));

                bs.CreateBatch();

                IEnumerable<Batch> batches = bs.GetRequestBatches();

                this._Log.InfoFormat("AU batch requests to send: {0}", batches.Count());

                foreach (Batch batch in batches)
                {
                    try
                    {
                        //create batch file here and return file path 
                        reqPath = this.BuildRequestFile(batch);

                        FileInfo reqFile = new FileInfo(reqPath);

                        string remoteUploadPath = this.Config.MessageUploadDirectory + reqFile.Name;

                        this._Log.InfoFormat("Uploading AU request file '{0}' to {1}:{2} at '{3}'......", reqFile.FullName, this.Config.MessageWayAddress, this.Config.MessageWayPort, remoteUploadPath);

                        bool upload_result = SFTPHandler.Upload(this.Config.MessageWayAddress,
                                            this.Config.MessageWayPort,
                                            this.Config.MessageLogin,
                                            this.Config.MessagePassword,
                                            this.Config.MessagePrivateKey,
                                            remoteUploadPath,
                                            reqFile.FullName);

                        if (upload_result)
                        {
                            //upload successful
                            this._Log.InfoFormat("AU request file '{0}' successfully uploaded to '{1}'", reqFile.FullName, remoteUploadPath);
                            this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", batch.BatchID, BatchStatus.WaitingResponse);

                            if (bs.UpdateBatch(batch.BatchID, BatchStatus.WaitingResponse) > 0)
                            {
                                this._Log.InfoFormat("Batch [ID={0}] status successfully updated.", batch.BatchID);

                                string strErrorMessage = "";

                                //encrypt request file
                                if (CommonUtility.PGPHandler.Encrypt(reqFile.FullName, reqFile.FullName + ".gpg", ref strErrorMessage))
                                {
                                    //delete unencrypted file
                                    File.Delete(reqFile.FullName);
                                }
                                else
                                {
                                    //report encryption error
                                    throw new RequestException(string.Format("Failed to encrypt request file [{0}]: {1}", reqFile.FullName, strErrorMessage), ReqErrorCode.EncryptionFailed);
                                }
                            }
                            else
                            {
                                this._Log.FatalFormat("Failed to update Batch [ID={0}] status.", batch.BatchID);

                                Email.SendEmail("AU Service Batch Status", string.Format("Failed to update Batch [ID={0}] status to {1}", batch.BatchID, BatchStatus.WaitingResponse), this.Config.SMSFrom, this.Config.SMSTo);
                            }
                        }
                        else
                        {
                            this._Log.FatalFormat("Failed to upload Batch [ID={0}] file '{1}'.", batch.BatchID, reqFile.FullName);

                            Email.SendEmail("AU Service Request Upload", string.Format("Failed to upload Batch [ID={0}] file '{1}'.", batch.BatchID, reqFile.FullName), this.Config.SMSFrom, this.Config.SMSTo);
                        }
                        
                    }
                    catch (RequestException ex)
                    {
                        this._Log.ErrorFormat("An RequestException has occurred: {0}", ex.Message);
                        this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                        this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                        Email.SendEmail("AU Service Request RequestException",
                                        ex.Message,
                                        this.Config.SMSFrom,
                                        this.Config.SMSTo);
                    }
                    catch (AUException ex)
                    {
                        this._Log.ErrorFormat("An AUException has occurred: {0}", ex.Message);
                        this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                        this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                        Email.SendEmail("AU Service Request AUException",
                                        ex.Message,
                                        this.Config.SMSFrom,
                                        this.Config.SMSTo);
                    }
                    catch (Exception ex)
                    {
                        this._Log.ErrorFormat("An {0} has occurred: {1}", ex.GetType(), ex.Message);
                        this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                        Email.SendEmail(string.Format("AU Service Request {0}", ex.GetType()),
                                        ex.Message,
                                        this.Config.SMSFrom,
                                        this.Config.SMSTo);
                    }
                }
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("An {0} has occurred: {1}", ex.GetType(), ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail(string.Format("AU Service Request {0}", ex.GetType()),
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
        }

        /// <summary>
        /// responsible sending all open batches to BridgePay. 
        /// </summary>
        public void SendBridgePayAURequest()
        {
            string reqPath = "";
            string strErrorMessage = "";

            try
            {
                this._Log.Info("BridgePay AU request process running......");

                BridgePayBatchService bs = new BridgePayBatchService(new BatchRepository(this._Log));

                bs.CreateBatch();

                IEnumerable<Batch> batches = bs.GetRequestBatches();

                this._Log.InfoFormat("BridgePay AU batch requests to send: {0}", batches.Count());

                foreach (Batch batch in batches)
                {
                    try
                    {
                        //create batch file here and return file path 
                        reqPath = this.BuildBridgePayRequestFile(batch);

                        FileInfo reqFile = new FileInfo(reqPath);

                        string remoteUploadPath = this.Config.BridgePayUploadDirectory + reqFile.Name;

                        this._Log.InfoFormat("BridgePay Uploading AU request file '{0}' to {1}:{2} at '{3}'......", reqFile.FullName, this.Config.BridgePayLogin, this.Config.BridgePayPort, remoteUploadPath);

                        
                        //encrypt request file
                        if (CommonUtility.PGPHandler.Encrypt(reqFile.FullName, reqFile.FullName + ".gpg", Config.BridgePayPublicKey, "", ref strErrorMessage))
                        {
                            //delete unencrypted file
                            File.Delete(reqFile.FullName);
                        }
                        else
                        {
                            //report encryption error
                            throw new RequestException(string.Format("Failed to encrypt request file [{0}]: {1}", reqFile.FullName, strErrorMessage), ReqErrorCode.EncryptionFailed);
                        }

                        bool upload_result = SFTPHandler.UploadWithNoKey(this.Config.BridgePayAddress,
                                            this.Config.BridgePayLogin,
                                            this.Config.BridgePayPassword,
                                            remoteUploadPath + ".gpg",
                                            reqFile.FullName + ".gpg");

                        //bool upload_result = SFTPHandler.UploadWithNoKey(this.Config.BridgePayAddress,
                        //                   this.Config.BridgePayLogin,
                        //                   this.Config.BridgePayPassword,
                        //                   remoteUploadPath,
                        //                   reqFile.FullName);

                        if (upload_result)
                        {
                            //upload successful
                            this._Log.InfoFormat("BridgePay AU request file '{0}' successfully uploaded to '{1}'", reqFile.FullName, remoteUploadPath);
                            this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", batch.BatchID, BatchStatus.WaitingResponse);

                            if (bs.UpdateBatch(batch.BatchID, BatchStatus.WaitingResponse) > 0)
                            {
                                this._Log.InfoFormat("Batch [ID={0}] status successfully updated.", batch.BatchID);

                                //Move the file to Archive folder
                                 File.Move(reqFile.FullName + ".gpg", this.Config.ArchiveDirectory + "Request\\" + reqFile.Name + ".gpg");
                                //File.Move(reqFile.FullName, this.Config.ArchiveDirectory + "Request\\" + reqFile.Name);
                            
                            }
                            else
                            {
                                this._Log.FatalFormat("Failed to update Batch [ID={0}] status.", batch.BatchID);

                                Email.SendEmail("BridgePay AU Service Batch Status", string.Format("Failed to update Batch [ID={0}] status to {1}", batch.BatchID, BatchStatus.WaitingResponse), this.Config.SMSFrom, this.Config.SMSTo);
                            }
                        }
                        else
                        {
                            this._Log.FatalFormat("Failed to upload Batch [ID={0}] file '{1}'.", batch.BatchID, reqFile.FullName);

                            Email.SendEmail("BridgePay AU Service Request Upload", string.Format("Failed to upload Batch [ID={0}] file '{1}'.", batch.BatchID, reqFile.FullName), this.Config.SMSFrom, this.Config.SMSTo);
                        }

                    }
                    catch (RequestException ex)
                    {
                        this._Log.ErrorFormat("An RequestException has occurred: {0}", ex.Message);
                        this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                        this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                        Email.SendEmail("BridgePay AU Service Request RequestException",
                                        ex.Message,
                                        this.Config.SMSFrom,
                                        this.Config.SMSTo);
                    }
                    catch (AUException ex)
                    {
                        this._Log.ErrorFormat("An AUException has occurred: {0}", ex.Message);
                        this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                        this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                        Email.SendEmail("AU Service Request AUException",
                                        ex.Message,
                                        this.Config.SMSFrom,
                                        this.Config.SMSTo);
                    }
                    catch (Exception ex)
                    {
                        this._Log.ErrorFormat("An {0} has occurred: {1}", ex.GetType(), ex.Message);
                        this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                        Email.SendEmail(string.Format("BridgePay AU Service Request {0}", ex.GetType()),
                                        ex.Message,
                                        this.Config.SMSFrom,
                                        this.Config.SMSTo);
                    }
                }
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("An {0} has occurred: {1}", ex.GetType(), ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail(string.Format("BridgePay AU Service Request {0}", ex.GetType()),
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
        }

        /// <summary>
        /// responsible for constructing the request file to be sent.
        /// </summary>
        /// <param name="BatchID">writes the BatchID</param>
        /// <returns>returns the absolute path of where the file was built.</returns>
        private string BuildRequestFile(Batch batch)
        {
            string ret = "";

            try
            {
                if (!Directory.Exists(this.Config.RequestDirectory))
                {
                    Directory.CreateDirectory(this.Config.RequestDirectory);
                }

                string filename = string.Format("MERITUSCAU{0}_{1}.RCDMMPGU.txt", DateTime.Now.ToString("yyyyMM"), DateTime.Now.ToString("ddHHmmss"));
                string fullpath = this.Config.RequestDirectory + filename;

                this._Log.InfoFormat("Writing AU request file for AU Batch [ID={1}] to '{0}'......", fullpath, batch.BatchID);

                //set batch header record properties
                batch.AcquirerBin = this.Config.VisaAcquirerBin;
                batch.HeaderMerchantNumber = this.Config.MerchantNumber;
                batch.HeaderName = this.Config.MerchantName.ToUpper();
                batch.ICA = this.Config.MasterCardICA;
                batch.PID = this.Config.DiscoverPID;
                batch.ProcessorName = this.Config.ProcessorName.ToUpper();

                try
                {
                    using (StreamWriter sw = File.CreateText(fullpath))
                    {
                        sw.WriteLine(batch.ToRequestString());
                        sw.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw new RequestException(ex.Message, ReqErrorCode.FileWriteFail);
                }

                this._Log.InfoFormat("AU request file '{0}' created for AU Batch [ID={1}]", fullpath, batch.BatchID);

                ret = fullpath;
            }
            catch (AUFormatException ex)
            {
                this._Log.ErrorFormat("An AUFormatException has occurred: {0}", ex.Message);
                this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail("AU Service Request AUFormatException",
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
            catch (IOException ex)
            {
                this._Log.ErrorFormat("An IOException has occurred: {0}", ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new RequestException(ex.Message, ReqErrorCode.FileWriteFail);
            }

            return ret;
        }

        /// <summary>
        /// responsible for constructing the request file to be sent.
        /// </summary>
        /// <param name="BatchID">writes the BatchID</param>
        /// <returns>returns the absolute path of where the file was built.</returns>
        private string BuildBridgePayRequestFile(Batch batch)
        {
            string ret = "";
            string filename = "";
            try
            {
                if (!Directory.Exists(this.Config.RequestDirectory))
                {
                    Directory.CreateDirectory(this.Config.RequestDirectory);
                }

                if (Config.BridgePayTestMode.ToUpper().Equals("TRUE"))
                {
                    filename = string.Format(Config.BridgePayClientName + "_" + Config.BridgePayClientID + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + batch.BatchID + "_Test");
                }
                else
                {
                    filename = string.Format(Config.BridgePayClientName + "_" + Config.BridgePayClientID + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + batch.BatchID);
                }
               
                string fullpath = this.Config.RequestDirectory + filename;

                this._Log.InfoFormat("Writing AU request file for Bridgepay AU Batch [ID={1}] to '{0}'......", fullpath, batch.BatchID);

                try
                {
                    using (StreamWriter sw = File.CreateText(fullpath))
                    {
                        sw.WriteLine(batch.ToBridgePayRequestString());
                        sw.Flush();
                    }
                }
                catch (Exception ex)
                {
                    throw new RequestException(ex.Message, ReqErrorCode.FileWriteFail);
                }

                this._Log.InfoFormat("AU request file '{0}' created for BridgePay AU Batch [ID={1}]", fullpath, batch.BatchID);

                ret = fullpath;
            }
            catch (AUFormatException ex)
            {
                this._Log.ErrorFormat("An AUFormatException has occurred: {0}", ex.Message);
                this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail("AU Service Request AUFormatException",
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
            catch (IOException ex)
            {
                this._Log.ErrorFormat("An IOException has occurred: {0}", ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new RequestException(ex.Message, ReqErrorCode.FileWriteFail);
            }

            return ret;
        }
    }
}
