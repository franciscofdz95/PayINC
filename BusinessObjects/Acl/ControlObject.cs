using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ControlObject
    {

        string m_ObjectID = string.Empty;
        string m_ID = string.Empty;
        string m_Description = string.Empty;
        //string m_ParentObjectID = string.Empty;
        string m_ItemKey = string.Empty;
        bool m_IsVisible = false;
        bool m_IsEnabled = false;
        IList<ControlObject> m_ControlObjectDetails = null;
        string m_FormUID = string.Empty;
        string m_FormID = string.Empty;
        string m_Type = string.Empty;

        public string ObjectID
        {
            get { return m_ObjectID; }
            set { m_ObjectID = value; }
        }

        public string ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        //public string ParentObjectID
        //{
        //    get { return m_ParentObjectID; }
        //    set { m_ParentObjectID = value; }
        //}

        public bool IsVisible
        {
            get { return m_IsVisible; }
            set { m_IsVisible = value; }
        }

        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }

        public string ItemKey
        {
            get { return m_ItemKey; }
            set { m_ItemKey = value; }
        }

        public IList<ControlObject> ControlObjectDetails
        {
            get { return m_ControlObjectDetails; }
            set { m_ControlObjectDetails = value; }
        }

        public string FormUID
        {
            get { return m_FormUID; }
            set { m_FormUID = value; }
        }

        public string FormID
        {
            get { return m_FormID; }
            set { m_FormID = value; }
        }

        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }
    }

}
