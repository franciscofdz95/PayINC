using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Merchants
{
    /// <summary>
    /// merchant classification
    /// </summary>
    public enum MerchantClassification
    {
        NOT_SET = 0,

        RETAIL = 1,

        MOTO = 2,

        ECOMMERCE = 3,
    }

    public interface ITASMerchant
    {
        string AcquirerBin
        {
            get;
            set;
        }

        string AgentBank
        {
            get;
            set;
        }

        string AgentChain
        {
            get;
            set;
        }

        string MerchantNumber
        {
            get;
            set;
        }

        string StoreNumber
        {
            get;
            set;
        }

        string TerminalNumber
        {
            get;
            set;
        }

        string TID
        {
            get;
            set;
        }

        string BusinessDBAName
        {
            get;
            set;
        }

        string BusinessDBAPhone
        {
            get;
            set;
        }

        string BusinessCity
        {
            get;
            set;
        }

        string BusinessState
        {
            get;
            set;
        }

        string BusinessZip
        {
            get;
            set;
        }

        string CountryCode
        {
            get;
            set;
        }

        string SicCode
        {
            get;
            set;
        }
        string CustomerServicePhone
        {
            get;
            set;
        }
        MerchantClassification Classification
        {
            get;
            set;
        }

        string MerchantLocationNumber
        {
            get;
            set;
        }

        string MerchantKey  

        {
            get;
            set;
        }

        int ZID
        {
            get;
            set;
        }
    }
}
