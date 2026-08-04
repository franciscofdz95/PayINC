using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Questions
{
    public interface IQuestionRepository
    {
        /// <summary>
        /// save Question to the database
        /// </summary>
        /// <param name="Question">Question to be saved</param>
        void SaveQuestion(AppQuestion Question);

        /// <summary>
        /// get Question for application from the database. this will instantiate an
        /// Question object and set it's properties accordingly
        /// </summary>
        /// <param name="appID">application ID Question is associated with</param>
        /// <returns></returns>
        AppQuestion GetQuestion(Application app);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bankApp"></param>
        /// <returns></returns>
        AppQuestion GetBankAppQuestion(BankApplication bankApp);
    }
}
