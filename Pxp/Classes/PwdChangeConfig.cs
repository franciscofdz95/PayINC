using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class PwdChangeConfig
{
    public bool PwdChangeDays { get; set; }
    public bool AdminUser { get; set; }
    public string AutoReviewParam { get; set; }
    public string ReviewParam { get; set; }
}
