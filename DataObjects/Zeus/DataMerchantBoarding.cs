using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataMerchantBoarding
    {

        public IList<GenericListItem> GetPricingType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectPricingType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["PricingTypeValue"].ToString();
                item.ItemValue = dr["PricingTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetParticipantType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectParticipantType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["ParticipantTypeValue"].ToString();
                item.ItemValue = dr["ParticipantTypeCode"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetSecurityProtocol(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectSecurityProtocol";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["SecurityProtocolValue"].ToString();
                item.ItemValue = dr["SecurityProtocolID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetTerminalActivationType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectTerminalActivationType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["TerminalActivationTypeValue"].ToString();
                item.ItemValue = dr["TerminalActivationTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetDepositType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectDepositType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["DepositTypeValue"].ToString();
                item.ItemValue = dr["DepositTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetAuthPOSType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectAuthPOSType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["AuthPOSTypeValue"].ToString();
                item.ItemValue = dr["AuthPOSTypeCode"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMagneticStripeType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectMagneticStripeType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["MagneticStripeTypeValue"].ToString();
                item.ItemValue = dr["MagneticStripeTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetPOSDeviceType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectPOSDeviceType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["POSDeviceTypeValue"].ToString();
                item.ItemValue = dr["POSDeviceTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetPOSCapabilityType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectPOSCapabilityType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["POSCapabilityTypeValue"].ToString();
                item.ItemValue = dr["POSCapabilityTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetDiscoverRefNo(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SelectDiscoverRefNo";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["DiscoverRefNoValue"].ToString();
                item.ItemValue = dr["DiscoverRefNoCode"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public bool InsertMerchantBoarding(int MerchantID, MerchantBoarding item)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertMerchantBoarding";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(MerchantID)));
                //cmd.Parameters.Add(new SqlParameter("@PricingTypeID", item.PricingTypeID));
                cmd.Parameters.Add(new SqlParameter("@ParticipantTypeCode", item.ParticipantTypeCode));
                cmd.Parameters.Add(new SqlParameter("@SecurityProtocolID", item.SecurityProtocolID));
                cmd.Parameters.Add(new SqlParameter("@TerminalActivationTypeID", item.TerminalActivationTypeID));
                cmd.Parameters.Add(new SqlParameter("@DuesAssessmentTypeID", item.DuesAssessmentTypeID));
                cmd.Parameters.Add(new SqlParameter("@StatementDebitPrintTypeID", item.StatementDebitPrintTypeID));
                cmd.Parameters.Add(new SqlParameter("@DepositTypeID", item.DepositTypeID));
                cmd.Parameters.Add(new SqlParameter("@AuthPOSTypeCode", item.AuthPOSTypeCode));
                cmd.Parameters.Add(new SqlParameter("@MagneticStripeTypeID", item.MagneticStripeTypeID));
                cmd.Parameters.Add(new SqlParameter("@POSDeviceTypeID", item.POSDeviceTypeID));
                cmd.Parameters.Add(new SqlParameter("@POSCapabilityTypeID", item.POSCapabilityTypeID));
                cmd.Parameters.Add(new SqlParameter("@InterchangeStatementFeeTypeID", item.InterchangeStatementFeeTypeID));
                cmd.Parameters.Add(new SqlParameter("@AccountFixedFeeTypeID", item.AccountFixedFeeTypeID));
                cmd.Parameters.Add(new SqlParameter("@DiscoverRefNoCode", item.DiscoverRefNoCode));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", item.UserUpdated));
                cmd.Parameters.Add(new SqlParameter("@MerchantTypeCode", item.MerchantTypeCode));
                cmd.Parameters.Add(new SqlParameter("@MerchantChainCode", item.MerchantChainCode));
                cmd.Parameters.Add(new SqlParameter("@AMEXPCIDTypeCode", item.AMEXPCIDTypeCode));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }


        public MerchantBoarding GetMerchantBoarding(string MerchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantBoarding";
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.Parameters.Add(new SqlParameter("@MerchantID",MerchantID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            MerchantBoarding item = new MerchantBoarding();

            while (dr.Read())
            {
                item.PricingTypeID = CommonUtility.Util.if_i(dr["PricingTypeID"], -1);
                item.ParticipantTypeCode = CommonUtility.Util.if_s(dr["ParticipantTypeCode"], "-1");
                item.SecurityProtocolID = CommonUtility.Util.if_i(dr["SecurityProtocolID"], -1);
                item.TerminalActivationTypeID = CommonUtility.Util.if_i(dr["TerminalActivationTypeID"], -1);
                item.DuesAssessmentTypeID = CommonUtility.Util.if_i(dr["DuesAssessmentTypeID"], -1);
                item.StatementDebitPrintTypeID = CommonUtility.Util.if_i(dr["StatementDebitPrintTypeID"], -1);                 item.DepositTypeID = CommonUtility.Util.if_i(dr["DepositTypeID"], -1);
                item.AuthPOSTypeCode = CommonUtility.Util.if_s(dr["AuthPOSTypeCode"],"-1");
                item.MagneticStripeTypeID = CommonUtility.Util.if_i(dr["MagneticStripeTypeID"], -1);
                item.POSDeviceTypeID = CommonUtility.Util.if_i(dr["POSDeviceTypeID"], -1);
                item.POSCapabilityTypeID = CommonUtility.Util.if_i(dr["POSCapabilityTypeID"], -1);
                item.InterchangeStatementFeeTypeID = CommonUtility.Util.if_i(dr["InterchangeStatementFeeTypeID"], -1);
                item.AccountFixedFeeTypeID = CommonUtility.Util.if_i(dr["AccountFixedFeeTypeID"], -1);
                item.DiscoverRefNoCode = CommonUtility.Util.if_s(dr["DiscoverRefNoCode"],"-1");
                item.UserUpdated = dr["UserUpdated"].ToString();
                item.MerchantTypeCode = CommonUtility.Util.if_s(dr["MerchantTypeCode"],"-1");
                item.MerchantChainCode = dr["MerchantChainCode"].ToString();
                item.AMEXPCIDTypeCode = CommonUtility.Util.if_s(dr["AMEXPCIDTypeCode"],"-1");
            }

            dr.Close();
            return item;

        }

        public IList<GenericListItem> GetMerchantType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["MerchantTypeValue"].ToString();
                item.ItemValue = dr["MerchantTypeCode"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }



        public IList<GenericListItem> GetAMEXPCIDType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAMEXPCIDType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["AMEXPCIDTypeCode"].ToString();
                item.ItemValue = dr["AMEXPCIDTypeCode"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

    }
}
