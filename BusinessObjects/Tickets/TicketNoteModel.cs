using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Tickets
{
    public class TicketNoteModel
    {
        public string TicketID { get; set; }
        public string NoteID { get; set; }
        public string Subject { get; set; }
        public string Notes { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserCreated { get; set; }

        public TicketNoteModel(TicketNotes ticket)
        {
            TicketID = ticket.TicketID;
            NoteID = ticket.TicketNotesID;
            Subject = ticket.MerchantNoteSubject;
            Notes = ticket.Description;
            DateCreated = ticket.DateCreated;
            UserCreated = ticket.UserCreated;
        }
    }
}