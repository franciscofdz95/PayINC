
using PaymentXP.BusinessObjects;
using System.Collections.Generic;
using System.Linq;

namespace PaymentXP.WebControls
{
    public static class ProductRuleExtensions
    {
        public static IEnumerable<int> GetRuleIdList(this IEnumerable<ProductRule> ruleList)
        {
            return ruleList != null ? ruleList.Select(x => x.Id).Distinct() : new int[0];
        }

        public static IEnumerable<int> GetRuleDetailIdList(this IEnumerable<ProductRule> ruleList)
        {
            return ruleList != null ? ruleList.SelectMany(x => x.RuleDetails.Select(p => p.Id)).Distinct() : new int[0];
        }

        public static bool IsValid(this ProductRule[] ruleList, IEnumerable<int> RuleIds, IEnumerable<int> RuleDetailIds)
        {
            if (ruleList == null || !ruleList.Any() || RuleIds == null || !RuleIds.Any() || RuleDetailIds == null || !RuleDetailIds.Any())
            {
                return false;
            }            

            // compare RuleId against <int> RuleIds
            bool errorRulesIds = ruleList.GetRuleIdList().IsValid(RuleIds);
            
            // compare RuleDetails against <int> RuleDetailIds
            bool errorRuleDetailIds = ruleList.GetRuleDetailIdList().IsValid(RuleDetailIds);

            return errorRulesIds && errorRuleDetailIds;
        }

        public static bool IsValid(this IEnumerable<int> ruleList, IEnumerable<int> ids)
        {
            return ruleList != null && ids != null && ruleList.All(x => x == 0 || ids.Contains(x));
        }
    }
}