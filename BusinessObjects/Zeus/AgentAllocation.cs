using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class AgentAllocation : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public AgentAllocation Clone()
        {
            return (AgentAllocation)this.MemberwiseClone();
        }

        public AgentAllocation AgentAllocClone = null;
        public void CloneAgentAlloc()
        {
            this.AgentAllocClone = (AgentAllocation)this.MemberwiseClone();
        }

        int m_AgentID = 0;
        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        string m_AgentDBADisplayName = string.Empty;
        public string AgentDBADisplayName
        {
            get { return m_AgentDBADisplayName; }
            set { m_AgentDBADisplayName = value; }
        }
        
        string m_RepType = string.Empty;
        public string RepType
        {
            get { return m_RepType; }
            set { m_RepType = value; }
        }
        
        int m_Allocation = 0;
        public int Allocation
        {
            get { return m_Allocation; }
            set { m_Allocation = value; }
        }

        string m_UserCreated = string.Empty;
        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        
        DateTime m_DateUpdated;
        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        string m_UserUpdated = string.Empty;
        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }
       
        // int m_SortOrder = string.Empty;
        
        int m_AllocationBBVA = 0;
        public int AllocationBBVA
        {
            get { return m_AllocationBBVA; }
            set { m_AllocationBBVA = value; }
        }
        
        int m_AllocWFCont = 0;
        public int AllocWFCont
        {
            get { return m_AllocWFCont; }
            set { m_AllocWFCont = value; }
        }
        
        int m_AllocWFSS = 0;
        public int AllocWFSS
        {
            get { return m_AllocWFSS; }
            set { m_AllocWFSS = value; }
        }

        int m_AllocBBVACont = 0;
        public int AllocBBVACont
        {
            get { return m_AllocBBVACont; }
            set { m_AllocBBVACont = value; }
        }
        
        int m_AllocBBVASS = 0;
        public int AllocBBVASS
        {
            get { return m_AllocBBVASS; }
            set { m_AllocBBVASS = value; }
        }
        
        string m_SourceName = string.Empty;
        public string SourceName
        {
            get { return m_SourceName; }
            set { m_SourceName = value; }
        }
        
        decimal m_ReservePercentage = 0;
        public decimal ReservePercentage
        {
            get { return m_ReservePercentage; }
            set { m_ReservePercentage = value; }
        }
        //DM-320
        int m_IsEnabled = 0;
        public int IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }

        int m_CFGAllocations = 0;
        public int CFGAllocations
        {
            get { return m_CFGAllocations; }
            set { m_CFGAllocations = value; }
        }

        DateTime m_DateCreated;
        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }
        //raul: DM-6094
        int m_StatusId = 0;
        public int StatusId
        {
            get { return m_StatusId; }
            set { m_StatusId = value; }
        }
    }
}
