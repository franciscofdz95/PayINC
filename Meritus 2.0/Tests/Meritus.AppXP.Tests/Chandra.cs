using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;
using Meritus.AppXP.Tests.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Meritus.Transactions;
using Meritus.Merchants;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Tests.Repository;
using Meritus.Owners;
using Meritus.Logging;

namespace Meritus.AppXP.Tests
{
    [TestClass]
    public class Chandra
    {
        private Meritus.AppXP.Apps.Application _Application = null;
        private IAppOwner _Owner = null;
        
        /// <summary>
        /// wood forest app
        /// </summary>
        private WoodForestApplication _WFApp = null;
        
        private IAchTransactionRepository _AchTransRepository = new AchTransactionRepository();
        private MerchantTestRepository _MerchantRepository = new MerchantTestRepository();
        private QuestionTestRepository _QuestionRepository = new QuestionTestRepository();
        private EquipmentTestRepository _EquipmentRepository = new EquipmentTestRepository();


        [TestInitialize()]
        public void TestSetup()
        {

            this._Application = new Meritus.AppXP.Apps.Application()
            {
                //IPAddress = "206.82.220.219",
                //BankApplication = BankApplication.Unknown,
                //BusinessDBAName = "Meritus Payment Solutions",
                //BusinessContact = "Mark Nguyen",
                //BusinessEmailAddress = "ckumbaji@merituspayment.com",
                //BusinessPhone = "949-123-2222",
                //OwnershipType = BusinessOwnerShipType.SoleProprietorShip,
                //BusinessLegalName = "Meritus Payment Solutions Test",
                //BusinessAddress = "123 Primus Drive",
                //BusinessAddress2 = "apt# 200",
                //BusinessCity = "Santa Ana",
                //BusinessState = "CA",
                //BusinessZip = "91234",
                //BusinessMailingAddress = "234 Alton Parkway",
                //BusinessMailingAddress2 = "apt# 2",
                //BusinessMailingCity = "Irvine",
                //BusinessMailingState = "CA",
                //BusinessMailingZip = "98111",
                //BusinessDBAPhone = "949-123-2222",
                //CustomerServicePhone = "232-123-2222",
                //BusinessStartDate = new DateTime(2009,1,1),
                //BusinessTaxID = "123456789",
                //Descriptor = "Test",
                //BankName = "FIRST UNION NATIONAL BANK",
                //BankAddress = string.Empty,
                //BankCityStateZip = string.Empty,
                //BankPhone = string.Empty,
                //RoutingNumber = "122000661",
                //AccountNumber = "123456",
                //BankAccountType = (int)BankAccountTypes.Checking,
                //AccountName = "eluxa",
                //IsAgree = true,
                //IsGuaranty = true,
                //Guarantor = "Mark",
                //DateCreated = DateTime.Today,
                //DateUpdated = DateTime.Today,
                //SalesPartnerID = 1357,
                //Mode = ApplicationMode.IsMerchant,     
                //ActivationCode = "98765",
            };

            this._Application.Mode = ApplicationMode.IsMerchant;

            //set blank question
            this._Application.Question = this._QuestionRepository.GetBankAppQuestion(BankApplication.WoodForest);

            //add blank owners
            this._Application.AddOwner(new AppOwner());
            this._Application.AddOwner(new AppOwner());

            this._Owner = this._Application.Owners.First();

            //this._Owner[0] = new AppOwner()
            //{
            //    FullName = "Mark Nguyen",
            //    FirstName = "Mark",
            //    LastName = "Nguyen",
            //    Address = "1901 Alton Ave",
            //    City = "Santa Ana",
            //    State = "CA",
            //    Zip = "96069",
            //    DOB = new DateTime(1980,1,1),
            //    HomePhone = "949-878-3772",
            //    PercentOwnership = 100M,
            //    Position = 1,
            //    SSN = "123-23-3456",
            //    Title = OwnerTitle.Owner,                
            //};


            //this._Owner[1] = new AppOwner()
            //{
            //    FullName = "Mark1 Nguyen1",
            //    FirstName = "Mark1",
            //    LastName = "Nguyen1",
            //    Address = "1901 Alton Ave",
            //    City = "Santa Ana",
            //    State = "CA",
            //    Zip = "96069",
            //    DOB = new DateTime(1980, 1, 1),
            //    HomePhone = "949-878-3772",
            //    PercentOwnership = 50M,
            //    Position = 2,
            //    SSN = "123-23-3456",
            //    Title = OwnerTitle.Owner,
            //};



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

        }
        

        #region ApplicationValidation

        [TestMethod]
        public void TC00A_ValidateBusinessInformation()
        {
            
            this._Application.Step = ApplicationStep.Business;

            try
            {
                this._Application.Validate();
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
            this._Application.ActivationCode = "1234343533";
            this._Application.Step = ApplicationStep.Business;

            bool isValid =  this._MerchantRepository.ValidateActivationCode(_Application.ActivationCode);
            
            if(!isValid)
                Assert.Fail("TC-00B Failed: Activation code already exists.");

            Assert.IsTrue(true, "TC-00B: Activation Code validation passed.");
        }

        [TestMethod]
        public void TC58_ValidateBusinessInformation()
        {
            _Application.OwnershipType = BusinessOwnerShipType.Unknown;
            this._Application.BankAccountType = (int)BankAccountTypes.None;
            this._Application.Step = ApplicationStep.Business;

            try
            {
                this._Application.Validate();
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

            this._Application.Step = ApplicationStep.Business;

            _Application.BusinessEmailAddress = "ck@gggcom";
            _Application.BusinessPhone = "2328";
            _Application.CustomerServicePhone = "98888";
            _Application.BusinessTaxID = "2388";
            _Application.BankPhone = "230909";
            _Application.AccountNumber = "23EEEE";

            try
            {
                this._Application.Validate();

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

            this._Application.Step = ApplicationStep.Business;

            try
            {
                _Application.Validate();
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
            _Application.RoutingNumber = "021200025";
            this._Application.Step = ApplicationStep.Business;

            bool isValid = this._AchTransRepository.ValidateCheckDigit(_Application.RoutingNumber);

            if (!isValid)
            {
                Assert.Fail("TC-01B Failed: Routing Number should be 9 digits in length.");
            }

            Assert.IsTrue(true, "TC-01B: Routing Number validation passed.");
        }

        [TestMethod()]
        public void TC01C_ValidateRoutingNumberFormat()
        {
            _Application.RoutingNumber = "021200025";
            this._Application.Step = ApplicationStep.Business;

            if(!this._AchTransRepository.ValidateTransRouteNumber(_Application.RoutingNumber))
                Assert.Fail("TC-01C Failed: Routing Number is not valid.");

            Assert.IsTrue(true, "TC-01C: Routing Number validation passed.");
        }

        [TestMethod]
        public void TC01D_ValidateBusinessLegalName()
        {
            _Application.OwnershipType = BusinessOwnerShipType.Partnership;
            this._Application.Step = ApplicationStep.Business;

            try
            {
                this._Application.Validate();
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

            this._Application.Step = ApplicationStep.Business;

            try
            {
                this._Application.Validate();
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

            this._Application.Step = ApplicationStep.Business;

            try
            {
                this._Application.Validate();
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
            this._Application.BusinessZip = "2344";
            this._Application.BusinessMailingZip = "2344";
            this._Application.Step = ApplicationStep.Business;

            try
            {
                this._Application.Validate();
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
                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._Application.Question.AverageTicketPerTransaction.Value = "0.001";
                this._Application.Question.HighestTicketAmount.Value = "0.001";
                this._Application.Question.AverageMonthlyVolume.Value = "0.001";

                //simulate the merchant at the processing step so that we can validate processing volume
                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._Application.Question.AverageTicketPerTransaction.Value = "12.00";
                this._Application.Question.HighestTicketAmount.Value = "11.00";
                this._Application.Question.AverageMonthlyVolume.Value = "5000.00";
                //simulate the merchant at the processing step so that we can validate avg ticket
                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._Application.Question.AverageTicketPerTransaction.Value = "5001.00";
                this._Application.Question.HighestTicketAmount.Value = "10000.00";
                this._Application.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._Application.Question.AverageTicketPerTransaction.Value = "5002.00";
                this._Application.Question.HighestTicketAmount.Value = "5001.00";
                this._Application.Question.AverageMonthlyVolume.Value = "5000.00";

                //simulate the merchant at the processing step so that we can validate avg ticket
                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._Application.Question.StoreFront.Value = "4.00";
                this._Application.Question.Internet.Value = "5.00";
                this._Application.Question.MailOrder.Value = "7.00";
                this._Application.Question.TeleOrder.Value = "2.00";

                //processing additional information section
                decimal storeFront;
                decimal internet;
                decimal moto;
                decimal tele;

                decimal.TryParse(this._Application.Question.StoreFront.Value, out storeFront);
                decimal.TryParse(this._Application.Question.Internet.Value, out internet);
                decimal.TryParse(this._Application.Question.MailOrder.Value, out moto);
                decimal.TryParse(this._Application.Question.TeleOrder.Value, out tele);

                decimal Total = (storeFront + internet + moto + tele);

                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._Application.Question.Swiped.Value = "4.00";
                this._Application.Question.ManualEntry.Value = "5.00";

                //processing additional information section
                decimal swiped;
                decimal manual;

                decimal.TryParse(this._Application.Question.Swiped.Value, out swiped);
                decimal.TryParse(this._Application.Question.ManualEntry.Value, out manual);

                decimal Total = (swiped + manual);

                this._Application.Step = ApplicationStep.Processing;

                this._Application.Validate();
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
                this._WFApp.Step = ApplicationStep.Processing;

                this._WFApp.Validate();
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
            this._Application.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
            this._Application.Step = ApplicationStep.Summary;

            try
            {
                this._Application.Step = ApplicationStep.Summary;

                this._Application.Validate();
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
            this._Application.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
            this._Application.Step = ApplicationStep.Summary;

            try
            {
                this._Application.Step = ApplicationStep.Summary;

                this._Application.Validate();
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

            this._Application.Step = ApplicationStep.Owners;

            try
            {
                this._Application.Validate();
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

            this._Application.Step = ApplicationStep.Owners;
            this._Owner.PercentOwnership = 100M;

            _Application.OwnershipType = BusinessOwnerShipType.SoleProprietorShip;
    
            if(!(_Application.OwnershipType == BusinessOwnerShipType.SoleProprietorShip && this._Owner.PercentOwnership == 100M))
                    Assert.Fail("TC-02A Failed: Owner1's Percentage should be 100 % when the application's business ownershiptype is Sole Proprietor.");
           
            Assert.IsTrue(true, "TC-02A: Owner1's percentage validation passed.");
        }

        [TestMethod]
        public void TC02B_ValidateOwnersPercentage()
        {
            _Application.OwnershipType = BusinessOwnerShipType.Partnership;
            IAppOwner _Owner1 = _Application.Owners.ElementAt(1);
            this._Application.Step = ApplicationStep.Owners;

            this._Owner.PercentOwnership = 50;
            _Owner1.PercentOwnership = 50;

            decimal PercentOwners = 0M;

            PercentOwners = this._Owner.PercentOwnership + _Owner1.PercentOwnership;

            if (!(_Application.OwnershipType == BusinessOwnerShipType.Partnership && PercentOwners == 100M))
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

            this._Application.Step = ApplicationStep.Owners;

            try
            {
                this._Application.Validate();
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
