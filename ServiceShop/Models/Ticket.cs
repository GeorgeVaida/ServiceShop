namespace ServiceShop.Models
{
    public class Ticket
    {
        public int ID { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        


        // Device
        public int DeviceID { get; set; }
        public Device? Device { get; set; }



        // M:M
        public ICollection<TicketData> TicketDatas { get; set; } = new List<TicketData>();
    }
}
