using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;
using Meritus.AppXP.Documents;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Questions;
using Meritus.AppXP.Tests.Repository;
using Meritus.Logging;
using Meritus.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Meritus.AppXP.Tests.Applications
{
    public class WoodForestPropMgmtApplicationTest
    {

        private EquipmentRepository _EquipmentRepository = new EquipmentRepository();
        private QuestionRepository _QuestionRepository = new QuestionRepository();
        private IAchTransactionRepository _AchTransRepository = new AchTransactionRepository();
        private MerchantTestRepository _MerchantRepository = new MerchantTestRepository();
        private IAppOwner _Owner = null;

        /// <summary>
        /// wood forest property mgmt app
        /// </summary>
        private WoodForestPropMgmtApplication _WFPopertyMgmt = null;


        [TestInitialize()]
        public void TestSetup()
        {           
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

            this._Owner = this._WFPopertyMgmt.Owners.First();

        }


        #region ApplicationValidation

        [TestMethod]
        public void TC00A_ValidateBusinessInformation()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessDBA.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessContact.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessEmailAddress.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessPhoneNumber.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-00A Failed: Validation for Business Information on Landing Page failed.");
        }


        [TestMethod]
        public void TC00B_ValidateActivationCode()
        {
            this._WFPopertyMgmt.ActivationCode = "1234343533";
            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            bool isValid = this._MerchantRepository.ValidateActivationCode(_WFPopertyMgmt.ActivationCode);

            if (!isValid)
                Assert.Fail("TC-00B Failed: Activation code already exists.");

            Assert.IsTrue(true, "TC-00B: Activation Code validation passed.");
        }

        [TestMethod]
        public void TC58_ValidateBusinessInformation()
        {
            _WFPopertyMgmt.OwnershipType = BusinessOwnerShipType.Unknown;
            this._WFPopertyMgmt.BankAccountType = (int)BankAccountTypes.None;
            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnershipType.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessPhoneNumber.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.CustomerPhone.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessTaxID.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BankAccountType.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AccountNumber.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessStartDate.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BuildingSize.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessLocation.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.Zone.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC Failed: Validation for Business Information failed.");
        }


        [TestMethod]
        public void TC58_ValidateBusinessInfoFormating()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            _WFPopertyMgmt.BusinessEmailAddress = "ck@gggcom";
            _WFPopertyMgmt.BusinessPhone = "2328";
            _WFPopertyMgmt.CustomerServicePhone = "98888";
            _WFPopertyMgmt.BusinessTaxID = "2388";
            _WFPopertyMgmt.BankPhone = "230909";
            _WFPopertyMgmt.AccountNumber = "23EEEE";

            try
            {
                this._WFPopertyMgmt.Validate();

            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidBusinessEmail.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidCustomerPhone.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidBusinessTaxID.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidAccountNumber.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidBankPhone.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidBusinessPhone.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC Failed: Validation for Invalid Business Information fields failed.");
        }

        [TestMethod()]
        public void TC01A_ValidateRoutingNumber()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                _WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.RoutingNumber.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-01A Failed: Routing Number is required.");
        }

        [TestMethod()]
        public void TC01B_ValidateRoutingNoLength()
        {
            _WFPopertyMgmt.RoutingNumber = "021200025";
            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            bool isValid = this._AchTransRepository.ValidateCheckDigit(_WFPopertyMgmt.RoutingNumber);

            if (!isValid)
            {
                Assert.Fail("TC-01B Failed: Routing Number should be 9 digits in length.");
            }

            Assert.IsTrue(true, "TC-01B: Routing Number validation passed.");
        }

        [TestMethod()]
        public void TC01C_ValidateRoutingNumberFormat()
        {
            _WFPopertyMgmt.RoutingNumber = "021200025";
            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            if (!this._AchTransRepository.ValidateTransRouteNumber(_WFPopertyMgmt.RoutingNumber))
                Assert.Fail("TC-01C Failed: Routing Number is not valid.");

            Assert.IsTrue(true, "TC-01C: Routing Number validation passed.");
        }

        [TestMethod]
        public void TC01D_ValidateBusinessLegalName()
        {
            _WFPopertyMgmt.OwnershipType = BusinessOwnerShipType.Partnership;
            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessLegalName.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-01D Failed: Business Legal Name is required.");
        }


        [TestMethod]
        public void TC01E_ValidateBusinessAddress()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessAddress.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessCity.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessState.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.BusinessZip.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-01E Failed: Validation for Business Address fields failed.");
        }

        [TestMethod]
        public void TC01F_ValidateMailingAddress()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.MailingAddress.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.MailingCity.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.MailingState.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.MailingZip.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-01F Failed: Validation for Business Mailing Address fields failed.");
        }

        [TestMethod]
        public void TC01F_ValidateBusinessZipCodeFormat()
        {
            this._WFPopertyMgmt.BusinessZip = "2344";
            this._WFPopertyMgmt.BusinessMailingZip = "2344";
            this._WFPopertyMgmt.Step = ApplicationStep.Business;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidBusinessZip.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidMailingZip.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-01F Failed: Business & Mailing Zip Code needs to be in the correct format.");
        }

        [TestMethod]
        public void TC09_ValidateProcessingFields()
        {
            try
            {
                //simulate the merchant at the processing step so that we can validate processing volume
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AverageMonthlyVMCVolume.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TinfoAverageVMCTicket.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TinfoHighestTicketAmount.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AcceptTransactions.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.ProcessTransactions.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.ReturnPolicy.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AmericanExpress.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.Network.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.Website.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-09 Failed: Validation for Processing Fields failed.");
        }

        [TestMethod]
        public void TC06_ProcessingRequired()
        {
            try
            {
                //setting the average ticket greater than the avg monthly volume should throw a validation exception
                this._WFPopertyMgmt.Question.AverageTicketPerTransaction.Value = "0.001";
                this._WFPopertyMgmt.Question.HighestTicketAmount.Value = "0.001";
                this._WFPopertyMgmt.Question.AverageMonthlyVolume.Value = "0.001";

                //simulate the merchant at the processing step so that we can validate processing volume
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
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

            Assert.Fail("TC-06 Failed: Validation for Processing Volume failed.");
        }


        [TestMethod]
        public void TC04_AverageTicketHigherThanHigh()
        {
            try
            {
                //setting the average ticket greater than the highest ticket should throw a validation exception
                this._WFPopertyMgmt.Question.AverageTicketPerTransaction.Value = "12.00";
                this._WFPopertyMgmt.Question.HighestTicketAmount.Value = "11.00";
                this._WFPopertyMgmt.Question.AverageMonthlyVolume.Value = "5000.00";
                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AvgTicketHigherThanHigh.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-04 Failed: Validation failed for Average Ticket higher than Highest Ticket");

        }


        [TestMethod]
        public void TC05_AverageTicketHigherThanMonthly()
        {
            try
            {
                //setting the average ticket greater than the avg monthly volume should throw a validation exception
                this._WFPopertyMgmt.Question.AverageTicketPerTransaction.Value = "5001.00";
                this._WFPopertyMgmt.Question.HighestTicketAmount.Value = "10000.00";
                this._WFPopertyMgmt.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AvgTicketHigherThanMonthly.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-05 Failed: Validation failed for Average Ticket higher than Average Monthly");

        }


        [TestMethod]
        public void TC120_InvalidAverageTicket()
        {
            try
            {
                //setting the average ticket greater than the avg monthly volume and highest ticket should throw a validation exception
                this._WFPopertyMgmt.Question.AverageTicketPerTransaction.Value = "5002.00";
                this._WFPopertyMgmt.Question.HighestTicketAmount.Value = "5001.00";
                this._WFPopertyMgmt.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidAvgTicket.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-05 Failed: Validation failed for Average Ticket higher than Average Monthly and High Ticket Amount");

        }

        [TestMethod]
        public void TC07_AcceptTransactions()
        {
            try
            {
                this._WFPopertyMgmt.Question.StoreFront.Value = "4.00";
                this._WFPopertyMgmt.Question.Internet.Value = "5.00";
                this._WFPopertyMgmt.Question.MailOrder.Value = "7.00";
                this._WFPopertyMgmt.Question.TeleOrder.Value = "2.00";

                //processing additional information section
                decimal storeFront;
                decimal internet;
                decimal moto;
                decimal tele;

                decimal.TryParse(this._WFPopertyMgmt.Question.StoreFront.Value, out storeFront);
                decimal.TryParse(this._WFPopertyMgmt.Question.Internet.Value, out internet);
                decimal.TryParse(this._WFPopertyMgmt.Question.MailOrder.Value, out moto);
                decimal.TryParse(this._WFPopertyMgmt.Question.TeleOrder.Value, out tele);

                decimal Total = (storeFront + internet + moto + tele);

                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AcceptTransactions.GetHashCode());
                Assert.IsNotNull(err);
                return;
            }

            Assert.Fail("TC-07 Failed: Percentage of accepted transactions must equal 100%.");

        }


        [TestMethod]
        public void TC08_ProcessTransactions()
        {
            try
            {
                this._WFPopertyMgmt.Question.Swiped.Value = "4.00";
                this._WFPopertyMgmt.Question.ManualEntry.Value = "5.00";

                //processing additional information section
                decimal swiped;
                decimal manual;

                decimal.TryParse(this._WFPopertyMgmt.Question.Swiped.Value, out swiped);
                decimal.TryParse(this._WFPopertyMgmt.Question.ManualEntry.Value, out manual);

                decimal Total = (swiped + manual);

                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.ProcessTransactions.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-08 Failed: Percentage of transaction processed must equal 100%.");

        }

        [TestMethod]
        public void TC10_ValidateTradeReference()
        {
            try
            {
                //processing tradereference section
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TradeReferenceDBA.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TradeReferencePhone.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-10 Failed: Validation for Tradereference section failed.");

        }

        [TestMethod]
        public void TC23_ValidateGuarantor()
        {
            this._WFPopertyMgmt.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
            this._WFPopertyMgmt.Step = ApplicationStep.Summary;

            try
            {
                this._WFPopertyMgmt.Step = ApplicationStep.Summary;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.GuarantorName.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.IsGuaranty.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-10 Failed: Validation for Summary section failed for Ownership type Sole ProprietorShip.");

        }


        [TestMethod]
        public void TC45_ValidateTermsnDocuments()
        {
            this._WFPopertyMgmt.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
            this._WFPopertyMgmt.Step = ApplicationStep.Summary;

            try
            {
                this._WFPopertyMgmt.Step = ApplicationStep.Summary;

                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.IsAgree.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-10 Failed: Validation for Summary section failed for Ownership type Sole ProprietorShip.");

        }


        //[TestMethod]
        //public void TC11_ValidateSeperateAmexStatement()
        //{
        //    this._WFApp.Question.ProcessAMEX.Value = "1";

        //    try
        //    {
        //        //processing tradereference section
        //        this._WFApp.Step = ApplicationStep.Processing;

        //        this._WFApp.Validate();
        //    }
        //    catch (AppValidationException ex)
        //    {
        //        IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AmexStatementSeperate.GetHashCode());
        //        Assert.IsNotNull(err);
        //        return;
        //    }

        //    Assert.Fail("TC-10 Failed: Validation for Tradereference section failed.");

        //}


        //[TestMethod]
        //public void TC07_ProcessingRequired()
        //{
        //    try
        //    {
        //        //simulate the merchant at the processing step so that we can validate processing volume
        //        this._WFPopertyMgmt.Step = ApplicationStep.Processing;

        //        this._WFPopertyMgmt.Validate();
        //    }
        //    catch (AppValidationException ex)
        //    {
        //        IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.AverageMonthlyVMCVolume.GetHashCode());
        //        Assert.IsNotNull(err);

        //        err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TinfoAverageVMCTicket.GetHashCode());
        //        Assert.IsNotNull(err);

        //        err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.TinfoHighestTicketAmount.GetHashCode());
        //        Assert.IsNotNull(err);

        //        return;
        //    }

        //    Assert.Fail("TC-122 Failed: Validation for Processing Volume failed.");
        //}


        #endregion


        #region OwnerValidations


        [TestMethod]
        public void TC03A_ValidateOwnerInformation()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Owners;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerPercent.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerFirstName.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerLastName.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerAddress.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerCity.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerState.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerZip.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerTitle.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerPhone.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-03A Failed: Validations for the Owner Information required fields failed.");
        }

        [TestMethod]
        public void TC02A_ValidateOwner1Percentage()
        {

            this._WFPopertyMgmt.Step = ApplicationStep.Owners;
            this._Owner.PercentOwnership = 100M;

            _WFPopertyMgmt.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;

            if (!(_WFPopertyMgmt.OwnershipType == BusinessOwnerShipType.SoleProprietorShip && this._Owner.PercentOwnership == 100M))
                Assert.Fail("TC-02A Failed: Owner1's Percentage should be 100 % when the application's business ownershiptype is Sole Proprietor.");

            Assert.IsTrue(true, "TC-02A: Owner1's percentage validation passed.");
        }

        [TestMethod]
        public void TC02B_ValidateOwnersPercentage()
        {
            _WFPopertyMgmt.OwnershipType = BusinessOwnerShipType.Partnership;
            IAppOwner _Owner1 = _WFPopertyMgmt.Owners.ElementAt(1);
            this._WFPopertyMgmt.Step = ApplicationStep.Owners;

            this._Owner.PercentOwnership = 50;
            _Owner1.PercentOwnership = 50;

            decimal PercentOwners = 0M;

            PercentOwners = this._Owner.PercentOwnership + _Owner1.PercentOwnership;

            if (!(_WFPopertyMgmt.OwnershipType == BusinessOwnerShipType.Partnership && PercentOwners == 100M))
                Assert.Fail("TC-02B Failed: Total Percentage of owners should be 100 % when the application's business ownershiptype is Partnership.");

            Assert.IsTrue(true, "TC-02B: Validation for Total Percentage of Owners is passed.");
        }

        [TestMethod]
        public void TC03B_ValidateInvalidOwnerFields()
        {
            this._Owner.Zip = "232";
            this._Owner.HomePhone = "343";
            this._Owner.SSN = "22";
            this._Owner.DOB = DateTime.Today;

            this._WFPopertyMgmt.Step = ApplicationStep.Owners;

            try
            {
                this._WFPopertyMgmt.Validate();
            }
            catch (AppValidationException ex)
            {
                IValidationError err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidOwnerZip.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidOwnerPhone.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerSSN.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.InvalidOwnerSSN.GetHashCode());
                Assert.IsNotNull(err);

                err = ex.Errors.FirstOrDefault<IValidationError>(p => p.ErrorCode == AppValidationErrorCode.OwnerNot18.GetHashCode());
                Assert.IsNotNull(err);

                return;
            }

            Assert.Fail("TC-03B Failed: Validation for Owner's invalid value fields is failed.");
        }


        #endregion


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
                this._WFPopertyMgmt.Question.AverageTicketPerTransaction.Value = "12.00";
                this._WFPopertyMgmt.Question.HighestTicketAmount.Value = "11.00";
                this._WFPopertyMgmt.Question.AverageMonthlyVolume.Value = "5000.00";
                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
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
                this._WFPopertyMgmt.Question.AverageTicketPerTransaction.Value = "5001.00";
                this._WFPopertyMgmt.Question.HighestTicketAmount.Value = "10000.00";
                this._WFPopertyMgmt.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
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
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                this._WFPopertyMgmt.Validate();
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
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                //simulates the use select "yes" to having a business website
                this._WFPopertyMgmt.Question.Website.Value = "1";

                //provide invalid website url so we can throw an exception
                this._WFPopertyMgmt.Question.BusinessWebsite.Value = "eaktaslkjfhaskljfhasf123123";

                this._WFPopertyMgmt.Validate();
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
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                //simulates the user entering an invalid international sales percentage
                this._WFPopertyMgmt.Question.InternationalSales.Value = "";

                this._WFPopertyMgmt.Validate();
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
                this._WFPopertyMgmt.Step = ApplicationStep.Processing;

                //simulates the user entering an invalid international sales percentage
                this._WFPopertyMgmt.Question.InternationalSales.Value = "456464";

                this._WFPopertyMgmt.Validate();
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
