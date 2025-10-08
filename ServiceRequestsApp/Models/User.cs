using System;
using System.Collections.Generic;

namespace ServiceRequestsApp.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public ICollection<RequestTicket> RequestTickets { get; set; }
    }
}
