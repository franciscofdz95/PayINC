using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.GroupFields;
using Meritus.Logging;

namespace Meritus.AppXP.Equipment
{
    public class EquipmentTemplateService
    {
        protected IEquipmentTemplateRepository _TemplateRepository;
        

        protected ILogging _Log = new Log();

        public EquipmentTemplateService(IEquipmentTemplateRepository repository)
        {
            this._TemplateRepository = repository;
     
        }

        public EquipmentTemplateService(IEquipmentTemplateRepository repository, ILogging log)
        {
            this._Log = log;
            this._TemplateRepository = repository;
        }

        public EquipmentTemplate GetEquipmentTemplate(int salesPartnerID, int EquipmentTemplateID)
        {
            this._Log.InfoFormat("I'm logging Equipment Template ID {0} in AppTemplateService", EquipmentTemplateID);

            return this._TemplateRepository.GetEquipmentTemplate(salesPartnerID, EquipmentTemplateID);
        }

        public IEnumerable<EquipmentTemplate> GetEquipmentTemplates(int salesPartnerID)
        {
            return this._TemplateRepository.GetEquipmentTemplates(salesPartnerID);
        }

        public void SaveEquipmentTemplate(EquipmentTemplate template)
        {
            try
            {
                //validate equipment template
                template.Validate();

                //save equipment template
                this._TemplateRepository.SaveEquipmentTemplate(template);
            }
            catch (EquipmentTemplateException ex)
            {
                throw ex;
            }
        }
    }
}
