namespace DeliveryServiceApp.Models
{
    public class Courier
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Vehicle { get; set; } = "";
        public bool IsAvailable { get; set; }
    }
}