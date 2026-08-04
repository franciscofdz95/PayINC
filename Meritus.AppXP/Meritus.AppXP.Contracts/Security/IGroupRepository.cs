using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// interface for group CRUD methods. group repository classes must inherit from this interface
    /// and implement all of its methods 
    /// </summary>
    public interface IGroupRepository
    {
        /// <summary>
        /// saves group to the database
        /// </summary>
        /// <param name="group">group to be saved</param>
        void SaveGroup(IGroup group);

        /// <summary>
        /// retrieves all groups from the database
        /// </summary>
        /// <returns>collection of groups</returns>
        IEnumerable<IGroup> GetAllGroups();

        /// <summary>
        /// retrieves group from database
        /// </summary>
        /// <param name="groupUID">group unique identifier</param>
        /// <returns>group</returns>
        IGroup GetGroup(Guid groupUID);
    }
}
