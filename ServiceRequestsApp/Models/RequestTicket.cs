using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceRequestsApp.Models
{

    public class RequestTicket
    {
        [Key]
        public int TicketID { get; set; }
        public int UserID { get; set; }
        public int TypeID { get; set; }
        public int StatusID { get; set; }
        public required string Description { get; set; }
        public DateTime CreatedDate { get; set; }

        public required User User { get; set; }
        public required RequestTicketType RequestTicketType { get; set; }
        public required RequestTicketStatus RequestTicketStatus { get; set; }
    }
}
