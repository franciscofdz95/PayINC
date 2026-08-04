using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.GroupFields;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{

    public class QuestionService
    {
        protected IQuestionRepository _Repository = null;


        protected ILogging _Log = new Log();

        public QuestionService(IQuestionRepository repository)
        {
            this._Repository = repository;
            
        }

        public QuestionService(IQuestionRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void SaveQuestion(AppQuestion et)
        {
            try
            {
                //validate Question
                et.Validate();

                //save Questionment values
                this._Repository.SaveQuestion(et);
            }
            catch (QuestionException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets an Empty Question object with the GroupField structure instantiated.
        /// </summary>
        /// <returns></returns>
        public AppQuestion GetBankAppQuestion(BankApplication bankApp)
        {
            return this._Repository.GetBankAppQuestion(bankApp);
        }

        public AppQuestion GetQuestion(Application app)
        {
            return this._Repository.GetQuestion(app);
        }
    }
}
