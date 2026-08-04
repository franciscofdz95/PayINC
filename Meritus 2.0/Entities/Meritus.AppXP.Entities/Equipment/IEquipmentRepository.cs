using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Equipment
{
    /// <summary>
    /// interface for equipment CRUD methods. equipment repository classes must inherit from this interface
    /// and implement all of its methods
    /// </summary>
    public interface IEquipmentRepository
    {
        /// <summary>
        /// save equipment to the database
        /// </summary>
        /// <param name="equipment">equipment to be saved</param>
        void SaveEquipment(AppEquipment equipment);

        /// <summary>
        /// get equipment for application from the database. this will instantiate an
        /// equipment object and set it's properties accordingly
        /// </summary>
        /// <param name="appID">application equipment is associated with</param>
        /// <returns></returns>
        AppEquipment GetEquipment(Application app);

        AppEquipment GetBankEquipment(BankApplication app);

    }
}
