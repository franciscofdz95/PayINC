using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;
using Meritus.AppXP.Leads;
using Meritus.Logging;

namespace Meritus.AppXP.Campaigns
{
    /// <summary>
    /// this class inherits from Icampaign
    /// defines properties and methods to be defined for an App XP campaign.     
    /// </summary>
    public class Campaign : ICampaign
    {
        #region ICampaign Members

        protected int _CampaignID;

        protected string _CampaignName;

        protected DateTime _DateCreated;

        protected int _SalesPartnerID;

        protected DateTime _DateModified;

        protected string _UserCreated;

        protected string _UserModified;

        /// <summary>
        /// Unique ID of the Campaign
        /// </summary>
        public int CampaignID
        {
            get { return _CampaignID; }
            set { _CampaignID = value; }
        }

        /// <summary>
        /// name of the Campaign
        /// </summary>
        public string CampaignName
        {
            get
            {
                return _CampaignName;
            }
            set
            {
                _CampaignName = value;
            }
        }

        /// <summary>
        /// Date when the Campaign was created
        /// </summary>
        public DateTime DateCreated
        {
            get
            {
                return _DateCreated;
            }
            set
            {
                _DateCreated = value;
            }
        }

        /// <summary>
        /// Sales Partner ID
        /// </summary>
        public int SalesPartnerID
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// List of all App Templates for the Sales PartnerID of the Campaign
        /// </summary>
        public Apps.ApplicationTemplate AppTemplate
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        /// <summary>
        /// list of all applications of the Sales partnerID of the Campaign
        /// </summary>
        public IEnumerable<Apps.IApplication> Applications
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// list of all the leads fo the Sales Partner ID of the Campaign
        /// </summary>
        public IEnumerable<ILead> Leads
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// last modified date of the Campaign
        /// </summary>
        public DateTime DateModified
        {
            get
            {
                return _DateModified;
            }
            set
            {
                _DateModified = value;
            }
        }

        /// <summary>
        /// user who created the Campaign
        /// </summary>
        public string UserCreated
        {
            get
            {
                return _UserCreated;
            }
            set
            {
                _UserCreated = value;
            }
        }

        /// <summary>
        /// user who modified the Campaign last
        /// </summary>
        public string UserModified
        {
            get
            {
                return _UserModified;
            }
            set
            {
                _UserModified = value;
            }
        }
        

        public virtual void Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();

            //validate sales partner. app template must be assigned to a sales partner
            if (this._SalesPartnerID <= 0)
                errors.Add(new ValidationError(CampaignValidationError.UnassignedPartner.GetHashCode(), "Campaign must be assiged to a sales partner."));

            //app template needs a name
            if (string.IsNullOrEmpty(this._CampaignName))
                errors.Add(new ValidationError(CampaignValidationError.CampaignName.GetHashCode(), "Please name your Campaign."));

            if (this.AppTemplate == null || this.AppTemplate.ApplicationTemplateID == 0)
                errors.Add(new ValidationError(CampaignValidationError.UnassignedAppTemplate.GetHashCode(), "Please add an app template to your campaign."));

        }


        #endregion
    }
}
