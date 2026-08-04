using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Documents.DocuSign;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Questions;
using Meritus.GroupFields;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class AppTemplateService
    {
        protected IApplicationTemplateRepository _TemplateRepository;
        protected ILogging _Log = new Log();

        protected IFeeTemplateRepository _FeeRepository = null;
        protected IEquipmentTemplateRepository _EquipmentRepository = null;
        protected IQuestionTemplateRepository _QuestionRepository = null;
        protected AppFieldRepository _AppFieldRepository = null;

        public AppTemplateService(IApplicationTemplateRepository repository)
        {
            this.InitRepositories(repository);
        }

        private void InitRepositories(IApplicationTemplateRepository repository)
        {
            this._TemplateRepository = repository;

            //instantiate default repositories, consumer can override default 
            //repositories with the setter properties
            this._FeeRepository = new FeeTemplateRepository(this._Log);
            this._EquipmentRepository = new EquipmentTemplateRepository(this._Log);
            this._QuestionRepository = new QuestionTemplateRepository(this._Log);
            this._AppFieldRepository = new AppFieldRepository(this._Log);
        }

        public AppTemplateService(IApplicationTemplateRepository repository, ILogging log)
        {
            this._Log = log;

            this.InitRepositories(repository);
        }

        public ApplicationTemplate GetAppTemplate(int templateID)
        {
            //get the application
            ApplicationTemplate appTemplate = this._TemplateRepository.GetAppTemplate(templateID);

            //load the fees
            appTemplate.Fee = this._FeeRepository.GetFeeTemplate(appTemplate.FeeTemplateID);

            //load equipment
            appTemplate.Equipment = this._EquipmentRepository.GetEquipmentTemplate(appTemplate.SalesPartnerID, appTemplate.EquipmentTemplateID);

            //load answers to questions
            appTemplate.Question = this._QuestionRepository.GetQuestionTemplate(appTemplate.SalesPartnerID, appTemplate.QuestionTemplateID);

            return appTemplate;
        }

        public Application CreateAppFromTemplate(int salesPartnerId, int appTemplateid)
        {
            ApplicationTemplate appTemplate = this.GetAppTemplate(appTemplateid);

            Application app = Application.CreateNewApp(appTemplate.BankApplication);
            app.BankApplication = appTemplate.BankApplication;
            app.AppTemplateID = appTemplate.ApplicationTemplateID;
            app.SalesPartnerID = appTemplate.SalesPartnerID;
            
            app = FillApplicationFromTemplate(app, appTemplate);
                        
            return app;
        }

        public IEnumerable<ApplicationTemplate> GetAppTemplates(int salesPartnerID)
        {
            return this._TemplateRepository.GetAppTemplates(salesPartnerID);
        }

        public void SaveAppTemplate(ApplicationTemplate template)
        {
            try
            {
                //validate app template
                template.Validate();

                //save app template
                this._TemplateRepository.SaveAppTemplate(template);
            }
            catch (AppTemplateException ex)
            {
                throw ex;
            }
        }


        private Application FillApplicationFromTemplate(Application app, ApplicationTemplate template)
        {
            //NEED TO REFACTOR THIS METHOD TO BE MORE MAINTAINABLE WHEN WE HAVE TIME
            
            //copy all the fee information
            app.Fee = new Fees.AppFee();
            app.Fee.ACHBatch = template.Fee.ACHBatch;
            app.Fee.ACHDiscount = template.Fee.ACHDiscount;
            app.Fee.ACHMonthlyMin = template.Fee.ACHMonthlyMin;
            app.Fee.ACHOverDraft = template.Fee.ACHOverDraft;
            app.Fee.ACHReturn = template.Fee.ACHReturn;
            app.Fee.ACHStatement = template.Fee.ACHStatement;
            app.Fee.ACHTrans = template.Fee.ACHTrans;
            app.Fee.Annual = template.Fee.Annual;
            app.Fee.Application = template.Fee.Application;
            app.Fee.AVSVoiceAuth = template.Fee.AVSVoiceAuth;
            app.Fee.Chargeback = template.Fee.Chargeback;
            app.Fee.DebitAuthorization = template.Fee.DebitAuthorization;
            app.Fee.DebitDiscount = template.Fee.DebitDiscount;
            app.Fee.DebitMonthly = template.Fee.DebitMonthly;
            app.Fee.DebitNetwork = template.Fee.DebitNetwork;
            app.Fee.ElectronicAVS = template.Fee.ElectronicAVS;
            app.Fee.ERRCheckCard = template.Fee.ERRCheckCard;
            app.Fee.ERRCheckCardTrans = template.Fee.ERRCheckCardTrans;
            app.Fee.ERRDiscount = template.Fee.ERRDiscount;
            app.Fee.ERRNonQual = template.Fee.ERRNonQual;
            app.Fee.ERRTrans = template.Fee.ERRTrans;
            app.Fee.GatewayMonthly = template.Fee.GatewayMonthly;
            app.Fee.GatewaySetup = template.Fee.GatewaySetup;
            app.Fee.GatewayTrans = template.Fee.GatewayTrans;
            app.Fee.IncludeACHFees = template.Fee.IncludeACHFees;
            app.Fee.InterchangeDisc = template.Fee.InterchangeDisc;
            app.Fee.InterchangeMC = template.Fee.InterchangeMC;
            app.Fee.InterchangePlus = template.Fee.InterchangePlus;
            app.Fee.InterchangeTrans = template.Fee.InterchangeTrans;
            app.Fee.InterchangeVisa = template.Fee.InterchangeVisa;
            app.Fee.MerchantClub = template.Fee.MerchantClub;
            app.Fee.MonthlyMin = template.Fee.MonthlyMin;
            app.Fee.PCI = template.Fee.PCI;
            app.Fee.Pricing = template.Fee.Pricing;
            app.Fee.RetrievalRequest = template.Fee.RetrievalRequest;
            app.Fee.ReturnItem = template.Fee.ReturnItem;
            app.Fee.Statement = template.Fee.Statement;
            app.Fee.TierCheckCard = template.Fee.TierCheckCard;
            app.Fee.TierCheckCardTrans = template.Fee.TierCheckCardTrans;
            app.Fee.TierMidQual = template.Fee.TierMidQual;
            app.Fee.TierNonQual = template.Fee.TierNonQual;
            app.Fee.TierQual = template.Fee.TierQual;
            app.Fee.TierTrans = template.Fee.TierTrans;
            app.Fee.VoiceAuth = template.Fee.VoiceAuth;
            app.Fee.VruAru = template.Fee.VruAru;
            app.Fee.WirelessMonthly = template.Fee.WirelessMonthly;
            app.Fee.WirelessSetup = template.Fee.WirelessSetup;
            app.Fee.WirelessTrans = template.Fee.WirelessTrans;

            
            //copy all the equipment   
            Dictionary<string, AppField> diGF = _AppFieldRepository.GetAppFields(eGroups.Equipment, app.BankApplication)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

            app.Equipment = new AppEquipment(diGF);
            app.Equipment.CompletionDeploymentContact.Value = template.Equipment.CompletionDeploymentContact.Value;
            app.Equipment.EquipmentBillPartyID.Value = template.Equipment.EquipmentBillPartyID.Value;
            app.Equipment.FCSEntitlementNumber.Value = template.Equipment.FCSEntitlementNumber.Value;
            app.Equipment.GatewayProviderID.Value = template.Equipment.GatewayProviderID.Value;
            app.Equipment.IsCheckReaderRequired.Value = template.Equipment.IsCheckReaderRequired.Value;
            app.Equipment.IsCheckServiceRequired.Value = template.Equipment.IsCheckServiceRequired.Value;
            app.Equipment.IsEBTTransRequired.Value = template.Equipment.IsEBTTransRequired.Value;
            app.Equipment.IsFoodStampNeeded.Value = template.Equipment.IsFoodStampNeeded.Value;
            app.Equipment.IsMerchantClubSetupRequired.Value = template.Equipment.IsMerchantClubSetupRequired.Value;
            app.Equipment.IsPetroleumTransRequired.Value = template.Equipment.IsPetroleumTransRequired.Value;
            app.Equipment.IsPinPadNeeded.Value = template.Equipment.IsPinPadNeeded.Value;
            app.Equipment.IsThereExistingVendor.Value = template.Equipment.IsThereExistingVendor.Value;
            app.Equipment.IsVoyagerAccepted.Value = template.Equipment.IsVoyagerAccepted.Value;
            app.Equipment.IsWirelessTerminalRequired.Value = template.Equipment.IsWirelessTerminalRequired.Value;
            app.Equipment.IsWrightExpressAccepted.Value = template.Equipment.IsWrightExpressAccepted.Value;
            app.Equipment.PinDebit.Value = template.Equipment.PinDebit.Value;
            app.Equipment.SerialNumber.Value = template.Equipment.SerialNumber.Value;
            app.Equipment.SimCard.Value = template.Equipment.SimCard.Value;
            app.Equipment.SoftwareVendor.Value = template.Equipment.SoftwareVendor.Value;
            app.Equipment.SpecialRequest.Value = template.Equipment.SpecialRequest.Value;
            app.Equipment.TerminalConnection.Value = template.Equipment.TerminalConnection.Value;
            app.Equipment.TerminalMode.Value = template.Equipment.TerminalMode.Value;
            app.Equipment.VendorEntitlementNumber.Value = template.Equipment.VendorEntitlementNumber.Value;
            app.Equipment.VendorName.Value = template.Equipment.VendorName.Value;
            app.Equipment.VoyagerEntitlementNumber.Value = template.Equipment.VoyagerEntitlementNumber.Value;
            app.Equipment.WEXEntitlementNumber.Value = template.Equipment.WEXEntitlementNumber.Value;
            app.Equipment.WhatTypeOfEquipment.Value = template.Equipment.WhatTypeOfEquipment.Value;
            app.Equipment.WhoWillProvideTheEquipment.Value = template.Equipment.WhoWillProvideTheEquipment.Value;

            //copy all questions
            diGF = _AppFieldRepository.GetAppFields(eGroups.QuestionSettings, app.BankApplication)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

            app.Question = new AppQuestion(diGF);
            app.Question.AdvertiseProductServices.Value = template.Question.AdvertiseProductServices.Value;
            app.Question.AMEXMID.Value = template.Question.AMEXMID.Value;
            app.Question.AmexStatement.Value = template.Question.AmexStatement.Value;
            app.Question.AverageMonthlyVolume.Value = template.Question.AverageMonthlyVolume.Value ?? "0";
            app.Question.AverageTicketPerTransaction.Value = template.Question.AverageTicketPerTransaction.Value ?? "0";
            app.Question.BuildingSize.Value = template.Question.BuildingSize.Value;
            app.Question.BusinessLocation.Value = template.Question.BusinessLocation.Value;
            app.Question.BusinessWebsite.Value = template.Question.BusinessWebsite.Value;
            app.Question.ConsumersDeposit.Value = template.Question.ConsumersDeposit.Value ?? "0";
            app.Question.ConsumersRequired.Value = template.Question.ConsumersRequired.Value;
            app.Question.DeliveryTime.Value = template.Question.DeliveryTime.Value;
            app.Question.FulfillmentHouseRequired.Value = template.Question.FulfillmentHouseRequired.Value;
            app.Question.FulfilmentHouseName.Value = template.Question.FulfilmentHouseName.Value;
            app.Question.HighestTicketAmount.Value = template.Question.HighestTicketAmount.Value ?? "0";
            app.Question.InternationalSales.Value = template.Question.InternationalSales.Value ?? "0";
            app.Question.Internet.Value = template.Question.Internet.Value ?? "0";
            app.Question.MailOrder.Value = template.Question.MailOrder.Value ?? "0";
            app.Question.ManualEntry.Value = template.Question.ManualEntry.Value ?? "0";
            app.Question.NetworkTransactions.Value = template.Question.NetworkTransactions.Value;
            app.Question.PhoneNumber.Value = template.Question.PhoneNumber.Value;
            app.Question.ProcessAMEX.Value = template.Question.ProcessAMEX.Value;
            app.Question.ProcessMethod.Value = template.Question.ProcessMethod.Value;
            app.Question.ProductServicesOwner.Value = template.Question.ProductServicesOwner.Value;
            app.Question.ProductSold.Value = template.Question.ProductSold.Value;
            app.Question.ProductsServices.Value = template.Question.ProductsServices.Value;
            app.Question.ReturnPolicy.Value = template.Question.ReturnPolicy.Value;
            app.Question.SalesMethod.Value = template.Question.SalesMethod.Value;
            app.Question.SeasonalBusiness.Value = template.Question.SeasonalBusiness.Value;
            app.Question.SeasonalMonths.Value = template.Question.SeasonalMonths.Value;
            app.Question.StoreFront.Value = template.Question.StoreFront.Value ?? "0";
            app.Question.Swiped.Value = template.Question.Swiped.Value ?? "0";
            app.Question.SystemSoftwareName.Value = template.Question.SystemSoftwareName.Value;
            app.Question.TeleOrder.Value = template.Question.TeleOrder.Value ?? "0";
            app.Question.ThirdPartySystem.Value = template.Question.ThirdPartySystem.Value;
            app.Question.ThirdPartyVendor.Value = template.Question.ThirdPartyVendor.Value;
            app.Question.VendorName.Value = template.Question.VendorName.Value;
            app.Question.Vendors.Value = template.Question.Vendors.Value;
            app.Question.WarrantyGuaranty.Value = template.Question.WarrantyGuaranty.Value;
            app.Question.Website.Value = template.Question.Website.Value;
            app.Question.Zone.Value = template.Question.Zone.Value;
            app.Question.IRSReporting.Value = template.Question.IRSReporting.Value;

            app.Question.AdvertiseProductServices.Display = template.Question.AdvertiseProductServices.Display;
            app.Question.AMEXMID.Display = template.Question.AMEXMID.Display;
            app.Question.AmexStatement.Display = template.Question.AmexStatement.Display;
            app.Question.AverageMonthlyVolume.Display = template.Question.AverageMonthlyVolume.Display;
            app.Question.AverageTicketPerTransaction.Display = template.Question.AverageTicketPerTransaction.Display;
            app.Question.BuildingSize.Display = template.Question.BuildingSize.Display;
            app.Question.BusinessLocation.Display = template.Question.BusinessLocation.Display;
            app.Question.BusinessWebsite.Display = template.Question.BusinessWebsite.Display;
            app.Question.ConsumersDeposit.Display = template.Question.ConsumersDeposit.Display;
            app.Question.ConsumersRequired.Display = template.Question.ConsumersRequired.Display;
            app.Question.DeliveryTime.Display = template.Question.DeliveryTime.Display;
            app.Question.FulfillmentHouseRequired.Display = template.Question.FulfillmentHouseRequired.Display;
            app.Question.FulfilmentHouseName.Display = template.Question.FulfilmentHouseName.Display;
            app.Question.HighestTicketAmount.Display = template.Question.HighestTicketAmount.Display;
            app.Question.InternationalSales.Display = template.Question.InternationalSales.Display;
            app.Question.Internet.Display = template.Question.Internet.Display;
            app.Question.MailOrder.Display = template.Question.MailOrder.Display;
            app.Question.ManualEntry.Display = template.Question.ManualEntry.Display;
            app.Question.NetworkTransactions.Display = template.Question.NetworkTransactions.Display;
            app.Question.PhoneNumber.Display = template.Question.PhoneNumber.Display;
            app.Question.ProcessAMEX.Display = template.Question.ProcessAMEX.Display;
            app.Question.ProcessMethod.Display = template.Question.ProcessMethod.Display;
            app.Question.ProductServicesOwner.Display = template.Question.ProductServicesOwner.Display;
            app.Question.ProductSold.Display = template.Question.ProductSold.Display;
            app.Question.ProductsServices.Display = template.Question.ProductsServices.Display;
            app.Question.ReturnPolicy.Display = template.Question.ReturnPolicy.Display;
            app.Question.SalesMethod.Display = template.Question.SalesMethod.Display;
            app.Question.SeasonalBusiness.Display = template.Question.SeasonalBusiness.Display;
            app.Question.SeasonalMonths.Display = template.Question.SeasonalMonths.Display;
            app.Question.StoreFront.Display = template.Question.StoreFront.Display;
            app.Question.Swiped.Display = template.Question.Swiped.Display;
            app.Question.SystemSoftwareName.Display = template.Question.SystemSoftwareName.Display;
            app.Question.TeleOrder.Display = template.Question.TeleOrder.Display;
            app.Question.ThirdPartySystem.Display = template.Question.ThirdPartySystem.Display;
            app.Question.ThirdPartyVendor.Display = template.Question.ThirdPartyVendor.Display;
            app.Question.VendorName.Display = template.Question.VendorName.Display;
            app.Question.Vendors.Display = template.Question.Vendors.Display;
            app.Question.WarrantyGuaranty.Display = template.Question.WarrantyGuaranty.Display;
            app.Question.Website.Display = template.Question.Website.Display;
            app.Question.Zone.Display = template.Question.Zone.Display;
            app.Question.IRSReporting.Display = template.Question.IRSReporting.Display;

            return app;

        }


    }
}
