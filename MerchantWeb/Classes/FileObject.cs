using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


[Serializable]
public class FileObject
{
    private string _myDescription;

    public string MyDescription
    {
        get { return _myDescription; }
        set { _myDescription = value; }
    }

    private string _myFilename;

    public string MyFilename
    {
        get { return _myFilename; }
        set { _myFilename = value; }
    }

    private bool _myHasFile;

    public bool MyHasFile
    {
        get { return _myHasFile; }
        set { _myHasFile = value; }
    }

    private string _FileKey;

    // contains a guid to help locate the file in the session.
    public string FileKey
    {
        get { return _FileKey; }
        set { _FileKey = value; }
    }

    private bool _IsDeleted;

    public bool IsDeleted
    {
        get { return _IsDeleted; }
        set { _IsDeleted = value; }
    }

    public FileObject()
    {
        this.initialize();
    }

    private void initialize()
    {
        this._myDescription = "";
        this._myFilename = "";
        this._myHasFile = false;
        this._FileKey = "";
        this._IsDeleted = false;
    }
}
