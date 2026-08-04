using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using CommonUtility;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace PaymentXP.Facade
{
    public class EquipmentFacade
    {
        DataEquipment equipdao = DataAccess.DataEquipmentDao;

        public DataSet GetEquipmentItems(Hashtable prms)
        {
            return equipdao.GetEquipmentItems(prms);
        }

        public DataSet GetMerchantAppItem(Hashtable prms)
        {
            return equipdao.GetMerchantAppItem(prms);
        }

        public bool InsertEquipment(Equipment equip)
        {
            return equipdao.InsertEquipment(equip);
        }

        public bool UpdateEquipment(Equipment equip)
        {
            return equipdao.UpdateEquipment(equip);
        }

        public Equipment GetMerchantAppItem(string uid)
        {
            return equipdao.GetMerchantAppItem(uid);
        }

        public Equipment GetMerchantAppItem(string uid, TimeZones usrTimeZone)
        {
            return equipdao.GetMerchantAppItem(uid, usrTimeZone);
        }

        public List<PendingTerminal> GetMerchantAppItems(Hashtable prms)
        {
            List<PendingTerminal> merchantTerminals = new List<PendingTerminal>();
            DataTable dt = equipdao.GetMerchantAppItem(prms).Tables[0];

            foreach (DataRow dr in dt.Rows)
            {
                PendingTerminal terminal = new PendingTerminal();
                terminal.Type = dr["EquipmentType"].ToString();
                terminal.MakerName = dr["EquipmentMaker"].ToString();

                merchantTerminals.Add(terminal);
            }

            return merchantTerminals;
 
        }
    }

    
}
