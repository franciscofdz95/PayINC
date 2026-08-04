using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Documents.DocuSign;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Questions;
using Meritus.AppXP.Documents;
using Meritus.Owners;
using Meritus.Transactions;

namespace Meritus.AppXP.Apps
{
    public class ApplicationService
    {
        
        protected IApplicationRepository _Repository = null;
        protected ILogging _Log = new Log();

        protected IFeeRepository _FeeRepository = null;
        protected IEquipmentRepository _EquipmentRepository = null;
        protected IQuestionRepository _QuestionRepository = null;
        protected IDocuSignRepository _DocuSignRepository = null;
        protected IAppOwnerRepository _OwnerRepository = null;
        protected IAppDocumentRepository _AppDocumentRepository = null;
        protected IAchTransactionRepository _AchTransactionRepository = null;

        public ApplicationService(IApplicationRepository repository)
        {
            this.InitRepositories(repository);
        }

        public ApplicationService(IApplicationRepository repository, ILogging log)
        {
            this._Log = log;

            this.InitRepositories(repository);
        }

        private void InitRepositories(IApplicationRepository repository)
        {
            this._Repository = repository;

            //instantiate default repositories, consumer can override default 
            //repositories with the setter properties
            this._FeeRepository = new FeeRepository(this._Log);
            this._EquipmentRepository = new EquipmentRepository(this._Log);
            this._QuestionRepository = new QuestionRepository(this._Log);
            this._DocuSignRepository = new DocuSignRepository(this._Log);
            this._OwnerRepository = new AppOwnerRepository(this._Log);
            this._AppDocumentRepository = new AppDocumentRepository(this._Log);
            this._AchTransactionRepository = new AchTransactionRepository(this._Log);
        }

        #region Properties

        public IFeeRepository FeeRepository
        {
            set
            {
                this._FeeRepository = value;
            }
        }

        public IEquipmentRepository EquipmentRepository
        {
            set
            {
                this._EquipmentRepository = value;
            }
        }

        public IDocuSignRepository DocuSignRepository
        {
            set
            {
                this._DocuSignRepository = value;
            }
        }

        public IQuestionRepository QuestionRepository
        {
            set
            {
                this._QuestionRepository = value;
            }
        }

        #endregion

        /// <summary>
        /// validate the app and saves the application to the database
        /// </summary>
        /// <param name="app">application to be saved</param>
        public void SaveApp(Application app)
        {

            List<IValidationError> errors = new List<IValidationError>();

            try
            {
              
                //validate application
                app.Validate();

                //run check here for ach routing
                if (app.Step == ApplicationStep.Business || app.Step == ApplicationStep.Summary)
                {
                    if (!string.IsNullOrWhiteSpace(app.RoutingNumber) && !this._AchTransactionRepository.ValidateRouting(app.RoutingNumber))
                        throw new AppValidationException("Invalid Routing Number", AppValidationErrorCode.InvalidRouting.GetHashCode());
                }

                //save application
                this._Repository.SaveApp(app);

                if (app.Step == ApplicationStep.Landing || app.Step == ApplicationStep.Fees)
                {

                    if ((app.Mode == ApplicationMode.IsPartnerReview || app.Mode == ApplicationMode.IsPartner) && (app.Step == ApplicationStep.Fees || app.Step == ApplicationStep.Summary))
                    {
                        //validate fees
                        errors = app.Fee.Validate();

                        //validate equipment
                        errors.AddRange(app.Equipment.Validate());
                    }

                    if (errors.Count > 0)
                    {
                        throw new AppValidationException("Application has encountered validation errors", errors);
                    }

                    //save fee
                    this._FeeRepository.SaveFee(app.Fee);

                    //save equipment only if the bank app is not ACH or Woodforest-PropMgmt.
                    //there's no equipment for ACH/Woodforest-PropMgmt per business rule
                    if (app.BankApplication != BankApplication.ACHOnly && app.BankApplication != BankApplication.WoodForestPropertyManagement)
                    {
                        this._EquipmentRepository.SaveEquipment(app.Equipment);
                    }
                }

                if (app.Step == ApplicationStep.Landing || app.Step == ApplicationStep.Business || app.Step == ApplicationStep.Processing)
                {
                    //save answers to questions
                    this._QuestionRepository.SaveQuestion(app.Question);
                }

                if (app.Step == ApplicationStep.Owners)
                {
                    foreach (IAppOwner owner in app.Owners)
                    {
                        if (owner.Delete)
                        {
                            this._OwnerRepository.DeleteOwner(owner.OwnerID);
                        }
                        else
                        {
                            this._OwnerRepository.SaveOwner(owner);
                        }
                    }
                }
                
            }
            catch (ApplicationException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// retrieves application from the database
        /// </summary>
        /// <param name="appID"></param>
        /// <returns></returns>
        public Application GetApplication(int appID)
        {
            //get the application
            Application app = this._Repository.GetApplication(appID);
            
            //load the fees
            app.Fee = this._FeeRepository.GetFee(appID);

            //load equipment
            app.Equipment = this._EquipmentRepository.GetEquipment(app);

            //load answers to questions
            app.Question = this._QuestionRepository.GetQuestion(app);

            //load owners
            IEnumerable<IAppOwner> owners = this._OwnerRepository.GetOwners(appID);

            foreach (IAppOwner owner in owners)
            {
                app.AddOwner(owner);
            }

            //// temporary. always return a blank owner (for now)
            //// i will finalize this in the upcoming checking.
            //if (owners.Count() == 1)
            //{
            //    app.AddOwner(new AppOwner() {
            //         OwnerID = 0,
            //            LastName = "",
            //            FirstName = "",
            //            MiddleName = "",
            //            SSN = "",
            //            DOB = DateTime.MinValue,
            //            Title = OwnerTitle.Unknown,
            //            PercentOwnership = 0,
            //            Address = "",
            //            Address2 = "",
            //            City = "",
            //            State = "",
            //            Zip = "",
            //            HomePhone = "",
            //            Position = 0,
            //            //SignatureID = int.Parse(rdr["SignatureID"].ToString()),
            //            //Signature = (byte[])rdr["Signature"],
            //            UserCreated = "",
            //            DateCreated = DateTime.MinValue,
            //            ApplicationID = 0,
            //    });
            //}


            // load documents
            IEnumerable<IAppDocument> documents = this._AppDocumentRepository.GetAppDocuments(appID);

            foreach (IAppDocument doc in documents)
            {
                app.AddDocument(doc);
            }


            return app;
        }

        /// <summary>
        /// retrieves a collection of applications for a sales partner and 
        /// aplication template id if provided
        /// </summary>
        /// <param name="salesPartnerID">sales partner id</param>
        /// <param name="ApplicationTemplateID">template id</param>
        /// <returns>collection of applications</returns>
        public IEnumerable<Application> GetApplications(int salesPartnerID, int ApplicationTemplateID = 0)
        {
            return this._Repository.GetApplications(salesPartnerID, ApplicationTemplateID);
        }

        public void SaveApptoZeus(Application app)
        {
            this._Repository.SaveApptoZeus(app);
        }

    }
}
