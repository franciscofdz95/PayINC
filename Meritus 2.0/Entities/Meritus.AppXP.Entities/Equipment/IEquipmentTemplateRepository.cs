using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Equipment
{
    /// <summary>
    /// interface for equipment template CRUD methods. equipment template repository classes 
    /// must inherit from this interface and implement all of its methods 
    /// </summary>
    public interface IEquipmentTemplateRepository
    {
        /// <summary>
        /// save equipment template to database
        /// </summary>
        /// <param name="template">equipment template to be saved</param>
        void SaveEquipmentTemplate(EquipmentTemplate template);

        /// <summary>
        /// retrieve equipment template from database
        /// </summary>
        /// <param name="feeTemplateID">equipment template id</param>
        /// <returns>equipment template object</returns>
        EquipmentTemplate GetEquipmentTemplate(int salesPartnerID, int equipmentTemplateID);

        /// <summary>
        /// retrieves a collection of equipment templates for a sales partner
        /// </summary>
        /// <param name="salesPartnerID">sales partner id</param>
        /// <returns>collection of equipment templates</returns>
        IEnumerable<EquipmentTemplate> GetEquipmentTemplates(int salesPartnerID);

        
    }
}
