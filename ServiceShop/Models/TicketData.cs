namespace ServiceShop.Models
{
    public class TicketData
    {
        
        public int ServiceID { get; set; }
        public Service? Service { get; set; }



        public int TicketID { get; set; }
       public Ticket? Ticket { get; set; }
    }
}
