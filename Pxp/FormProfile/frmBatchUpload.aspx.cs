using CommonUtility;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class frmBatchUpload : frmBaseDataEntry
{
    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
    string errorMessage = string.Empty;
    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end

    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start
    private decimal m_TotalAmount = 0;
    private int m_TotalTransCount = 0;
    private List<int> NumberFileColumns = new List<int>()
    {
        43, //Old format
        44,// Capture Only
        48 // COF Columns
    };
    public decimal TotalAmount
    {
        get { return m_TotalAmount; }
        set { m_TotalAmount = value; }
    }
    public int TotalTransCount
    {
        get { return m_TotalTransCount; }
        set { m_TotalTransCount = value; }
    }
    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start

    private static readonly string[] AllowedExtensions =
    {
        ".ACH", ".CCB", ".NAC", ".RSP",
        ".ACH.PGP", ".CCB.PGP", ".NAC.PGP", ".RSP.PGP"
    };

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //((HyperLink)this.Master.FindControl("lnkBatchUpload")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.BU_BatchUpload);

        if (!this.IsPostBack)
        {
            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
        }
    }

    public string GetSelectedListItems(ListControl lst)
    {
        string selected = string.Empty;
        foreach (ListItem item in lst.Items)
        {
            if (item.Selected)
                selected += item.Value;
        }

        //if (selected != string.Empty)
        //    selected = selected.Substring(0, selected.Length - 1);

        return selected;
    }

    public string SetSelectedListItems(ListControl lst, string selected)
    {

        for (int i = 0; i < selected.Length; i++)
        {
            ListItem item = lst.Items.FindByValue(selected.Substring(i, 1));
            if (item != null)
                item.Selected = true;
        }


        return selected;
    }

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override void FormShow(string ID)
    {
        if (!UserSessions.CurrentMerchant.UploadBatch)
        {
            Response.Redirect("~/FormHome/frmDesktop.aspx");
            return;
        }

        //by Chandra for the story PXP-10025
        if (UserSessions.CurrentAchMerchant != null)
        {
            string statusuid = UserSessions.CurrentAchMerchant.MerchantStatusUID.ToUpper();

            if ((statusuid != Constants.QUEUESTATUS_MS_RECEIVED && statusuid != Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL && statusuid != Constants.QUEUESTATUS_MS_ACTIVE) ||
                (!UserSessions.CurrentAchMerchant.Active))
            {
                if (lstTemplates.Items.Count > 1)
                    lstTemplates.Items.RemoveAt(1);
            }
        }

        string ftphostname = ConfigurationManager.AppSettings["FtpHostname"];
        string ftpusername = ConfigurationManager.AppSettings["FtpUsername"];
        string ftppassword = ConfigurationManager.AppSettings["FtpPassword"];
        string TransCentralFtpPath = ConfigurationManager.AppSettings["TransCentralFtpPath"];

        string dir = string.Format(@"\\{0}\{1}\{2}\", ftphostname, TransCentralFtpPath, UserSessions.CurrentMerchant.ID);

        if (!Directory.Exists(dir))
        {

            //Directory.CreateDirectory(dir);
            //Directory.CreateDirectory(dir + "Complete");

            //create sftp directory
            //SFTPHandler.MakeDirectory(ftphostname, ftpusername, ftppassword, @"/Usr/" + UserSessions.CurrentMerchant.ID + @"/");
            //SFTPHandler.MakeDirectory(ftphostname, ftpusername, ftppassword, @"/Usr/" + UserSessions.CurrentMerchant.ID + @"/Complete/");

            /***************************************************************************************
             * eluxa 2013-06-28: Commented out to prevent code from erroring out in this page due
             * to folder permissions. We'll create the staging directory in CC Batch Uploader
            //string navy = @"\\mpsnavy\Transcentral\" + UserSessions.CurrentMerchant.ID + @"\";
            //if (!Directory.Exists(navy))
            //{
            //    Directory.CreateDirectory(navy);
            //    Directory.CreateDirectory(navy + @"Complete\");

            //    //pnlSetup.Visible = false;
            //    pnlSettings.Visible = true;

            //}
            ****************************************************************************************/

            //pnlSetup.Visible = true;
            //pnlSettings.Visible = false;

            //CommonUtility.Email.SendEmail("PaymentXP Batch Upload Directory Request", "Please create upload directory for ZID: " + UserSessions.CurrentMerchant.ID, "admin@merituspayment.com", "mnguyen@merituspayment.com");
            return;
        }

        //pnlSetup.Visible = false;
        pnlSettings.Visible = true;

        //string archive = ConfigurationManager.AppSettings["ArchivePath"] + UserSessions.CurrentMerchant.ID + @"\";

        //if (!Directory.Exists(archive))
        //{
        //    //create root directory
        //    Directory.CreateDirectory(archive);

        //    //create complete directory
        //    Directory.CreateDirectory(archive + @"Complete\");
        //}

        //ArrayList ar = sftp.ListDirectory(server, "mps", "Meritus@1901", @"\Usr\mapp\");

        //bool perform = sftp.FileExists(server, "mps", "Meritus@1901", @"\Usr\mapp");

        //SFTPHandler sftp = new SFTPHandler();
        //sftp.Upload(server, "mps", "Meritus@1901", @"\Usr\mapp\hello.txt", @"c:\temp\hello.txt");

        //ArrayList ar = sftp.ListDirectory(server, "mps", "Meritus@1901", dir); 

        DataTable dt = new DataTable();
        DataColumn col = null;
        col = new DataColumn("FileName");
        dt.Columns.Add(col);
        col = new DataColumn("FileDate");
        dt.Columns.Add(col);
        col = new DataColumn("FileSize");
        dt.Columns.Add(col);

        foreach (string file in Directory.EnumerateFiles(dir))
        {
            string fileName = Path.GetFileName(file);
            bool isAllowed = false;

            foreach (var ext in AllowedExtensions)
            {
                if (fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                {
                    isAllowed = true; 
                    break;
                }
            }

            if (!isAllowed)
                continue;

            FileInfo fi = new FileInfo(file);

            DataRow row = dt.NewRow();
            row["FileName"] = fi.Name;
            row["FileDate"] = fi.CreationTime.ToString("MM/dd/yyyy");
            row["FileSize"] = fi.Length;
            dt.Rows.Add(row);
        }

        grdFiles.DataSource = dt;
        grdFiles.DataBind();

        pnlFiles.Visible = grdFiles.Rows.Count > 0;
        lblNoFiles.Visible = grdFiles.Rows.Count == 0;

    }

    public override void FormClear()
    {
        //FormHandler.ClearAllControls(pnlDetails);
    }

    public override bool FormSave()
    {
        if (!this.FormDataCheck())
            return false;

        try
        {

            //this.UpdateMerchantAppTransDB();


            this.EditMode = false;
            this.ToggleButtons();

            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public override void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        //FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
        this.ToggleButtons();
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        return true;
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        FormShow(this.RecordID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        //btnCancel.Enabled = !btnCancel.Enabled;
        //btnEdit.Enabled = !btnEdit.Enabled;
        //btnSave.Enabled = !btnSave.Enabled;
        //btnReset.Enabled = !btnReset.Enabled;

        //pnlSettings.Enabled = !pnlSettings.Enabled;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;
        this.ToggleButtons();
        this.FormShow(this.RecordID);

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.FormCancel();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.FormNew();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormSave())
            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
    }

    protected void grdFiles_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:
                LinkButton lnk = (LinkButton)e.Row.FindControl("lnkFileName");
                lnk.Text = DataBinder.Eval(e.Row.DataItem, "FileName").ToString();
                lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "FileSize").ToString();
                //lnk.NavigateUrl = ConfigurationManager.AppSettings["MDoc_Output"] + @"\" + DataBinder.Eval(e.Row.DataItem, "MerchantID").ToString() + "/" + DataBinder.Eval(e.Row.DataItem, "DocName").ToString() + ".pdf";
                break;
            default:
                break;
        }
    }

    protected void grdFiles_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        LinkButton lnk = (LinkButton)e.CommandSource;


        Response.Clear();

        Response.ContentType = "text/plain";

        //string server = ConfigurationManager.AppSettings["FtpPath"];
        //string path = @"\Usr\" + UserSessions.CurrentMerchant.ID + @"\" + lnk.Text;

        //SFTPHandler sftp = new SFTPHandler();
        //byte[] arrBytes = sftp.DownloadStream(server, "mps", "Meritus@1901", path, Convert.ToInt32(lnk.CommandArgument));

        string ftppath = string.Format(@"\\{0}\{1}\{2}\{3}", ConfigurationManager.AppSettings["FtpHostname"], ConfigurationManager.AppSettings["TransCentralFtpPath"], UserSessions.CurrentMerchant.ID, lnk.Text);
        Stream oStream = File.Open(ftppath, FileMode.Open, FileAccess.Read);

        byte[] arrBytes = new byte[oStream.Length];
        oStream.Read(arrBytes, 0, arrBytes.Length);

        Response.AppendHeader("content-disposition",
        "attachment; filename=" + lnk.Text);

        Response.Write(new System.Text.ASCIIEncoding().GetString(arrBytes));
        Response.Flush();

        Response.End();

    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {

        if (FileUpload1.HasFile && UserSessions.CurrentMerchant != null)
        {
            byte[] file = (byte[])this.FileUpload1.FileBytes.Clone();

            FileInfo fi = new FileInfo(FileUpload1.PostedFile.FileName);

            switch (fi.Extension.ToUpper())
            {
                case ".ACH":

                    //by Chandra for the story PXP-10025
                    if (UserSessions.CurrentAchMerchant != null)
                    {
                        string statusuid = UserSessions.CurrentAchMerchant.MerchantStatusUID.ToUpper();

                        if (!((statusuid == Constants.QUEUESTATUS_MS_RECEIVED || statusuid == Constants.QUEUESTATUS_MS_CONDUCTED_WELCOME_CALL || statusuid == Constants.QUEUESTATUS_MS_ACTIVE) &&
                            (UserSessions.CurrentAchMerchant.Active)))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "ACH Processing is disabled for the merchant.");
                            return;
                        }
                    }

                    if (!ParseFileACH())
                    {
                        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                        if (!string.IsNullOrWhiteSpace(errorMessage))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, errorMessage);
                            errorMessage = string.Empty;
                        }
                        else if (this.TotalAmount.Equals(0))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "Batch file has invalid total amount, can not upload.");
                        }
                        else
                        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "File format is invalid (Column Count Error)");
                        }
                        fi = null;
                        return;

                    }

                    break;
                case ".CCB":
                    if (!ParseFileCCB())
                    {
                        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                        if (!string.IsNullOrWhiteSpace(errorMessage))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, errorMessage);
                            errorMessage = string.Empty;
                        }
                        else if (this.TotalAmount.Equals(0))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "Batch file has invalid total amount , can not upload.");
                        }
                        else
                        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "File format is invalid (Column Count Error)");
                        }
                        fi = null;
                        return;

                    }

                    break;

                case ".NAC":
                    if (!ParseFileNAC())
                    {
                        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                        if (!string.IsNullOrWhiteSpace(errorMessage))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, errorMessage);
                            errorMessage = string.Empty;
                        }
                        // PXP-4051 Code added for check amount validation for Nacha file by koshlendra start    
                        else if (this.TotalAmount.Equals(0))
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "Batch file has invalid total amount, can not upload.");
                        }
                        // PXP-4051 Code added for check amount validation for Nacha file by koshlendra end    

                        else
                        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end
                        {
                            FormHandler.DisplayMessage(this.ClientScript, "Parse Error");
                        }
                        fi = null;
                        return;

                    }

                    break;
                default:
                    FormHandler.DisplayMessage(this.ClientScript, "Invalid batch file extension. Please use .ACH or .CCB");
                    fi = null;
                    return;

            }

            try
            {

                using (Stream s = new MemoryStream(file))
                {
                    string ftphostname = ConfigurationManager.AppSettings["FtpHostname"];
                    string ftpusername = ConfigurationManager.AppSettings["FtpUsername"];
                    string ftppassword = ConfigurationManager.AppSettings["FtpPassword"];
                    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start

                    AchTransactionFacade achTransFacade = new AchTransactionFacade();

                    // PXP-4051 Code updated for check duplicate file with MerchantID criteria by koshlendra     
                    if (!achTransFacade.CheckforDuplicateBatchFile(fi.Name, this.TotalAmount, this.TotalTransCount, Convert.ToInt32(UserSessions.CurrentMerchant.ID)) && !achTransFacade.CheckforDuplicateFile(fi.Name, this.TotalAmount, this.TotalTransCount, Convert.ToInt32(UserSessions.CurrentMerchant.ID)))
                    {
                        if (this.TotalAmount <= 0)
                        {
                            //PXP-4051 code change for message upload and file should not be upload if total amount is 0 by Koshlendra
                            FormHandler.DisplayMessage(this.ClientScript, "Batch file has invalid total amount, can not upload.");

                        }
                        else
                        {
                            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 End  
                            string tempFilename = fi.Name.ToUpper().Replace(fi.Extension.ToUpper(), ".TMP");
                            SFTPHandler.UploadStream(ftphostname, ftpusername, ftppassword, @"/Usr/" + UserSessions.CurrentMerchant.ID + @"/" + tempFilename, s);
                            SFTPHandler.RenameFile(ftphostname, ftpusername, ftppassword, @"/Usr/" + UserSessions.CurrentMerchant.ID + @"/" + tempFilename, @"/Usr/" + UserSessions.CurrentMerchant.ID + @"/" + fi.Name);
                            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start  
                            achTransFacade.InsertBatchFileUploadDetail(fi.Name, UserSessions.CurrentMerchant.ID, fi.Extension.Replace(".", "").ToUpper(), this.TotalAmount, this.TotalTransCount, UserSessions.CurrentUser.FirstLastName);
                        }
                        // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 end
                    }
                    else if (SFTPHandler.FileExists(ftphostname, ftpusername, ftppassword, @"/Usr/" + UserSessions.CurrentMerchant.ID + @"/" + fi.Name))
                    {
                        FormHandler.DisplayMessage(this.ClientScript, "File has already been uploaded.");
                        //FormHandler.DisplayMessage(this.ClientScript, "File has already been uploaded");
                    }
                    else
                    {
                        FormHandler.DisplayMessage(this.ClientScript, "File has already been uploaded.");
                    }

                    achTransFacade = null;

                }
            }
            catch { }
            finally
            {

                file = null;
                fi = null;
            }

            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
        }
    }

    protected void lstTemplates_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (lstTemplates.SelectedItem.Value)
        {
            case "CC":
                lnkDownload.NavigateUrl = "~/Resources/Batch_CC_V2.xls";
                break;
            case "ACH":
                lnkDownload.NavigateUrl = "~/Resources/Batch_ACH.xls";
                break;
            default:
                lnkDownload.NavigateUrl = "~/Resources/Batch_CC_V2.xls";
                break;
        }
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
    }

    public bool ParseFileACH()
    {
        bool perform = false;
        string strError = string.Empty;
        string strLine = string.Empty;
        string Qualifier = string.Empty;
        try
        {

            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal trans)action By Koshlendra on 06-11-2017 start                  
            HttpPostedFile fiACH = this.FileUpload1.PostedFile;
            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal trans)action By Koshlendra on 06-11-2017 end                  

            using (StreamReader sr = new StreamReader(this.FileUpload1.FileContent))
            {

                // read first line; if a qualifier exist => remove it.
                if (string.IsNullOrEmpty(Qualifier))
                    strLine = sr.ReadLine();
                else
                    strLine = sr.ReadLine().Replace(Qualifier, string.Empty);
                // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                if (!CheckValidatescriptFileLine(strLine))
                {
                    return false;
                }
                // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end


                string[] fields = strLine.Split(new char[] { '\t' }, StringSplitOptions.None);

                switch (fields.Length)
                {
                    case 9:
                    case 45:
                        break;
                    default:
                        fields = strLine.Split(new char[] { ',' }, StringSplitOptions.None);
                        switch (fields.Length)
                        {
                            case 9:
                            case 45:
                                break;
                            default:
                                return false;
                                //break;
                        }
                        break;
                }



                // check if the file has a header; read the first line of text
                if (!DataLayer.IsNumeric(fields[1]))
                    strLine = string.IsNullOrEmpty(Qualifier) ? sr.ReadLine() : sr.ReadLine().Replace(Qualifier, string.Empty);

                // continue to read until you reach end of file
                while (strLine != null)
                {
                    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                    if (!CheckValidatescriptFileLine(strLine))
                    {
                        return false;
                    }
                    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end
                    if (!string.IsNullOrEmpty(Qualifier))
                        strLine = strLine.Replace(Qualifier, string.Empty);

                    fields = strLine.Split(new char[] { '\t' }, StringSplitOptions.None);

                    switch (fields.Length)
                    {
                        case 9:
                        case 45:
                            break;
                        default:
                            fields = strLine.Split(new char[] { ',' }, StringSplitOptions.None);
                            switch (fields.Length)
                            {
                                case 9:
                                case 45:
                                    break;
                                default:
                                    return false;
                                    //break;
                            }
                            break;
                    }
                    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal trans)action By Koshlendra on 06-11-2017 start
                    if (!string.IsNullOrWhiteSpace(strLine))
                    {
                        this.TotalTransCount++;
                    }
                    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 end
                    // read the next line
                    strLine = sr.ReadLine();

                }
                // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start
                fiACH.InputStream.Position = 0;
                this.TotalAmount = CommonUtility.Util.GetBatFileTotalAmount(fiACH);
                // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 end
                perform = this.TotalAmount.Equals(0) ? false : true;
            }


        }
        catch (Exception exc)
        {

            perform = false;
        }

        return perform;

    }

    public bool ParseFileCCB()
    {
        bool perform = false;
        string strError = string.Empty;
        string strLine = string.Empty;
        string Qualifier = string.Empty;

        try
        {
            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal trans)action By Koshlendra on 06-11-2017 start                  
            HttpPostedFile fiCC = this.FileUpload1.PostedFile;
            // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal trans)action By Koshlendra on 06-11-2017 end                  

            using (StreamReader sr = new StreamReader(this.FileUpload1.FileContent))
            {
                // read first line; if a qualifier exist => remove it.
                if (string.IsNullOrEmpty(Qualifier))
                    strLine = sr.ReadLine();
                else
                    strLine = sr.ReadLine().Replace(Qualifier, string.Empty);
                // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                if (!CheckValidatescriptFileLine(strLine))
                {
                    return false;
                }
                // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end

                string[] fields = strLine.Split(new char[] { '\t' }, StringSplitOptions.None);

                if (!NumberFileColumns.Contains(fields.Length))
                {
                    fields = strLine.Split(new char[] { ',' }, StringSplitOptions.None);

                    if (!NumberFileColumns.Contains(fields.Length))
                        return false;
                }

                // check if the file has a header; read the first line of text
                if (!DataLayer.IsNumeric(fields[1]))
                    strLine = string.IsNullOrEmpty(Qualifier) ? sr.ReadLine() : sr.ReadLine().Replace(Qualifier, string.Empty);

                // continue to read until you reach end of file
                while (strLine != null)
                {
                    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                    if (!CheckValidatescriptFileLine(strLine))
                    {
                        return false;
                    }
                    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end
                    if (!string.IsNullOrEmpty(Qualifier))
                        strLine = strLine.Replace(Qualifier, string.Empty);

                    fields = strLine.Split(new char[] { '\t' }, StringSplitOptions.None);

                    if (!NumberFileColumns.Contains(fields.Length))
                    {
                        fields = strLine.Split(new char[] { ',' }, StringSplitOptions.None);

                        if (!NumberFileColumns.Contains(fields.Length))
                            return false;
                    }
                    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start
                    if (!string.IsNullOrWhiteSpace(strLine))
                    {
                        this.TotalTransCount++;
                    }
                    // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 end
                    // read the next line
                    strLine = sr.ReadLine();
                }
                // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start
                fiCC.InputStream.Position = 0;
                this.TotalAmount = CommonUtility.Util.GetBatFileTotalAmount(fiCC);
                // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 end

                perform = this.TotalAmount.Equals(0) ? false : true;
            }
        }
        catch (Exception exc)
        {

            perform = false;
        }

        return perform;

    }

    private bool ParseFileNAC()
    {
        bool ret = false;
        using (StreamReader sr = new StreamReader(this.FileUpload1.FileContent))
        {
            try
            {
                string line = sr.ReadLine();

                while (line != null)
                {
                    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 start
                    if (!CheckValidatescriptFileLine(line))
                    {
                        return false;
                    }
                    // PXP-2920-Code added for validate script tag in file content By Koshlendra on 24-10-2017 end
                    switch (line.Substring(0, 1))
                    {
                        case "1":
                            break;

                        case "5":
                            line.Substring(4, 16).Trim();
                            line.Substring(20, 20).Trim();
                            line.Substring(40, 10).Trim();
                            line.Substring(50, 3).Trim();
                            line.Substring(53, 10).Trim();
                            line.Substring(63, 6).Trim();
                            line.Substring(69, 2);
                            line.Substring(71, 2);
                            line.Substring(73, 2);
                            line.Substring(75, 3).Trim();
                            line.Substring(78, 8).Trim();
                            Convert.ToInt32(line.Substring(87, 7));
                            break;

                        case "6":
                            line.Substring(1, 2).Trim();
                            line.Substring(3, 9).Trim();
                            line.Substring(12, 17).Trim();
                            Convert.ToDecimal(line.Substring(29, 10));
                            line.Substring(39, 15).Trim();
                            line.Substring(54, 22).Trim();
                            Convert.ToInt64(line.Substring(79, 15));
                            //PXP-4051 Code added for get total and transaction count for nacha file by Koshlendra start
                            this.TotalAmount = this.TotalAmount + Convert.ToDecimal(line.Substring(29, 10));
                            this.TotalTransCount++;
                            //PXP-4051 Code added for get total and transaction count for nacha file by Koshlendra end
                            break;

                        case "7":
                            line.Substring(0, 1).Trim();
                            line.Substring(1, 2).Trim();
                            line.Substring(3, 80).Trim();
                            Convert.ToInt32(line.Substring(83, 4));
                            Convert.ToInt32(line.Substring(87, 7));
                            break;

                        case "8":
                            break;

                    }
                    line = sr.ReadLine();
                }

                sr.Close();
                //PXP-4051modify return same as ACH and CCB file by koshlendra
                ret = this.TotalAmount.Equals(0) ? false : true;
            }
            catch (Exception exc)
            {
                CommonUtility.Logger.LogError("Parse return file failed.   Please contact system administrator. " + exc.Message);
                ret = false; ;
            }
        }

        return ret;
    }

    /// <summary>
    /// PXP-2920- code for validate script tag
    /// </summary>
    /// <returns></returns>
    private bool CheckValidatescriptFileLine(string strLine)
    {
        if (!Validation.ValidateFileLineData(strLine))
        {
            errorMessage = "File data is invalid (Malicious content error)";
            return false;
        }
        else
        {
            return true;
        }
    }

}
