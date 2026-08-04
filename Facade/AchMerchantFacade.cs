using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Collections;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;



namespace PaymentXP.Facade
{
    public class AchMerchantFacade
    {
        DataAchMerchant merchantdao = DataAccess.DataAchMerchantDao;

        
        public IList<GenericListItem> GetStatementPeriod(int AchID)
        {
            return merchantdao.GetStatementPeriod(AchID);
        }

        public IList<GenericListItem> GetRefcodes()
        {
            return merchantdao.GetRefcodes();
        }

        public DataSet GetStatement(int AchID, DateTime Period)
        {
            return merchantdao.GetStatement(AchID, Period);
        }
        public DataSet GetStatementCustomer(int AchID, string customerID)
        {
            return merchantdao.GetStatementCustomer(AchID, customerID);
        }

        public DataSet GetCustomerBalance(Hashtable prms)
        {
            return merchantdao.GetCustomerBalance(prms);
        }

        public SqlDataReader GetMonthlyHolidays(DateTime date)
        {
            return merchantdao.GetMonthlyHolidays(date);
        }

        //Ani: DM-6867
        public SqlDataReader GetAllHolidays()
        {
            return merchantdao.GetAllHolidays();
        }

    }
}
