namespace ServiceShop.Models
{
    public class Category
    {
        public int ID { get; set; }
        public string Name { get; set; }


        // Devices
        public ICollection<Device>? Devices { get; set; }
    }
}
