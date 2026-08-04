using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class UWFulfillment
    {
        int m_MerchantFulfillmentID;
        int m_ZID;
        decimal m_Period1Volume = 0.0M;
        decimal m_Period2Volume = 0.0M;
        decimal m_Period3Volume = 0.0M;
        decimal m_TotalPeriodVolume = 0.0M;
        int m_Period1NDXDays = 0;
        int m_Period2NDXDays = 0;
        int m_Period3NDXDays = 0;
        decimal m_RefundVolume = 0.0M;
        int m_RefundDays = 0;
        decimal m_ChargebackVolume = 0.0M;
        int m_ChargebackDays = 0;
        decimal m_RiskExposure=0.0M;

        public int MerchantFulfillmentID
        {
            set { m_MerchantFulfillmentID = value; }
            get { return m_MerchantFulfillmentID; }
        }

        public int ZID
        {
            set { m_ZID = value; }
            get { return m_ZID; }
        }

        public decimal Period1Volume
        {
            set { m_Period1Volume = value; }
            get { return m_Period1Volume; }
        }

        public decimal Period2Volume
        {
            set { m_Period2Volume = value; }
            get { return m_Period2Volume; }
        }

        public decimal Period3Volume
        {
            set { m_Period3Volume = value; }
            get { return m_Period3Volume; }
        }

        public decimal TotalPeriodVolume
        {
            set { m_TotalPeriodVolume = value; }
            get { return m_Period1Volume + m_Period2Volume + m_Period3Volume; }
        }

        public int Period1NDXDays
        {
            set { m_Period1NDXDays = value; }
            get { return m_Period1NDXDays; }
        }

        public int Period2NDXDays
        {
            set { m_Period2NDXDays = value; }
            get { return m_Period2NDXDays; }
        }

        public int Period3NDXDays
        {
            set { m_Period3NDXDays = value; }
            get { return m_Period3NDXDays; }
        }

        public decimal RefundVolume
        {
            set { m_RefundVolume = value; }
            get { return m_RefundVolume; }
        }

        public int RefundDays
        {
            set { m_RefundDays = value; }
            get { return m_RefundDays; }
        }

        public decimal ChargebackVolume
        {
            set { m_ChargebackVolume = value; }
            get { return m_ChargebackVolume; }
        }

        public int ChargebackDays
        {
            set { m_ChargebackDays = value; }
            get { return m_ChargebackDays; }
        }
        public decimal RiskExposure
        {
            set { m_RiskExposure = value; }
            get { return m_RiskExposure; }
        }
    }
}
