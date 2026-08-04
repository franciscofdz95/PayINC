using System;
namespace Paysafe.Zeus3DE.Data
{
     public interface IZeus3DECaseAction
    {
         int CaseActionID
        {
            get;
        }
        int ZID
        {
            get;
        }
        Guid StatusUID
        {
            get;
        }

        int ResponseStatusCode
        {
            get;
        }

        Boolean IsManualOverride
        {
            get;
        }
        string UserName
        {
            get;
        }

        DateTime CaseActionTimeStamp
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

    