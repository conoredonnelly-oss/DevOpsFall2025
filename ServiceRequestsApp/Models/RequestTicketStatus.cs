using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceRequestsApp.Models
{
    public class RequestTicketStatus
    {
        [Key]
        public int StatusID { get; set; }
        public required string StatusName { get; set; }
        public required ICollection<RequestTicket> RequestTickets { get; set; }
    }
}
