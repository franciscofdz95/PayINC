using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.GroupFields;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Equipment
{
    public class EquipmentService
    {

        protected IEquipmentRepository _Repository = null;
        

        protected ILogging _Log = new Log();

        public EquipmentService(IEquipmentRepository repository)
        {
            this._Repository = repository;
        }

        public EquipmentService(IEquipmentRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void SaveEquipment(AppEquipment et)
        {
            try
            {
                //validate equipment
                et.Validate();

                //save equipmentment values
                this._Repository.SaveEquipment(et);
            }
            catch (EquipmentException ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// Gets an Empty Equipment object with the GroupField structure instantiated.
        /// </summary>
        /// <returns></returns>
        public AppEquipment GetBankAppEquipment(BankApplication app)
        {
            // necessary, normally the query would return duplicates because it joins on the assoc, but we don't want that for this query.
            // we just want all the questions regardless of association. so we just group by the fieldpropertyname and take the first one.
            return this._Repository.GetBankEquipment(app);

        }

        public AppEquipment GetEquipment(Application app)
        {
            return this._Repository.GetEquipment(app);
        }
    }
}
