using Paysafe.Zeus3DE.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Zeus3DECaseActions
{
    public class Zeus3DECaseActionRepository<RZeus3DECaseAction> : BaseRepository<RZeus3DECaseAction>, IZeus3DECaseActionRepository<RZeus3DECaseAction> where RZeus3DECaseAction : class, IZeus3DECaseAction, new()
    {
        public Zeus3DECaseActionRepository(DbContext context)
            : base(context)
        {

        }

        public override void Add(RZeus3DECaseAction element)
        {
            base.Add(element);
            this._Context.SaveChanges();
        }

        public override void Update(RZeus3DECaseAction element)
        {
            this._DbSet.Attach(element);
            this._Context.Entry(element).Property(X => X.CaseAction).IsModified = true;           
            this._Context.SaveChanges();
        }
    }
}
