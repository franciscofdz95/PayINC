using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Meritus.Common;
using Meritus.GroupFields;
using Meritus.Logging;
using Meritus.Owners;
using Meritus.AppXP.Apps;
using Meritus.AppXP.Campaigns;
using Meritus.AppXP.Documents;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Questions;
using Meritus.AppXP.Security;
using Meritus.AppXP.Tests.Repository;

namespace Meritus.AppXP.Tests
{
    [TestClass]
    public class eluxa
    {
        private EquipmentRepository _EquipmentRepository = new EquipmentRepository();
        private QuestionRepository _QuestionRepository = new QuestionRepository();

        /// <summary>
        /// base credit card application
        /// </summary>
        private CreditCardApplication _CCApp = null;

        /// <summary>
        /// wells fargo application
        /// </summary>
        private WellsFargoApplication _WellsApp = null;

        /// <summary>
        /// wood forest app
        /// </summary>
        private WoodForestApplication _WFApp = null;

        /// <summary>
        /// wood forest property mgmt app
        /// </summary>
        private WoodForestPropMgmtApplication _WFPopertyMgmt = null;


        [TestInitialize()]
        public void TestSetup()
        {
            this._CCApp = new CreditCardApplication()
            {
                
            };

            //set blank question
            this._CCApp.Question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WoodForestExpress);
            
            //set blank question
            this._CCApp.Equipment = this._EquipmentRepository.GetBankEquipment(BankApplication.WoodForestExpress);

            //set mode to merchant so validation will occur
            this._CCApp.Mode = ApplicationMode.IsMerchant;

            //add blank owners
            this._CCApp.AddOwner(new AppOwner());
            this._CCApp.AddOwner(new AppOwner());


            this._WellsApp = new WellsFargoApplication()
            {

            };

            //set blank question
            this._WellsApp.Question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //set blank question
            this._WellsApp.Equipment = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //set mode to merchant so validation will occur
            this._WellsApp.Mode = ApplicationMode.IsMerchant;

            //add blank owners
            this._WellsApp.AddOwner(new AppOwner());
            this._WellsApp.AddOwner(new AppOwner());




            this._WFApp = new WoodForestApplication()
            {

            };

            //set blank question
            this._WFApp.Question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WoodForest);

            //set blank question
            this._WFApp.Equipment = this._EquipmentRepository.GetBankEquipment(BankApplication.WoodForest);

            //set mode to merchant so validation will occur
            this._WFApp.Mode = ApplicationMode.IsMerchant;

            //add blank owners
            this._WFApp.AddOwner(new AppOwner());
            this._WFApp.AddOwner(new AppOwner());

            this._WFPopertyMgmt = new WoodForestPropMgmtApplication()
            {

            };

            //set blank question
            this._WFPopertyMgmt.Question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WoodForestPropertyManagement);

            //set blank question
            this._WFPopertyMgmt.Equipment = this._EquipmentRepository.GetBankEquipment(BankApplication.WoodForestPropertyManagement);

            //set mode to merchant so validation will occur
            this._WFPopertyMgmt.Mode = ApplicationMode.IsMerchant;

            //add blank owners
            this._WFPopertyMgmt.AddOwner(new AppOwner());
            this._WFPopertyMgmt.AddOwner(new AppOwner());
        }

        /// <summary>
        /// checks to see if check services group field in the equipment questionnaire 
        /// has two nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC88_CheckServices()
        {
            //get the equipment questions
            Equipment.Equipment equip = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //the check service has the nested question "is there an existing vendor?" as it child and the
            //answer for check service must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes")
            //for the nested question to be appear
            if (equip.IsThereExistingVendor.ParentGroupFieldID != equip.IsCheckServiceRequired.GroupFieldID
                || !(equip.IsThereExistingVendor.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-88 Failed: IsThereExistingVendor should be nested with 'Yes' answer for IsCheckServiceRequired");
            }

            //the check service has the nested question "is a check reader required?" as it child and the
            //answer for check service must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes")
            //for the nested question to be appear
            if (equip.IsCheckReaderRequired.ParentGroupFieldID != equip.IsCheckServiceRequired.GroupFieldID
                || !(equip.IsCheckReaderRequired.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-88 Failed: IsCheckReaderRequired should be nested with 'Yes' answer for IsCheckServiceRequired");
            }

            Assert.IsTrue(true, "TC-88: IsCheckServiceRequired nested questions validation passed.");

        }


        /// <summary>
        /// checks to see if existing vendor group field in the equipment questionnaire 
        /// has two nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC90_ExistingVendor()
        {
            //get the equipment questions
            Equipment.Equipment equip = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //"is there an existing vendor?" has the nested question "what is the name of the vendor?" as it's child
            //and the answer for existing vendor must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes")
            //for the nested question to be appear
            if (equip.VendorName.ParentGroupFieldID != equip.IsThereExistingVendor.GroupFieldID
                || !(equip.VendorName.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-90 Failed: VendorName should be nested with 'Yes' answer for IsThereExistingVendor");
            }

            //"is there an existing vendor?" has the nested question "What are the existing entitlement numbers?" 
            //as it's child and the answer for existing vendor must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes")
            //for the nested question to be appear
            if (equip.VendorEntitlementNumber.ParentGroupFieldID != equip.IsThereExistingVendor.GroupFieldID
                || !(equip.VendorEntitlementNumber.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-90 Failed: VendorEntitlementNumber should be nested with 'Yes' answer for IsThereExistingVendor");
            }

            Assert.IsTrue(true, "TC-90: IsThereExistingVendor nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if Petroleum/Fuel/Fleet processing group field in the equipment questionnaire 
        /// has two nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC92_PetroleumProcessing()
        {
            //get the equipment questions
            Equipment.Equipment equip = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //"Will Petroleum/Fuel/Fleet card processing be required?" has the nested question  
            //"Is Wright Express currently accepted?" as it's child and the answer for petroleum 
            //must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes") for the nested 
            //question to be appear
            if (equip.IsWrightExpressAccepted.ParentGroupFieldID != equip.IsPetroleumTransRequired.GroupFieldID
                || !(equip.IsWrightExpressAccepted.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-92 Failed: IsWrightExpressAccepted should be nested with 'Yes' answer for IsPetroleumTransRequired");
            }

            //"Will Petroleum/Fuel/Fleet card processing be required?" has the nested question 
            //"Is Voyager currently accepted?" as it's child and the answer for petroleum 
            //must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes") for the nested 
            //question to be appear
            if (equip.IsVoyagerAccepted.ParentGroupFieldID != equip.IsPetroleumTransRequired.GroupFieldID
                || !(equip.IsVoyagerAccepted.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-92 Failed: IsVoyagerAccepted should be nested with 'Yes' answer for IsPetroleumTransRequired");
            }

            Assert.IsTrue(true, "TC-92: IsPetroleumTransRequired nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if Wright Express group field in the equipment questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC93_WrightExpress()
        {
            //get the equipment questions
            Equipment.Equipment equip = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //"Is Wright Express currently accepted?" has the nested question "What is the existing 
            //WEX entitlement number?" as it's child and the answer for Wright Express 
            //must be "yes" (we assume ParentGroupFieldAnswerID = 1 is "yes") for the nested 
            //question to be appear
            if (equip.WEXEntitlementNumber.ParentGroupFieldID != equip.IsWrightExpressAccepted.GroupFieldID
                || !(equip.WEXEntitlementNumber.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-93 Failed: WEXEntitlementNumber should be nested with 'Yes' answer for IsWrightExpressAccepted");
            }


            Assert.IsTrue(true, "TC-93: IsWrightExpressAccepted nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if Voyager Accepted group field in the equipment questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC94_VoyagerAccepted()
        {
            //get the equipment questions
            Equipment.Equipment equip = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //"Is Voyager currently accepted?" has the nested question "What is the existing Voyager 
            //entitlement number?" as it's child and the answer for Voyager Accepted must be "yes" 
            //(we assume ParentGroupFieldAnswerID = 1 is "yes") for the nested question to be appear
            if (equip.VoyagerEntitlementNumber.ParentGroupFieldID != equip.IsVoyagerAccepted.GroupFieldID
                || !(equip.VoyagerEntitlementNumber.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-94 Failed: VoyagerEntitlementNumber should be nested with 'Yes' answer for IsVoyagerAccepted");
            }


            Assert.IsTrue(true, "TC-94: IsVoyagerAccepted nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if EBT Processing group field in the equipment questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC95_EBTProcessing()
        {
            //get the equipment questions
            Equipment.Equipment equip = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsMeritus);

            //"Is EBT transaction processing required?" has the nested question "What services are needed?" 
            //as it's child and the answer for EBT Processing must be "yes" (we assume ParentGroupFieldAnswerID = 1 
            //is "yes") for the nested question to be appear
            if (equip.IsFoodStampNeeded.ParentGroupFieldID != equip.IsEBTTransRequired.GroupFieldID
                || !(equip.IsFoodStampNeeded.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-95 Failed: IsFoodStampNeeded should be nested with 'Yes' answer for IsEBTTransRequired");
            }

            //"Is EBT transaction processing required?" has the nested question "What is the existing FCS# entitlement number?" 
            //as it's child and the answer for EBT Processing must be "yes" (we assume ParentGroupFieldAnswerID = 1 
            //is "yes") for the nested question to be appear
            if (equip.FCSEntitlementNumber.ParentGroupFieldID != equip.IsEBTTransRequired.GroupFieldID
                || !(equip.FCSEntitlementNumber.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-95 Failed: FCSEntitlementNumber should be nested with 'Yes' answer for IsEBTTransRequired");
            }

            Assert.IsTrue(true, "TC-95: IsEBTTransRequired nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if AMEX Processing group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC102_AMEXProcessing()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Are you interested in Processing American Express?" has the nested question "Do you currently 
            //receive a separate Amex Statement?" as it's child and the answer for AMEX Processing must be 
            //"Yes, I am currently processing Amex Today" (we assume ParentGroupFieldAnswerID = 1) for the 
            //nested question to be appear
            if (question.AmexStatement.ParentGroupFieldID != question.ProcessAMEX.GroupFieldID
                || !(question.AmexStatement.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-102 Failed: AmexStatement should be nested with 'Yes, I am currently processing Amex Today' answer for ProcessAMEX");
            }



            Assert.IsTrue(true, "TC-102: ProcessAMEX nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if AMEX Statement group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC103_AMEXStatement()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Do you currently receive a separate Amex Statement?" has the nested question "What is your 
            //current American Express Account Number?" as it's child and the answer for AMEX Statement 
            //must be "Yes" (we assume ParentGroupFieldAnswerID = 1) for the nested question to be appear
            if (question.AMEXMID.ParentGroupFieldID != question.AmexStatement.GroupFieldID
                || !(question.AMEXMID.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-103 Failed: AMEXMID should be nested with 'Yes' answer for AmexStatement");
            }



            Assert.IsTrue(true, "TC-103: AmexStatement nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if Website Business group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC104_BusinessWebsite()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Do you have a website for this business?" has the nested question "What is the website address?"
            //as it's child and the answer for Business Website must be "Yes" (we assume ParentGroupFieldAnswerID = 1) 
            //for the nested question to be appear
            if (question.BusinessWebsite.ParentGroupFieldID != question.Website.GroupFieldID
                || !(question.BusinessWebsite.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-104 Failed: BusinessWebsite should be nested with 'Yes' answer for Website");
            }


            Assert.IsTrue(true, "TC-104: Website nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if 3rd Party System group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC107_ThirdPartySystem()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Do you use any third party system or software to store, process, or transmit cardholder data?" has the 
            //nested question "What is the name of the third party system or software?" as it's child and the answer 
            //for 3rd Party System must be "Yes" (we assume ParentGroupFieldAnswerID = 1) for the nested question to 
            //be appear
            if (question.SystemSoftwareName.ParentGroupFieldID != question.ThirdPartySystem.GroupFieldID
                || !(question.SystemSoftwareName.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-107 Failed: SystemSoftwareName should be nested with 'Yes' answer for ThirdPartySystem");
            }


            Assert.IsTrue(true, "TC-107: ThirdPartySystem nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if consumer deposit group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC108_ConsumerDeposit()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Are Consumers required to provide a deposit for products or services sold?" has the 
            //nested question "What is the Consumer's deposit %?" as it's child and the answer 
            //for consumer deposit must be "Yes" (we assume ParentGroupFieldAnswerID = 1) for the 
            //nested question to be appear
            if (question.ConsumersDeposit.ParentGroupFieldID != question.ConsumersRequired.GroupFieldID
                || !(question.ConsumersDeposit.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-108 Failed: ConsumersDeposit should be nested with 'Yes' answer for ConsumersRequired");
            }


            Assert.IsTrue(true, "TC-108: ConsumersRequired nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if 3rd party fulfillment group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC109_ThirdPartyFulfillment()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Do you have a third party fulfillment house?" has the nested question "What is 
            //the name of the third party fulfillment house?" as it's child and the answer 
            //for 3rd party fulfillment must be "Yes" (we assume ParentGroupFieldAnswerID = 1) for the 
            //nested question to be appear
            if (question.FulfilmentHouseName.ParentGroupFieldID != question.FulfillmentHouseRequired.GroupFieldID
                || !(question.FulfilmentHouseName.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-109 Failed: FulfillmentHouseName should be nested with 'Yes' answer for FulfillmentHouseRequired");
            }


            Assert.IsTrue(true, "TC-109: FulfillmentHouseRequired nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if 3rd party fulfillment group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC110_ThirdPartyVendor()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Do you purchase your goods or services from a third party vendor?" has the nested question
            //What is the name of the third party vendor?" as it's child and the answer for 3rd party vendor 
            //must be "Yes" (we assume ParentGroupFieldAnswerID = 1) for the nested question to be appear
            if (question.Vendors.ParentGroupFieldID != question.ThirdPartyVendor.GroupFieldID
                || !(question.Vendors.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-110 Failed: Vendors should be nested with 'Yes' answer for ThirdPartyVendor");
            }


            Assert.IsTrue(true, "TC-110: ThirdPartyVendor nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if Business Seasonal group field in the questionnaire 
        /// has nested questions when a user selects "Yes" answer
        /// </summary>
        [TestMethod]
        public void TC111_BusinessSeasonal()
        {
            //get AppXP questions
            Question question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsMeritus);

            //"Is your business seasonal?" has the nested question Which months of the year do you operate in?" 
            //as it's child and the answer for Business Seasonal must be "Yes" (we assume ParentGroupFieldAnswerID = 1) 
            //for the nested question to be appear
            if (question.SeasonalMonths.ParentGroupFieldID != question.SeasonalBusiness.GroupFieldID
                || !(question.SeasonalMonths.ParentGroupFieldAnswerID == 1))
            {
                Assert.Fail("TC-111 Failed: SeasonalMonths should be nested with 'Yes' answer for SeasonalBusiness");
            }


            Assert.IsTrue(true, "TC-111: SeasonalBusiness nested questions validation passed.");
        }


        /// <summary>
        /// checks to see if avg ticket is higher than high ticket amount, if it is
        /// then a validation error will occur
        /// </summary>
        [TestMethod]
        public void TC120_AverageTicketHigherThanHigh()
        {
            try
            {
                //setting the average ticket greater than the highest ticket should throw a validation exception
                this._CCApp.Question.AverageTicketPerTransaction.Value = "12.00";
                this._CCApp.Question.HighestTicketAmount.Value = "11.00";
                this._CCApp.Question.AverageMonthlyVolume.Value = "5000.00";
                //simulate the merchant at the processing step so that we can validate avg ticket
                this._CCApp.Step = ApplicationStep.Processing;

                this._CCApp.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AvgTicketHigherThanHigh.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-120 Failed: Validation failed for Average Ticket higher than Highest Ticket");
            
        }


        /// <summary>
        /// checks to see if avg ticket is higher than monthly volume, if it is
        /// then a validation error will occur
        /// </summary>
        [TestMethod]
        public void TC121_AverageTicketHigherThanMonthly()
        {
            try
            {
                //setting the average ticket greater than the avg monthly volume should throw a validation exception
                this._CCApp.Question.AverageTicketPerTransaction.Value = "5001.00";
                this._CCApp.Question.HighestTicketAmount.Value = "10000.00";
                this._CCApp.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._CCApp.Step = ApplicationStep.Processing;

                this._CCApp.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AvgTicketHigherThanMonthly.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-121 Failed: Validation failed for Average Ticket higher than Average Monthly");

        }


        /// <summary>
        /// checks to see if processing info was provided, if non was provided then a
        /// validation error will occur
        /// </summary>
        [TestMethod]
        public void TC122_ProcessingRequired()
        {
            try
            {
                //simulate the merchant at the processing step so that we can validate processing volume
                this._CCApp.Step = ApplicationStep.Processing;

                this._CCApp.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AverageMonthlyVMCVolume.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TinfoAverageVMCTicket.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TinfoHighestTicketAmount.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-122 Failed: Validation for Processing Volume failed.");
        }


        /// <summary>
        /// validates business url format, throws validation error if user provides
        /// an invalid url
        /// </summary>
        [TestMethod]
        public void TC125_ValidateBusinessWebsite()
        {
            try
            {
                //simulate the merchant at the processing step so can validate business website
                this._CCApp.Step = ApplicationStep.Processing;

                //simulates the use select "yes" to having a business website
                this._CCApp.Question.Website.Value = "1";

                //provide invalid website url so we can throw an exception
                this._CCApp.Question.BusinessWebsite.Value = "eaktaslkjfhaskljfhasf123123";

                this._CCApp.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidBusinessWebsite.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-125 Failed: Validation for Business Website failed.");
        }

        /// <summary>
        /// checks to see if user has provided the require international sales percentage
        /// if no input is provided then a validation error will occur
        /// </summary>
        [TestMethod]
        public void TC126A_ValidateInternationalSales()
        {
            try
            {
                //simulate the merchant at the processing step so can validate business website
                this._WellsApp.Step = ApplicationStep.Processing;

                //simulates the user entering an invalid international sales percentage
                this._WellsApp.Question.InternationalSales.Value = "";

                this._WellsApp.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InternationalSales.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-126 Failed: Validation for International Sales.");
        }

        /// <summary>
        /// checks to see if a valid internation sales percentage was provided
        /// if not valid input was provided than a validation error will occur
        /// </summary>
        [TestMethod]
        public void TC126B_InvalidInternationalSales()
        {
            try
            {
                //simulate the merchant at the processing step so can validate business website
                this._WellsApp.Step = ApplicationStep.Processing;

                //simulates the user entering an invalid international sales percentage
                this._WellsApp.Question.InternationalSales.Value = "456464";

                this._WellsApp.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidInternationalSales.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-126 Failed: Validation for Invalid International Sales.");
        }


        /// <summary>
        /// checks the app document file type, if an invalid file type is uploaded
        /// then a validation error will occur
        /// </summary>
        [TestMethod]
        public void TC300_AppDocumentValidateFileType()
        {
            try
            {
                AppDocument doc = new AppDocument();

                doc.FileType = Meritus.Documents.FileType.Unknown;

                //validate file type, if no file type is assigned to the app document then
                //a validation error will occur
                doc.Validate();
            }
            catch (AppDocumentException ex)
            {
                //should throw a validation error with the correct file type error code (12000)
                Assert.AreEqual(ex.ErrorCode, 12000);

                return;
            }

            Assert.Fail("TC-300 Failed: App Document file type validation failed.");
        }


        /// <summary>
        /// validate the app document name uploaded, if no name was provided then
        /// a validation error will occur
        /// </summary>
        [TestMethod]
        public void TC301_AppDocumentValidateDocName()
        {
            try
            {
                AppDocument doc = new AppDocument();

                doc.FileType = Meritus.Documents.FileType.Word;
                doc.DocumentName = "";

                //validate document name, if no doc name is assigned to the app document then
                //a validation error will occur
                doc.Validate();
            }
            catch (AppDocumentException ex)
            {
                //should throw a validation error with the correct document name error code (12001)
                Assert.AreEqual(ex.ErrorCode, 12001);

                return;
            }

            Assert.Fail("TC-301 Failed: App Document name validation failed.");
        }


        /// <summary>
        /// validates if an application id is assigned to the app document
        /// if not application is assign to a document (orphanned) then a 
        /// validation error will occur
        /// </summary>
        [TestMethod]
        public void TC302_AppDocumentValidateAppAssignment()
        {
            try
            {
                AppDocument doc = new AppDocument();

                doc.FileType = Meritus.Documents.FileType.Word;
                doc.DocumentName = "Test File.doc";
                doc.ApplicationID = 0;

                //validate application id assigned to app doc, if no application is assigned 
                //to the app document then a validation error will occur
                doc.Validate();
            }
            catch (AppDocumentException ex)
            {
                //should throw a validation error with the correct application error code (12002)
                Assert.AreEqual(ex.ErrorCode, 12002);

                return;
            }

            Assert.Fail("TC-302 Failed: App Document Application assignment validation failed.");
        }


        /// <summary>
        /// validates if the file size exceeds the system max. if the file size exceeds the
        /// system max thena  validation will occur
        /// </summary>
        [TestMethod]
        public void TC303_AppDocumentValidateSize()
        {
            try
            {
                AppDocument doc = new AppDocument();

                doc.FileType = Meritus.Documents.FileType.Word;
                doc.DocumentName = "Test File.doc";
                doc.ApplicationID = 55;
                doc.ContentSize = 26214401;

                //validate file content size, if file size exceeds 25mb (26214400) then
                //a validation error will occur
                doc.Validate();
            }
            catch (AppDocumentException ex)
            {
                //should throw a validation error with the correct file size error code (12003)
                Assert.AreEqual(ex.ErrorCode, 12003);

                return;
            }

            Assert.Fail("TC-303 Failed: App Document content size validation failed.");
        }
    }
}
