using System;
using System.Collections.Generic;

namespace PaymentXP.BusinessObjects.Tsys
{
    public class MerchantAuthConfig
    {
        private readonly bool _applyAll;
        private readonly HashSet<string> _merchantIds;

        public MerchantAuthConfig(string configValue)
        {
            _applyAll = false;
            _merchantIds = null;

            if (String.IsNullOrWhiteSpace(configValue)
                || String.Equals(configValue.Trim(), "NONE", StringComparison.OrdinalIgnoreCase))
                return;

            if (String.Equals(configValue.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                _applyAll = true;
                return;
            }

            _merchantIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string id in configValue.Split(','))
            {
                if (!String.IsNullOrWhiteSpace(id))
                    _merchantIds.Add(id.Trim());
            }

            if (_merchantIds.Count == 0)
                _merchantIds = null;
        }

        public bool IsFullAuth { get { return _applyAll; } }

        public bool HasMerchants { get { return _merchantIds != null; } }

        public bool ContainsMerchant(string merchantId)
        {
            return _merchantIds != null
                && !String.IsNullOrWhiteSpace(merchantId)
                && _merchantIds.Contains(merchantId);
        }

        public bool ShouldApplyFullAuth(string merchantId)
        {
            return _applyAll || ContainsMerchant(merchantId);
        }

        public int MerchantCount { get { return _merchantIds != null ? _merchantIds.Count : 0; } }
    }
}
