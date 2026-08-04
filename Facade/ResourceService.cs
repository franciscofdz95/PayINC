using PaymentXP.DataObjects.Collection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.Facade
{
    public class ResourceService
    {
        private static CacheDictionary<string, string> _AppResources = null;
        
        //time in seconds to get a refreshed value for a given key
        private const int REFRESH_TIME = 120;

        /// <summary>
        /// contains all app resource key/values read from the ApplicationResource table
        /// 
        /// </summary>
        public static CacheDictionary<string, string> AppResources
        {
            get
            {
                if(ResourceService._AppResources == null)
                {
                    ResourceService._AppResources = ResourceService.GetResourceDictionary(0, REFRESH_TIME);
                }

                return _AppResources;
            }
        }

        /// <summary>
        /// retrieves a CacheDictionary of keys/values for a given applicaion ID
        /// </summary>
        /// <param name="applicationId">Application ID to retreive key/values for</param>
        /// <param name="resourceExpiryTime">the time in seconds since the last retrieval to refresh a given value for a key</param>
        /// <returns></returns>
        public static CacheDictionary<string, string> GetResourceDictionary(int applicationId, int resourceExpiryTime) 
        {
            //instantiate the CacheDictionary and configure it to call the stattic method DataAppResource.GetAppResourceValue
            //when a key/value needs to be refreshed after the resourceExpiryTime threshold
            CacheDictionary<string, string> resource = new CacheDictionary<string, string>(resourceExpiryTime, key => DataAppResource.GetAppResourceValue(key));

            //load entire dictionary
            DataAppResource.LoadResourceDictionary(applicationId, resource);

            return resource;
        }
    }
}
