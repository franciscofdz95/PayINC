using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Web;
using System.Collections;
using PaymentXP.DataObjects;
using System.Data;
using PaymentXP.BusinessObjects.Tickets;
using System.Reflection;

namespace PaymentXP.Facade
{
    /// <summary>
    /// A place to get common lookup values and keep a cached version for applications
    /// Use naming convention: GetCached_XYZ (e.g. GetCachedTicketDepartmentList)
    /// </summary>
    public class CachedLookupFacade
    {

        #region TICKET_CATEGORIES

        public static IList<GenericListItem> GetCachedTicketCategoryListGeneric(Hashtable prms, bool SearchForm)
        {
            IList<GenericListItem> li = new List<GenericListItem>();

            GetCachedTicketCategoryList(prms).ToList().ForEach(x => li.Add(new GenericListItem { 
                ItemValue = x.CatID.ToString(), 
                ItemText = ((SearchForm) ? x.NameWithDept : x.Name), 
                Selected = false 
            }));

            return li;
        }

        public static IList<TicketCategories> GetCachedTicketCategoryList(Hashtable prms)
        {
            IList<TicketCategories> list = null;

            string cacheKey = "GetCachedTicketCategoryList" + CommonUtility.Security.GenerateMD5ForObject(prms).ToString();

            //list = DataAccess.DataTicketDao.GetTicketCategories(prms);

            if (HttpContext.Current.Cache[cacheKey] == null)
            {

                list = DataAccess.DataTicketDao.GetTicketCategories(prms);

                HttpContext.Current.Cache.Add(
                                            cacheKey,
                                            list,
                                            null,
                                            System.Web.Caching.Cache.NoAbsoluteExpiration,
                                            new TimeSpan(12, 0, 0),
                                            System.Web.Caching.CacheItemPriority.Normal,
                                            null);
            }
            else
            {
                list = (IList<TicketCategories>)HttpContext.Current.Cache[cacheKey];
            }

            return list;
        }

        #endregion

        #region TICKET_DEPARTMENTS
        
        // this is a wrapper to convert the TicketDepartment object to a GenericListItem
        public static IList<GenericListItem> GetCachedTicketDepartmentListGeneric(Hashtable prms)
        {
            IList<GenericListItem> li = new List<GenericListItem>();

            GetCachedTicketDepartmentList(prms).ToList().ForEach(x => li.Add(new GenericListItem { 
                ItemValue = x.DepartmentID.ToString(), 
                ItemText = x.Name, 
                Selected = false 
            }));

            return li;
        }

        public static IList<TicketDepartment> GetCachedTicketDepartmentList(Hashtable prms)
        {
            IList<TicketDepartment> list = null;

            string ticket_cache_prefix = "GetCachedTicketDepartmentList";

            string cacheKey = ticket_cache_prefix + CommonUtility.Security.GenerateMD5ForObject(prms).ToString();

            //list = DataAccess.DataTicketDao.GetTicketDepartments(prms);

            if (HttpContext.Current.Cache[cacheKey] == null)
            {

                list = DataAccess.DataTicketDao.GetTicketDepartments(prms);

                HttpContext.Current.Cache.Add(
                                            cacheKey,
                                            list,
                                            null,
                                            System.Web.Caching.Cache.NoAbsoluteExpiration,
                                            new TimeSpan(12, 0, 0),
                                            System.Web.Caching.CacheItemPriority.Normal,
                                            null);
            }
            else
            {
                list = (IList<TicketDepartment>)HttpContext.Current.Cache[cacheKey];
            }

            return list;
        }


        #endregion


    }


}
