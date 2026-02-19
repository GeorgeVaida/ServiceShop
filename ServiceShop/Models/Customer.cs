namespace ServiceShop.Models
{
    public class Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }



        // Devices
        public ICollection<Device>? Devices { get; set; }
    }
}
