using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects.Chargebacks;

namespace PaymentXP.DataObjects
{
    public sealed class DataCBUniversalCode : ICBUniversalReasonCode
    {
        private static IEnumerable<ICBUniversalReasonCode> _UniversalReasonCodes = null;

        internal DataCBUniversalCode()
        {
            
        }

        public int ReasonID
        {
            get;
            private set;
        }

        public UniversalCBReasonType ReasonType
        {
            get;
            private set;
        }

        public ChargebackType Type
        {
            get;
            private set;
        }

        public string Name
        {
            get;
            private set;
        }

        public string Description
        {
            get;
            private set;
        }

        public static IEnumerable<ICBUniversalReasonCode> UniversalReasonCodes
        {
            get
            {
                if (_UniversalReasonCodes == null)
                {
                    List<ICBUniversalReasonCode> codes = new List<ICBUniversalReasonCode>();

                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_SearchCBUniversalCode";
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringRawDataDBBuild()))
                    {
                        while (rdr.Read())
                        {
                            DataCBUniversalCode code = new DataCBUniversalCode()
                            {
                                ReasonID = int.Parse(rdr["ReasonID"].ToString()),
                                ReasonType = (UniversalCBReasonType)int.Parse(rdr["ReasonID"].ToString()),
                                Name = rdr["ChargebackName"].ToString(),
                                Description = rdr["ChargebackDescription"].ToString()
                            };

                            int type;
                            int.TryParse(rdr["ChargeBackType"].ToString(), out type);
                            code.Type = (ChargebackType)type;

                            codes.Add(code);
                        }

                        rdr.Close();
                    }

                    _UniversalReasonCodes = codes;
                }

                return _UniversalReasonCodes;
            }
        }

        
    }
}
