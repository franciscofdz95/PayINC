using Paysafe.Zeus3DE.Data;
using Paysafe.Zeus3DE.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Reflection;

namespace Paysafe.Zeus3DE.ZeusUWMerchantCheckList
{

    public class ZeusUWMerchantCheckListRepository<RZeusMerchantUWNotes> : BaseRepository<RZeusMerchantUWNotes>, IZeusUWMerchantCheckListRepository<RZeusMerchantUWNotes> where RZeusMerchantUWNotes : class, IZeusUWMerchantCheckList, new()
    {
        public ZeusUWMerchantCheckListRepository(DbContext context)
            : base(context)
        {

        }

        public override void Add(RZeusMerchantUWNotes element)
        {
            base.Add(element);
            this._Context.SaveChanges();
        }

        public void GetUWMerchantCheckListByAppUID(Guid merchantAppUID, string caseNote, string category)
        {
            IEnumerable<RZeusMerchantUWNotes> zeusMerchantUWNotes = this.Get(RZeusMerchantUWNotes => RZeusMerchantUWNotes.MerchantAppUID == merchantAppUID);
            foreach (var UWnotes in zeusMerchantUWNotes)
            {
                if ((category.Equals(GetDescription(Constants.VendorName.MATCH))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_MATCH))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.Lexis_Nexis_Business_Instant_ID))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_LNBUSINESSINSTANTID))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.Lexis_Nexis_OFAC_PEP_or_Sanctions))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_LNOFACPEPSANCTIONS))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.Experian_Premier))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_EXPERIANPREMIER))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.Experian_Business_Owner))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_EXPERIANBUSINESSOWNER))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.InvestiGate_Web_Shield))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_WEBSHIELD))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.Giact))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_GIACT))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
                else if ((category.Equals(GetDescription(Constants.VendorName.MAC_Alerts))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_MACALERTS))))
                {
                    UpdateVendorSpecificNotes(caseNote, UWnotes);
                    break;
                }
            }
        }

        private void UpdateVendorSpecificNotes(string caseNote, RZeusMerchantUWNotes UWnotes)
        {
            UWnotes.Notes += Environment.NewLine + caseNote;
            UpdateUWMerchantCheckList(UWnotes);
        }


        public void UpdateUWMerchantCheckList(RZeusMerchantUWNotes element)
        {
            this._DbSet.Attach(element);
            this._Context.Entry(element).Property(X => X.Notes).IsModified = true;
            this._Context.SaveChanges();
        }

        public static string GetDescription(Constants.VendorName @enum)
        {
            if (@enum == null)
                return null;

            string description = @enum.ToString();

            try
            {
                FieldInfo fi = @enum.GetType().GetField(@enum.ToString());

                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes.Length > 0)
                    description = attributes[0].Description;
            }
            catch
            {
            }

            return description;
        }

    }
}
