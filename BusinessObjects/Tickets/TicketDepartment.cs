using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Tickets
{
    public class TicketDepartment
    {
        public string UID  { get; set; }
        public int DepartmentID { get; set; }
        public string Name { get; set; }
        public string DepartmentManager { get; set; }
        public string DepartmentManagerEmail { get; set; }
        public string ReplyToEmail { get; set; }
        public string EmailFrom { get; set; }
        public string Description { get; set; }
    }
}
