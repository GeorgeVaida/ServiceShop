namespace ServiceShop.Models
{
    public class Device
    {
        public int ID { get; set; }
        public string ModelName { get; set; }
        public string SerialNumber { get; set; }


        // Category 
        public int CategoryID { get; set; }
        public Category? Category { get; set; }



        // Customer
        public int CustomerID { get; set; }
        public Customer? Customer { get; set; }
    }
}
