using System;
using System.Collections.Generic;
using System.Web;
using System.Drawing;


public class Constants
{
    public static Color m_LinkNoData = Color.Black;
    // Replaced by Ali for PXP-7932 to Change the  Link Color #00C8D2
    public static Color m_LinkData = Color.FromArgb(0, 200, 210);//Color.FromArgb(21, 87, 148);

    public static string m_BatchDepositURL = @"~/web/SecureReportForms/frmBatchDepositDetail.aspx?";
    public static string m_BatchAdjusmentURL = @"~/web/SecureReportForms/frmAdjustmentDetail.aspx?";
    public static string m_ACHURL = @"~/web/SecureReportForms/frmAchDetail.aspx?";
    //Ani: DM-5984
    public const string BILLING_METHOD_COMBINED = "17D8B7FA-19FF-49CF-A232-024A22668AEB";

    public Constants()
    {
        //
        // TODO: Add constructor logic here
        //
    }

}
