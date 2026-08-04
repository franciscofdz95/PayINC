using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.DataObjects;
using System.Collections;
using PaymentXP.BusinessObjects;

namespace PaymentXP.Facade
{
    // temporary class to to export to excel
    public class WSCompXL
    {
        public string Status { get; set; }
        public string Description { get; set; }
        public string Comments { get; set; }

        public decimal PointsPossible { get; set; }
        public decimal PointsMissed { get; set; }
        public decimal PointsEarned { get; set; }

        public bool IsPink { get; set; }

        public WSCompXL(string pDescription, string pStatus, decimal pPointsPossible, decimal pPointsMissed, decimal pPointsEarned, string pComments, bool pIsPink)
        {

            this.Description = pDescription;
            this.Status = pStatus;
            this.PointsPossible = pPointsPossible;
            this.PointsMissed = pPointsMissed;
            this.PointsEarned = pPointsEarned;
            this.Comments = pComments;
            this.IsPink = pIsPink;

        }

        public override string ToString()
        {
            return string.Format("{0}, {1}, {2:f2}, {3:f2}, {4:f2}, {5}, {6}", this.Description, this.Status, this.PointsPossible, this.PointsMissed, this.PointsEarned, this.Comments, this.IsPink.ToString());
        }
    }

    public class WSComplianceFacade
    {


        // don't show these questions.
        public static List<int> liHide = new List<int>() { 6, 24, 25, 28, 46, 48, 26, 27, 29, 47 };

        public const int question_how_long_is_the_trial_period = 27;
        public const int question_website_must_be_active = 6;
        public const int question_is_ecommerce = 48;

        public const int question_is_ecommerce_sortorder = 57;

        public const int question_trial_within = 51;

        public const int question_offer_trial = 26;
        public const int question_offer_trial_sortorder = 260;

        public const int question_comments = 52;


        /// <summary>
        /// Given a MerchantID, how many pending website reviews does he have?
        /// </summary>
        /// <param name="MerchantID"></param>
        /// <returns></returns>
        public static int GetPendingReviewCount(int MerchantID)
        {
            Hashtable prms = new Hashtable();

            prms.Add("@PageSize", 999);
            prms.Add("@CurrentPage", 1);
            prms.Add("@SortOrder", "DateCreated");
            prms.Add("@SortDirection", 0);
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@StatusUID", Constants.COMPLIANCE_TBD);

            return DataWSCompliance.SearchWSCompliancePagingCount(prms);
        }

        /// <summary>
        /// does this ticket have a corresponding WSCompliance Record? if so, returns WSComplianceID
        /// </summary>
        /// <param name="ticket_id"></param>
        /// <returns></returns>
        public static int TicketHasWSCompliance(int ticket_id)
        {
            int ret = 0;
            Hashtable ht = new Hashtable();
            ht.Add("@TicketID", CommonUtility.Util.if_i(ticket_id, 0));

            WSCompliance obj = DataWSCompliance.SelectWSCompliance(ht);

            if (obj != null && obj.ID > 0)
            {
                ret = obj.ID;
            }

            return ret;
        }


        /// <summary>
        /// Gets all questions in sorted, nested, order.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static List<WSComplianceItem> GetItemsNested(WSCompliance obj)
        {
            List<WSComplianceItem> li = new List<WSComplianceItem>();

            foreach (KeyValuePair<int, WSComplianceItem> kvp in obj.diComplianceItem)
            {
                if (kvp.Value.diComplianceItem.Count > 0)
                {
                    kvp.Value.CssClass = string.Format("wc_{0}_parent", kvp.Value.WSComplianceAssocID.ToString());

                    li.Add(kvp.Value);

                    foreach (KeyValuePair<int, WSComplianceItem> innerKVP in kvp.Value.diComplianceItem)
                    {
                        innerKVP.Value.CssClass = string.Format("wc_{0}_parent_child", kvp.Value.WSComplianceAssocID.ToString());
                        li.Add(innerKVP.Value);
                    }
                }
                else
                {
                    li.Add(kvp.Value);
                }
            }

            return li;
        }


        public static List<WSComplianceItem> GetNonCompliantItems(WSCompliance obj)
        {
            List<WSComplianceItem> li = new List<WSComplianceItem>();

            if (obj != null && obj.diComplianceItem != null)
            {
                foreach (KeyValuePair<int, WSComplianceItem> kvp in obj.diComplianceItem)
                {

                    if (kvp.Value.WSComplianceItemAnswerUID.ToUpper() == Constants.COMPLIANCE_ANSWER_NONCOMPLIANT)
                    {
                        li.Add(kvp.Value);
                    }

                    if (kvp.Value.diComplianceItem != null && kvp.Value.diComplianceItem.Count > 0)
                    {
                        foreach (KeyValuePair<int, WSComplianceItem> innerKVP in kvp.Value.diComplianceItem)
                        {
                            if (innerKVP.Value.WSComplianceItemAnswerUID.ToUpper() == Constants.COMPLIANCE_ANSWER_NONCOMPLIANT)
                            {
                                li.Add(innerKVP.Value);
                            }
                        }
                    }

                }
            }

            if (li.Count == 0)
            {
                return null;
            }
            else
            {
                return li;
            }
        }

        public static List<WSCompXL> GetWSCompXL(WSCompliance obj, List<int> liHide)
        {
            List<WSCompXL> li = new List<WSCompXL>();

            bool IsPink = false;

            decimal points_possible = 0;
            decimal points_missed = 0;
            decimal points_earned = 0;

            foreach (KeyValuePair<int, WSComplianceItem> kvp in obj.diComplianceItem)
            {
                points_possible = 0;
                points_missed = 0;
                points_earned = 0;


                if (!liHide.Contains(kvp.Value.WSComplianceItemID))
                {

                    if (WSComplianceFacade.question_offer_trial == kvp.Value.ParentQuestionID && kvp.Value.ParentAnswerUID == Constants.COMPLIANCE_ANSWER_NO)
                    {
                        continue;
                    }


                    if (!WSComplianceFacade.IsAnswerNA(kvp.Value.WSComplianceItemAnswerUID))
                    {
                        points_possible = kvp.Value.MaxPoints;
                        points_earned = WSComplianceFacade.GetPointsEarned(kvp.Value.WSComplianceItemAnswerUID, kvp.Value.MaxPoints);
                        points_missed = points_possible - points_earned;
                    }


                    IsPink = ((kvp.Value.WSComplianceWeightID == eWSComplianceWeight.Medium || kvp.Value.WSComplianceWeightID == eWSComplianceWeight.High)
                        && WSComplianceFacade.IsLowScoreAnswer(kvp.Value.WSComplianceItemAnswerUID)) ? true : false;


                    li.Add(new WSCompXL(kvp.Value.ComplianceDescription, kvp.Value.WSComplianceItemAnswer, points_possible, points_missed, points_earned, kvp.Value.Comment, IsPink));
                }

                if (kvp.Value.diComplianceItem.Count > 0)
                {
                    foreach (KeyValuePair<int, WSComplianceItem> innerKVP in kvp.Value.diComplianceItem)
                    {
                        points_possible = 0;
                        points_missed = 0;
                        points_earned = 0;

                        if (WSComplianceFacade.question_offer_trial == innerKVP.Value.ParentQuestionID && innerKVP.Value.ParentAnswerUID == Constants.COMPLIANCE_ANSWER_NO)
                        {
                            continue;
                        }

                        if (!liHide.Contains(innerKVP.Value.WSComplianceItemID))
                        {
                            if (!WSComplianceFacade.IsAnswerNA(innerKVP.Value.WSComplianceItemAnswerUID))
                            {
                                points_possible = innerKVP.Value.MaxPoints;
                                points_earned = WSComplianceFacade.GetPointsEarned(innerKVP.Value.WSComplianceItemAnswerUID, innerKVP.Value.MaxPoints);
                                points_missed = points_possible - points_earned;
                            }

                            IsPink = ((innerKVP.Value.WSComplianceWeightID == eWSComplianceWeight.Medium || innerKVP.Value.WSComplianceWeightID == eWSComplianceWeight.High)
                                && WSComplianceFacade.IsLowScoreAnswer(innerKVP.Value.WSComplianceItemAnswerUID)) ? true : false;

                            li.Add(new WSCompXL(innerKVP.Value.ComplianceDescription, innerKVP.Value.WSComplianceItemAnswer, points_possible, points_missed, points_earned, innerKVP.Value.Comment, IsPink));
                        }
                    }
                }
            }

            return li;
        }

        public static bool IsAnswerNA(string WSComplianceAnswerUID)
        {
            bool is_na = false;
            switch (WSComplianceAnswerUID.ToUpper())
            {
                case Constants.COMPLIANCE_ANSWER_NA:
                case Constants.COMPLIANCE_ANSWER_ACCEPT_NA:
                case Constants.COMPLIANCE_ANSWER_PNP_NA:
                    is_na = true;
                    break;
            }

            return is_na;

        }

        public static bool IsLowScoreAnswer(string WSComplianceAnswerUID)
        {
            bool is_low = false;

            switch (WSComplianceAnswerUID.ToUpper())
            {
                case Constants.COMPLIANCE_ANSWER_ACCEPT_UNACCEPTABLE:
                case Constants.COMPLIANCE_ANSWER_PNP_NOPASS:
                    is_low = true;
                    break;
            }

            return is_low;

        }

        public static decimal GetPointsEarned(string answer_uid, int max_points)
        {
            decimal earned = 0;

            switch (answer_uid.ToUpper())
            {
                case Constants.COMPLIANCE_ANSWER_PNP_PASS:
                case Constants.COMPLIANCE_ANSWER_ACCEPT_ACCEPTABLE:
                    earned = max_points;
                    break;

                case Constants.COMPLIANCE_ANSWER_ACCEPT_NEEDSWORK:
                    earned = Convert.ToDecimal(max_points) / 2m;
                    break;

                default:
                    earned = 0m;
                    break;
            }

            return earned;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objComp"></param>
        /// <param name="objMA"></param>
        /// <param name="WebsiteUrl">set to null if you don't want to override it</param>
        /// <returns></returns>
        public static string GetPreviewText(WSCompliance objComp, MerchantApp objMA)
        {
            string myOutput = "";

            Dictionary<string, string> di = new Dictionary<string, string>()
            {
                {"contactname", objMA.GetPrimaryContact().GetFullName()},
                {"businessdbaname", objMA.BusinessDBAName},
                {"reviewdate", objComp.DateCompletedBy.ToShortDateString()},
                {"websiteurl", "<a href='"+objMA.BusinessWebsite+"'>"+objMA.BusinessWebsite+"</a>"},
                {"lipink", ""},
                {"ratingpercent", string.Format("{0:f0}%", (objComp.PointsEarned / objComp.PointsPossible) * 100)},
                {"billingdate", GetNextBillingDate(DateTime.Now).ToShortDateString() },
                {"ticketid", objComp.TicketID.ToString()},
                {"CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]}
            };

            List<WSCompXL> li = WSComplianceFacade.GetWSCompXL(objComp, liHide);

            StringBuilder sb = new StringBuilder();

            if (li != null && li.Count > 0)
            {
                foreach (WSCompXL item in li)
                {
                    if (item.IsPink)
                    {
                        string comment = "";

                        if (!string.IsNullOrWhiteSpace(item.Comments))
                        {
                            comment = string.Format("<ul><li>{0}</li></ul>", item.Comments.Trim());
                        }

                        sb.AppendFormat("<li>{0} {1}</li>", item.Description, comment);
                    }
                }
            }

            di["lipink"] = sb.ToString();


            MPSEmailTemplate mpsET = null;

            if (objComp.RiskIndex == 3)
            {
                mpsET = DataMPSEmailTemplate.Instance.GetTemplate("WebsiteComplianceBillingLevel3");
            }
            if (objComp.RiskIndex == 4)
            {
                mpsET = DataMPSEmailTemplate.Instance.GetTemplate("WebsiteComplianceBillingLevel4");
            }

            if (mpsET != null)
            {
                CommonUtility.Template objT = new CommonUtility.Template();
                objT.getTemplateAndFill_FromString(mpsET.Content, di, ref myOutput);
            }

            return myOutput;
        }

        /// <summary>
        /// get next month's last day, which doesn't land on a weekend.
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private static DateTime GetNextBillingDate(DateTime dt)
        {
            // move to the next month.
            dt = dt.AddMonths(1);

            // set to the beginning of the month.
            DateTime dtNew = new DateTime( dt.Year, dt.Month, 1);

            // add 1 more month.
            dtNew = dtNew.AddMonths(1);

            // move to the last day of that month.
            dtNew = dtNew.AddDays(-1);

            // move to the first non-weekend
            for (int i = 0; i < 7; i++)
            {
                if (dtNew.DayOfWeek == DayOfWeek.Saturday || dtNew.DayOfWeek == DayOfWeek.Sunday)
                {
                    dtNew = dtNew.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            return dtNew;
        }
    }
}
