using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Core
{
    /// <summary>
    /// defines a repo with basic DAO methods for a generic object
    /// </summary>
    /// <typeparam name="T">object DAO is to be performed on</typeparam>
    /// <typeparam name="TKey">defines object id data type</typeparam>
    public interface IRepository<T, in TKey>
    {
        /// <summary>
        /// insert object to database
        /// </summary>
        /// <param name="element">object to be inserted</param>
        bool Add(T element);
        bool AddList(List<T> elementList);
        /// <summary>
        /// update object
        /// </summary>
        /// <param name="element">object to be updated</param>
        bool Update(T element, params Expression<Func<T, object>>[] updatedProperties);
        bool UpdateList(List<T> elementList);
        /// <summary>
        /// find object by id
        /// </summary>
        /// <param name="id">id of object to be retrieved</param>
        /// <returns>object to be returned</returns>
        T Find(TKey id);

        IEnumerable<T> Get(Expression<Func<T, bool>> filter = null,
           Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
           string includeProperties = "");
    }

}
