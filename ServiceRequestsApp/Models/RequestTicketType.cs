using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceRequestsApp.Models
{
    public class RequestTicketType
    {
        [Key]
        public int TypeID { get; set; }
        public required string TypeName { get; set; }
        public required ICollection<RequestTicket> RequestTickets { get; set; }
    }
}
