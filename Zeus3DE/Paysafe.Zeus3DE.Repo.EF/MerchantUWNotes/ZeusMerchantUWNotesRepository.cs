using Paysafe.Zeus3DE.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Paysafe.Zeus3DE.MerchantUWNotes
{
    public class ZeusMerchantUWNotesRepository<RZeusMerchantUWNotes> : BaseRepository<RZeusMerchantUWNotes>, IZeusMerchantUWNotesRepository<RZeusMerchantUWNotes> where RZeusMerchantUWNotes : class, IZeusMerchantUWNotes, new()
    {
        public ZeusMerchantUWNotesRepository(DbContext context)
            : base(context)
        {

        }

        public override void Add(RZeusMerchantUWNotes element)
        {
            base.Add(element);
            this._Context.SaveChanges();
        }

        public void GetMerchantUWNotesByAppUID(Guid merchantAppUID, string caseNote)
        {
            IEnumerable<RZeusMerchantUWNotes> zeusMerchantUWNotes = this.Get(RZeusMerchantUWNotes => RZeusMerchantUWNotes.MerchantAppUID == merchantAppUID);

            zeusMerchantUWNotes.FirstOrDefault().Notes += Environment.NewLine + caseNote;
            UpdateMerchantUWNotes(zeusMerchantUWNotes.FirstOrDefault());
        }

        public void UpdateMerchantUWNotes(RZeusMerchantUWNotes element)
        {
            this._DbSet.Attach(element);
            this._Context.Entry(element).Property(X => X.Notes).IsModified = true;
            this._Context.SaveChanges();
        }
    }
}
