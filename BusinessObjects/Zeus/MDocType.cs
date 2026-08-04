using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    [Serializable]
    public class MDocType
    {

        private int _DocTypeID;

        public int DocTypeID
        {
            get { return _DocTypeID; }
            set { _DocTypeID = value; }
        }

        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _Description;

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        private int _Position;

        public int Position
        {
            get { return _Position; }
            set { _Position = value; }
        }

        private int _DocTypeGroupID;

        public int DocTypeGroupID
        {
            get { return _DocTypeGroupID; }
            set { _DocTypeGroupID = value; }
        }


        private string _MDocTypeGroupName;

        public string MDocTypeGroupName
        {
            get { return _MDocTypeGroupName; }
            set { _MDocTypeGroupName = value; }
        }

        private string _MDocTypeGroupDescription;

        public string MDocTypeGroupDescription
        {
            get { return _MDocTypeGroupDescription; }
            set { _MDocTypeGroupDescription = value; }
        }

      
    }

}
