using Paysafe.Zeus3DE.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Zeus3DECaseNotes
{
    public class Zeus3DECaseNoteRepository<RZeus3DECaseNote> : BaseRepository<RZeus3DECaseNote>, IZeus3DECaseNoteRepository<RZeus3DECaseNote> where RZeus3DECaseNote : class, IZeus3DECaseNote, new()
    {
        public Zeus3DECaseNoteRepository(DbContext context)
            : base(context)
        {

        }

        public override void Add(RZeus3DECaseNote element)
        {
            base.Add(element);
            this._Context.SaveChanges();
        }

        public override void Update(RZeus3DECaseNote element)
        {
            this._DbSet.Attach(element);
            this._Context.Entry(element).Property(X => X.CaseNote).IsModified = true;           
            this._Context.SaveChanges();
        }
    }
}
