using System;
using System.Collections.Generic;
using System.Text;
using TicketReservation;

namespace Tickets
{
    public class Ticket
    {
        public int Id { get; set; }
        public string EventName { get; set; }
        public string CustomerName { get; set; }
        public int SeatCount { get; set; }
        public TicketStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
