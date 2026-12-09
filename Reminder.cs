namespace Krulos
{
    public class Reminder
    {
        public string Type { get; set; }
        public string PhoneNumber { get; set; }   // used when Type == "Call"
        public string TicketNumber { get; set; }  // used when Type == "Ticket"
        public string Notes { get; set; }
        public DateTime DueTime { get; set; }

        // The type-specific detail, handy for the list and the popup
        public string Reference
        {
            get
            {
                if (Type == "Call") return PhoneNumber ?? "";
                if (Type == "Ticket") return TicketNumber ?? "";
                return "";
            }
        }
    }
}
