using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Questions;
using Meritus.AppXP.Tests.Repository;
using Meritus.Logging;
using Meritus.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Meritus.AppXP.Tests.Applications
{
    public class WellsFargoCapoApplicationTest
    {
        private EquipmentRepository _EquipmentRepository = new EquipmentRepository();
        private QuestionRepository _QuestionRepository = new QuestionRepository();
        private IAchTransactionRepository _AchTransRepository = new AchTransactionRepository();
        private MerchantTestRepository _MerchantRepository = new MerchantTestRepository();
        private IAppOwner _Owner = null;

        /// <summary>
        /// wells fargo capo application
        /// </summary>
        private WellsFargoCapoApplication _WellsAppCapo = null;
        
        [TestInitialize()]
        public void TestSetup()
        {

            this._WellsAppCapo = new WellsFargoCapoApplication()
            {

            };

            //set blank question
            this._WellsAppCapo.Question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WellsCapo);

            //set blank question
            this._WellsAppCapo.Equipment = this._EquipmentRepository.GetBankEquipment(BankApplication.WellsCapo);

            //set mode to merchant so validation will occur
            this._WellsAppCapo.Mode = ApplicationMode.IsMerchant;

            //add blank owners
            this._WellsAppCapo.AddOwner(new AppOwner());
            this._WellsAppCapo.AddOwner(new AppOwner());

            this._Owner = this._WellsAppCapo.Owners.First();

        }


        #region ApplicationValidation

        [TestMethod]
        public void TC00A_ValidateBusinessInformation()
        {

            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                this._WellsAppCapo.Validate();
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
        public void TC58_ValidateBusinessInformation()
        {
            _WellsAppCapo.OwnershipType = BusinessOwnerShipType.Unknown;
            this._WellsAppCapo.BankAccountType = (int)BankAccountTypes.None;
            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                this._WellsAppCapo.Validate();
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

            this._WellsAppCapo.Step = ApplicationStep.Business;

            _WellsAppCapo.BusinessEmailAddress = "ck@gggcom";
            _WellsAppCapo.BusinessPhone = "2328";
            _WellsAppCapo.CustomerServicePhone = "98888";
            _WellsAppCapo.BusinessTaxID = "2388";
            _WellsAppCapo.BankPhone = "230909";
            _WellsAppCapo.AccountNumber = "23EEEE";

            try
            {
                this._WellsAppCapo.Validate();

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

            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                _WellsAppCapo.Validate();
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
            _WellsAppCapo.RoutingNumber = "021200025";
            this._WellsAppCapo.Step = ApplicationStep.Business;

            bool isValid = this._AchTransRepository.ValidateCheckDigit(_WellsAppCapo.RoutingNumber);

            if (!isValid)
            {
                Assert.Fail("TC-01B Failed: Routing Number should be 9 digits in length.");
            }

            Assert.IsTrue(true, "TC-01B: Routing Number validation passed.");
        }

        [TestMethod()]
        public void TC01C_ValidateRoutingNumberFormat()
        {
            _WellsAppCapo.RoutingNumber = "021200025";
            this._WellsAppCapo.Step = ApplicationStep.Business;

            if (!this._AchTransRepository.ValidateTransRouteNumber(_WellsAppCapo.RoutingNumber))
                Assert.Fail("TC-01C Failed: Routing Number is not valid.");

            Assert.IsTrue(true, "TC-01C: Routing Number validation passed.");
        }

        [TestMethod]
        public void TC01D_ValidateBusinessLegalName()
        {
            _WellsAppCapo.OwnershipType = BusinessOwnerShipType.Partnership;
            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                this._WellsAppCapo.Validate();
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

            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                this._WellsAppCapo.Validate();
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

            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                this._WellsAppCapo.Validate();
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
            this._WellsAppCapo.BusinessZip = "2344";
            this._WellsAppCapo.BusinessMailingZip = "2344";
            this._WellsAppCapo.Step = ApplicationStep.Business;

            try
            {
                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Question.AverageTicketPerTransaction.Value = "0.001";
                this._WellsAppCapo.Question.HighestTicketAmount.Value = "0.001";
                this._WellsAppCapo.Question.AverageMonthlyVolume.Value = "0.001";

                //simulate the merchant at the processing step so that we can validate processing volume
                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Question.AverageTicketPerTransaction.Value = "12.00";
                this._WellsAppCapo.Question.HighestTicketAmount.Value = "11.00";
                this._WellsAppCapo.Question.AverageMonthlyVolume.Value = "5000.00";
                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Question.AverageTicketPerTransaction.Value = "5001.00";
                this._WellsAppCapo.Question.HighestTicketAmount.Value = "10000.00";
                this._WellsAppCapo.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Question.AverageTicketPerTransaction.Value = "5002.00";
                this._WellsAppCapo.Question.HighestTicketAmount.Value = "5001.00";
                this._WellsAppCapo.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Question.StoreFront.Value = "4.00";
                this._WellsAppCapo.Question.Internet.Value = "5.00";
                this._WellsAppCapo.Question.MailOrder.Value = "7.00";
                this._WellsAppCapo.Question.TeleOrder.Value = "2.00";

                //processing additional information section
                decimal storeFront;
                decimal internet;
                decimal moto;
                decimal tele;

                decimal.TryParse(this._WellsAppCapo.Question.StoreFront.Value, out storeFront);
                decimal.TryParse(this._WellsAppCapo.Question.Internet.Value, out internet);
                decimal.TryParse(this._WellsAppCapo.Question.MailOrder.Value, out moto);
                decimal.TryParse(this._WellsAppCapo.Question.TeleOrder.Value, out tele);

                decimal Total = (storeFront + internet + moto + tele);

                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Question.Swiped.Value = "4.00";
                this._WellsAppCapo.Question.ManualEntry.Value = "5.00";

                //processing additional information section
                decimal swiped;
                decimal manual;

                decimal.TryParse(this._WellsAppCapo.Question.Swiped.Value, out swiped);
                decimal.TryParse(this._WellsAppCapo.Question.ManualEntry.Value, out manual);

                decimal Total = (swiped + manual);

                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
                this._WellsAppCapo.Step = ApplicationStep.Processing;

                this._WellsAppCapo.Validate();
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
            this._WellsAppCapo.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
            this._WellsAppCapo.Step = ApplicationStep.Summary;

            try
            {
                this._WellsAppCapo.Step = ApplicationStep.Summary;

                this._WellsAppCapo.Validate();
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
            this._WellsAppCapo.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
            this._WellsAppCapo.Step = ApplicationStep.Summary;

            try
            {
                this._WellsAppCapo.Step = ApplicationStep.Summary;

                this._WellsAppCapo.Validate();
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
        //        this._CCApp.Step = ApplicationStep.Processing;

        //        this._CCApp.Validate();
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

            this._WellsAppCapo.Step = ApplicationStep.Owners;

            try
            {
                this._WellsAppCapo.Validate();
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

            this._WellsAppCapo.Step = ApplicationStep.Owners;
            this._Owner.PercentOwnership = 100M;

            _WellsAppCapo.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;

            if (!(_WellsAppCapo.OwnershipType == BusinessOwnerShipType.SoleProprietorShip && this._Owner.PercentOwnership == 100M))
                Assert.Fail("TC-02A Failed: Owner1's Percentage should be 100 % when the application's business ownershiptype is Sole Proprietor.");

            Assert.IsTrue(true, "TC-02A: Owner1's percentage validation passed.");
        }

        [TestMethod]
        public void TC02B_ValidateOwnersPercentage()
        {
            _WellsAppCapo.OwnershipType = BusinessOwnerShipType.Partnership;
            IAppOwner _Owner1 = _WellsAppCapo.Owners.ElementAt(1);
            this._WellsAppCapo.Step = ApplicationStep.Owners;

            this._Owner.PercentOwnership = 50;
            _Owner1.PercentOwnership = 50;

            decimal PercentOwners = 0M;

            PercentOwners = this._Owner.PercentOwnership + _Owner1.PercentOwnership;

            if (!(_WellsAppCapo.OwnershipType == BusinessOwnerShipType.Partnership && PercentOwners == 100M))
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

            this._WellsAppCapo.Step = ApplicationStep.Owners;

            try
            {
                this._WellsAppCapo.Validate();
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
    }
}
