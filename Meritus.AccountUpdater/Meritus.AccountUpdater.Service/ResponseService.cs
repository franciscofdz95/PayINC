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
    public class ResponseService
    {
        public ServiceConfiguration Config;
        private ILog _Log = new Log();

        public ResponseService()
        {
            this.Config = new ServiceConfiguration();
        }

        public ResponseService(ILog myLogger)
            : this()
        {
            this.Config = new ServiceConfiguration();
            this._Log = myLogger;
        }

        /// <summary>
        /// responsible for downloading files from FDR, and processing each one.
        /// </summary>
        public void DownloadResponse()
        {
            try
            {
                this._Log.Info("Downloading response files......");

                bool download_result = SFTPHandler.DownloadFiles(this.Config.MessageWayAddress,
                                this.Config.MessageWayPort,
                                this.Config.MessageLogin,
                                this.Config.MessagePassword,
                                this.Config.MessagePrivateKey,
                                this.Config.MessageWayResponseDirectory,
                                this.Config.DownloadDirectory,
                                "*.txt");

                //if the download is no complete then we'll try to download
                if (download_result)
                {
                    //we can have multiple files
                    ParseResponseFiles();
                }
                else
                {
                    //send sms notification here
                    Email.SendEmail("AU Service Response Download", "Failed to download response files.", this.Config.SMSFrom, this.Config.SMSTo);

                    //send out email notifying us that the download failed for the respone file
                    this._Log.FatalFormat("Failed to download response files.");
                }
            }
            catch (ResponseException ex)
            {
                this._Log.ErrorFormat("An AUResponseException has occurred: {0}", ex.Message);
                this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail("AU Service Response AUResponseException",
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
            catch (AUException ex)
            {
                this._Log.ErrorFormat("An AUException has occurred: {0}", ex.Message);
                this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail("AU Service Response AUException",
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("An {1} has occurred while downloading Account Updater Response files: {0}", ex.Message, ex.GetType());
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail(string.Format("AU Service Response {0}", ex.GetType()),
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }

        }

        /// <summary>
        /// responsible for downloading files from BridgePay, and processing each one.
        /// </summary>
        public void DownloadBridgePayResponse()
        {
            try
            {
                this._Log.Info("Downloading response files......");

                bool download_result = SFTPHandler.DownloadFiles(this.Config.BridgePayAddress,
                                this.Config.BridgePayPort,
                                this.Config.BridgePayLogin,
                                this.Config.BridgePayPassword,
                                this.Config.BridgePayResponseDirectory,
                                this.Config.DownloadDirectory,
                                "*.*");

                //if the download is no complete then we'll try to download
                if (download_result)
                {
                    DecryptFiles(this.Config.DownloadDirectory);
                    //we can have multiple files
                    ParseBridgePayResponseFiles();
                }
                else
                {
                    //send sms notification here
                    Email.SendEmail("AU Service Response Download", "Failed to download response files.", this.Config.SMSFrom, this.Config.SMSTo);

                    //send out email notifying us that the download failed for the respone file
                    this._Log.FatalFormat("Failed to download response files.");
                }
            }
            catch (ResponseException ex)
            {
                this._Log.ErrorFormat("An AUResponseException has occurred: {0}", ex.Message);
                this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail("AU Service Response AUResponseException",
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
            catch (AUException ex)
            {
                this._Log.ErrorFormat("An AUException has occurred: {0}", ex.Message);
                this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail("AU Service Response AUException",
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("An {1} has occurred while downloading Account Updater Response files: {0}", ex.Message, ex.GetType());
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                Email.SendEmail(string.Format("AU Service Response {0}", ex.GetType()),
                                ex.Message,
                                this.Config.SMSFrom,
                                this.Config.SMSTo);
            }

        }

        private void DecryptFiles(string downloadDirectory)
        {
            string strError = string.Empty;
            foreach (string file in Directory.GetFiles(this.Config.DownloadDirectory))
            {
                string decryptedFile = file.Replace(".gpg", "");
                PGPHandler.Decrypt(file, decryptedFile, ref strError);
                File.Delete(file);
            }
        }

        private void ParseResponseFiles()
        {
            BatchService bs = new BatchService(new BatchRepository());

            foreach (string file in Directory.GetFiles(this.Config.DownloadDirectory))
            {
                FileInfo fileInfo = new FileInfo(file);

                try
                {
                    using (StreamReader sr = new StreamReader(file))
                    {
                        this._Log.InfoFormat("Parsing response file '{0}'......", file);

                        Batch b = bs.GetResponseBatch(sr.ReadToEnd());

                        this._Log.InfoFormat("Response file '{0}' successfully parsed.", fileInfo.Name);

                        this._Log.InfoFormat("Total Account Updates in response file: {0}", b.CardAccounts.Count());
                        this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", b.BatchID, BatchStatus.ProcessingResponse);

                        bs.UpdateBatch(b.BatchID, BatchStatus.ProcessingResponse);

                        this._Log.InfoFormat("Batch [ID={0}] status updated to '{1}'.", b.BatchID, BatchStatus.ProcessingResponse);
                        this._Log.InfoFormat("Processing Batch [ID={0}] response......", b.BatchID);

                        List<UpdateError> errors = bs.ProcessBatchAU(b);

                        if (errors.Count == 0)
                        {
                            //if we have no errors reported during the batch process, then we're good
                            this._Log.InfoFormat("Batch [ID={0}] response processed.", b.BatchID);

                            this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", b.BatchID, BatchStatus.Closed);

                            bs.UpdateBatch(b.BatchID, BatchStatus.Closed);

                            this._Log.InfoFormat("Batch [ID={0}] status updated to '{1}'.", b.BatchID, BatchStatus.Closed);
                        }
                        else
                        {
                            this._Log.InfoFormat("Batch [ID={0}] response processed with errors", b.BatchID);

                            this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", b.BatchID, BatchStatus.ClosedWithErrors);

                            bs.UpdateBatch(b.BatchID, BatchStatus.ClosedWithErrors);

                            this._Log.InfoFormat("Batch [ID={0}] status updated to '{1}'.", b.BatchID, BatchStatus.ClosedWithErrors);

                            //write list of failures to test file
                            WriteUpdateFailures(errors, fileInfo);

                            //throw the exception so we can send out an email notification
                            throw new ResponseException(string.Format("Could not process file '{0}' for Batch [ID={1}].", file, b.BatchID));
                        }
                    }
                }
                catch (AUFormatException ex)
                {
                    this._Log.ErrorFormat("An AUFormatException has occurred: {0}", ex.Message);
                    this._Log.ErrorFormat("Response File: '{0}'", file);
                    this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                    this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                    Email.SendEmail("AU Service Response AUFormatException",
                                    ex.Message,
                                    this.Config.SMSFrom,
                                    this.Config.SMSTo);
                }
                finally
                {
                    //archive the file so that we do not reprocess it on the next scheduled run
                    this.ArchiveFile(fileInfo);
                }
            }
        }

        private void ParseBridgePayResponseFiles()
        {
            BatchService bs = new BatchService(new BatchRepository());

            foreach (string file in Directory.GetFiles(this.Config.DownloadDirectory))
            {

                FileInfo fileInfo = new FileInfo(file);
                
                try
                {
                    using (StreamReader sr = new StreamReader(file))
                    {
                        this._Log.InfoFormat("Parsing response file '{0}'......", file);

                        Batch b = bs.GetBridgePayResponseBatch(sr.ReadToEnd());

                        this._Log.InfoFormat("Response file '{0}' successfully parsed.", fileInfo.Name);

                        this._Log.InfoFormat("Total Account Updates in response file: {0}", b.CardAccounts.Count());
                        this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", b.BatchID, BatchStatus.ProcessingResponse);

                        bs.UpdateBatch(b.BatchID, BatchStatus.ProcessingResponse);

                        this._Log.InfoFormat("Batch [ID={0}] status updated to '{1}'.", b.BatchID, BatchStatus.ProcessingResponse);
                        this._Log.InfoFormat("Processing Batch [ID={0}] response......", b.BatchID);

                        List<UpdateError> errors = bs.ProcessBridgePayBatchAU(b);

                        if (errors.Count == 0)
                        {
                            //if we have no errors reported during the batch process, then we're good
                            this._Log.InfoFormat("Batch [ID={0}] response processed.", b.BatchID);

                            this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", b.BatchID, BatchStatus.Closed);

                            bs.UpdateBatch(b.BatchID, BatchStatus.Closed);

                            this._Log.InfoFormat("Batch [ID={0}] status updated to '{1}'.", b.BatchID, BatchStatus.Closed);
                        }
                        else
                        {
                            this._Log.InfoFormat("Batch [ID={0}] response processed with errors", b.BatchID);

                            this._Log.InfoFormat("Updating Batch [ID={0}] status to '{1}'......", b.BatchID, BatchStatus.ClosedWithErrors);

                            bs.UpdateBatch(b.BatchID, BatchStatus.ClosedWithErrors);

                            this._Log.InfoFormat("Batch [ID={0}] status updated to '{1}'.", b.BatchID, BatchStatus.ClosedWithErrors);

                            //write list of failures to test file
                            WriteUpdateFailures(errors, fileInfo);

                            //throw the exception so we can send out an email notification
                            throw new ResponseException(string.Format("Could not process file '{0}' for Batch [ID={1}].", file, b.BatchID));
                        }
                    }
                }
                catch (AUFormatException ex)
                {
                    this._Log.ErrorFormat("An AUFormatException has occurred: {0}", ex.Message);
                    this._Log.ErrorFormat("Response File: '{0}'", file);
                    this._Log.ErrorFormat("Error Code: {0}", ex.ErrorCode);
                    this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                    Email.SendEmail("AU Service Response AUFormatException",
                                    ex.Message,
                                    this.Config.SMSFrom,
                                    this.Config.SMSTo);
                }
                finally
                {
                    //archive the file so that we do not reprocess it on the next scheduled run
                    this.ArchiveFile(fileInfo);
                }
            }
        }

        private void ArchiveFile(FileInfo fileInfo)
        {
            string archiveFile = this.Config.ArchiveDirectory + "Response\\" + fileInfo.Name;

            try
            {
                //move file
                File.Move(fileInfo.FullName, archiveFile);

                SFTPHandler.RenameFile(this.Config.BridgePayAddress,
                                this.Config.BridgePayLogin,
                                this.Config.BridgePayPassword,
                                this.Config.BridgePayResponseDirectory + fileInfo.Name + ".gpg",
                                this.Config.BridgePayArchiveDirectory + fileInfo.Name + ".gpg"
                                );

                string strErrorMessage = "";

                //encrypt file
                if (CommonUtility.PGPHandler.Encrypt(archiveFile, archiveFile + ".gpg", ref strErrorMessage))
                {
                    //delete unencrypted file
                    File.Delete(archiveFile);
                }
                else
                {
                    //report encryption error
                    throw new ResponseException(string.Format("Failed to encrypt response file [{0}]: {1}", archiveFile, strErrorMessage), RespErrorCode.EncryptionError);
                }
            }
            catch (ResponseException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw new ResponseException(string.Format("Could not move file [{0}] to [{1}]. {2}", fileInfo.FullName, archiveFile, ex.Message), RespErrorCode.ArchiveError);
            }
        }

        private void WriteUpdateFailures(List<UpdateError> errors, FileInfo fileInfo)
        {
            try
            {
                if(errors == null || errors.Count == 0)
                    throw new ArgumentException("Invalid List<UpdateError> errors parameter argument, parameter must contain at least one error");

                if(fileInfo == null)
                    throw new ArgumentNullException("FileInfo fileInfo parameter cannot be null");

                //write to logs and filter out the card updates that failed so that we can reprocess
                //updates and figure out what went wrong for each account update
                using (StreamWriter writer = new StreamWriter(this.Config.ErrorDirectory + fileInfo.Name))
                {
                    this._Log.ErrorFormat("Batch [ID={0}] File: {1}", errors[0].BatchID, fileInfo.Name);

                    foreach (UpdateError error in errors)
                    {
                        this._Log.ErrorFormat("Batch Record ID [{0}] (Card - {1}/{2}, Updated Card - {3}/{4}) updated failed: {5}", error.BatchRecordID, error.CardNumber, error.CardExp, error.UpdatedCardNumber, error.UpdatedCardExp, error.ResponseExc.Message);
                        writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}{0}{7}", "\t", error.BatchID, error.BatchRecordID, error.ResponseStatus.ToString(), error.CardNumber, error.CardExp, error.UpdatedCardNumber, error.UpdatedCardExp);
                    }

                    writer.Flush();
                }
            }
            catch (Exception ex)
            {
                //log error but swallow exception
                this._Log.ErrorFormat("Failed to write update errors: {0}", ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }
    }
}
