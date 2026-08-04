
using System;

namespace Paysafe.Zeus3DE.Data
{
    public interface IDocument : IFile
    {
        int DocID
        {
            get;
        }

        int MerchantID
        {
            get;
        }

        Guid MerchantAppUID
        {
            get;
        }

        int AgentID
        {
            get;
        }

        Guid AgentUID
        {
            get;
        }

        int DocTypeID
        {
            get;
        }

        string Source
        {
            get;
        }

        int ConditionID
        {
            get;
        }

        string Description
        {
            get;
        }

        Guid PrimaryKeyUID
        {
            get;
            set;
        }

        int PrimaryKeyID
        {
            get;
            set;
        }

        int SourceID
        {
            get;
        }

        string UserCreated
        {
            get;
        }

    }
}
