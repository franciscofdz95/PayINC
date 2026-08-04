using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Linq.Expressions;
using Paysafe.Zeus3DE.Util;
using System.Data.Entity.Infrastructure;

namespace Paysafe.Zeus3DE.Core
{
    public abstract class BaseRepository<TEntity> : IRepository<TEntity, object> where TEntity : class
    {
        #region Protected Methods
        public void RefreshDataSet()
        {
            try
            {
                foreach (var _entity in DAL.DBContext.ChangeTracker.Entries())
                {
                    _entity.Reload();
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("RefreshDataSet(): ", ex);
            }
        }

        protected static object GetValue(TEntity Obj, string PropertyName, TypeCode ReturnType)
        {
            object _return = Obj.GetType().GetProperty(PropertyName).GetValue(Obj);

            if (_return == null)
            {
                switch (ReturnType)
                {
                    case TypeCode.String:
                        _return = String.Empty;
                        break;
                    case TypeCode.Int32:
                        _return = 0;
                        break;
                    default:
                        _return = new object();
                        break;
                }
            }
            return _return;
        }

        protected static void SetValue<NewValueType>(TEntity Obj, string PropertyName, NewValueType NewValue)
        {
            Obj.GetType().GetProperty(PropertyName).SetValue(Obj, NewValue);
        }
        #endregion

        #region Methods

        public virtual bool Add(TEntity Obj)
        {
            DAL.pp.Log = s => Logging.Info("Before ADD " + s);
            bool _return = false;
            try
            {
                using (var dbContextTransaction = DAL.pp.BeginTransaction())
                {
                    try
                    {
                        DAL.DBContext.Entry(Obj).State = EntityState.Added;
                        _return = DAL.DBContext.SaveChanges() > 0 ? true : false; // SaveAsync().IsCompleted ? true : false; 
                    }
                    catch (Exception)
                    {
                        dbContextTransaction.Rollback();
                    }
                    finally
                    {
                        dbContextTransaction.Commit();
                    }
                }

                if (_return)
                    Logging.Info("DB Add() SUCCESS " + Obj.GetType().Name);
                else
                    Logging.Info("DB Add() Failed No Exception happened  " + Obj.GetType().Name);
            }
            catch (Exception ex)
            {
                Logging.Exception("Add()  " + Obj.GetType().Name, ex);
                _return = false;
            }
            finally
            {

            }
            return _return;
        }
        public virtual bool AddList(List<TEntity> ObjList)
        {
            bool _return = false;
            foreach (TEntity _obj in ObjList)
            {
                if (Add(_obj)) _return = true; else { _return = false; break; }
            }
            return _return;
        }
        public virtual bool Update(TEntity Obj, params Expression<Func<TEntity, object>>[] updatedProperties)
        {
            DAL.pp.Log = s => Logging.Info("Before UPDATE " + s);
            bool _return = false;
            try
            {
                using (var dbContextTransaction = DAL.pp.BeginTransaction())
                {
                    try
                    {
                        // RefreshDataSet();
                        DAL.DBContext.Entry(Obj).State = EntityState.Modified;
                        var dbEntityEntry = DAL.DBContext.Entry(Obj);
                        if (updatedProperties.Any())
                        {
                            foreach (var property in updatedProperties)
                            {
                                dbEntityEntry.Property(property).IsModified = true;
                            }
                        }
                        else
                        {
                            foreach (var property in dbEntityEntry.OriginalValues.PropertyNames)
                            {
                                var original = dbEntityEntry.OriginalValues.GetValue<object>(property);
                                var current = dbEntityEntry.CurrentValues.GetValue<object>(property);

                                if (property == "DateUpdated")
                                    dbEntityEntry.Property(property).CurrentValue = DateTime.Now;

                                if (original != null && !original.Equals(current) || property == "DateUpdated")
                                    dbEntityEntry.Property(property).IsModified = true;
                            }
                        }
                        _return = DAL.DBContext.SaveChanges() > 0 ? true : false;
                    }
                    catch (Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        Logging.Exception("Update()  " + Obj.GetType().Name, ex);
                        _return = false;
                    }
                    finally
                    {
                        dbContextTransaction.Commit();
                    }
                }
                if (_return)
                    Logging.Info("DB Update() SUCCESS " + Obj.GetType().Name);
                else
                    Logging.Info("DB Update() Failed No Exception happened  " + Obj.GetType().Name);
            }
            catch (Exception ex)
            {
                Logging.Exception("Update()  " + Obj.GetType().Name, ex);
                _return = false;
            }
            return _return;
        }
        public virtual bool UpdateList(List<TEntity> ObjList)
        {
            bool _return = false;
            foreach (TEntity _obj in ObjList)
            {
                if (Update(_obj)) _return = true; else { _return = false; break; }
            }
            return _return;
        }

        public virtual TEntity Find(object id)
        {
            TEntity _return = null;
            try
            {
                DAL.pp.Log = s => Logging.Info("Before Find " + s);
                RefreshDataSet();
                _return = DAL.DBContext.Set<TEntity>().Find(id);
                if (_return != null)
                    Logging.Info("DB Find() SUCCESS ");
                else
                    Logging.Info("DB Find() Failed No Exception happened ");
            }
            catch (Exception ex)
            {
                Logging.Exception("Find()  " + id, ex);
            }
            return _return;
        }


        public virtual IEnumerable<TEntity> Get(Expression<Func<TEntity, bool>> filter = null,
           Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
           string includeProperties = "")
        {
            DAL.pp.Log = s => Logging.Info("Before Get " + s);
            RefreshDataSet();
            IQueryable<TEntity> query = DAL.DBContext.Set<TEntity>(); //this._DbSet;
            try
            {
                if (filter != null)
                {
                    query = query.Where(filter);
                }

                foreach (var includeProperty in includeProperties.Split
                    (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("Get()  query ", ex);
            }
            return (orderBy != null) ? orderBy(query).ToList() : query.ToList();
        }

        #endregion
    }

}
