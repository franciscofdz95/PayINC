using Paysafe.Zeus3DE.Core;
using Paysafe.Zeus3DE.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Paysafe.Zeus3DE.Services
{
    public class ZeusUWMerchantCheckListService : BaseRepository<ZeusMerchantCheckList>
    {
        public ZeusUWMerchantCheckListService()
        {

        }


        //public void GetUWMerchantCheckListByAppUID(Guid merchantAppUID, string caseNote, string category)
        //{
        //    IEnumerable<ZeusMerchantCheckList> zeusMerchantUWNotes = Get(X => X.MerchantAppUID == merchantAppUID);

        //    foreach (var UWnotes in zeusMerchantUWNotes)
        //    {
        //        if (Constants.GetVendorDescription(category) != Constants.VendorName.Undefined)
        //        {
        //            UWnotes.Notes += Environment.NewLine + caseNote;
        //            Update(UWnotes);
        //        }
                 
                //if ((category.Equals(GetDescription(Constants.VendorName.MATCH))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_MATCH))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.Lexis_Nexis_Business_Instant_ID))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_LNBUSINESSINSTANTID))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.Lexis_Nexis_OFAC_PEP_or_Sanctions))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_LNOFACPEPSANCTIONS))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.Experian_Premier))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_EXPERIANPREMIER))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.Experian_Business_Owner))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_EXPERIANBUSINESSOWNER))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.InvestiGate_Web_Shield))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_WEBSHIELD))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.Giact))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_GIACT))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}
                //else if ((category.Equals(GetDescription(Constants.VendorName.MAC_Alerts))) && (UWnotes.CheckListUID.Equals(Guid.Parse(Constants.UWMERCHANTCHECKLISTUID_MACALERTS))))
                //{
                //    UpdateVendorSpecificNotes(UWnotes, caseNote);
                //    break;
                //}                
        //    }

        //}


        //private void UpdateVendorSpecificNotes(ZeusMerchantCheckList UWnotes, string caseNote)
        //{
        //    UWnotes.Notes += Environment.NewLine + caseNote;
        //    Update(UWnotes);
        //}

        //public static string GetDescription(Constants.VendorName @enum)
        //{
        //    if (@enum == null)
        //        return null;

        //    string description = @enum.ToString();

        //    try
        //    {
        //        FieldInfo fi = @enum.GetType().GetField(@enum.ToString());

        //        DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

        //        if (attributes.Length > 0)
        //            description = attributes[0].Description;
        //    }
        //    catch
        //    {
        //    }
        //    return description;
        //}
    }

}
