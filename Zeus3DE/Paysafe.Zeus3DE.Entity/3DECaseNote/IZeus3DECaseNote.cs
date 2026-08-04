using System;
namespace Paysafe.Zeus3DE.Data
{
    public interface IZeus3DECaseNote
    {
        int CaseNoteID
        {
            get;
        }
        int ZID
        {
            get;
        }
       

        string Category
        {
            get;
        }
        string CaseNote
        {
            get;
        }

        string UserName
        {
            get;
        }

        DateTime DateCreated
        {
            get;
        }
        
        DateTime DateUpdated
        {
            get;
        }
    }
}
