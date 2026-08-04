using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class DataHandler
    {

        public static bool IsDate(string strDate)
        {
            DateTime dt;
            bool isDate = true;
            try
            {
                dt = DateTime.Parse(strDate);
            }
            catch
            {
                isDate = false;
            }
            return isDate;
        }

        public static string ParseMMDDYYDate(string date)
        {
            try
            {
                string month = date.Substring(0, 2);
                string day = date.Substring(2, 2);
                string year = date.Substring(4, 4);

                return month + "/" + day + "/" + year;
            }
            catch (Exception exc)
            {
                return date;
            }

        }


        public static bool IsNumeric(string strnum)
        {
            decimal num;
            bool isNumeric = true;
            try
            {
                num = decimal.Parse(strnum);
            }
            catch
            {
                isNumeric = false;
            }
            return isNumeric;
        }
    }
}
