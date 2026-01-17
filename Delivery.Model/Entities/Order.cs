namespace Delivery.Model.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;
        public string Number { get; set; } = null!;
        public bool Confirmed { get; set; } = false;
        public string Details { get; set; } = "";
        public string Address { get; set; } = "";

    }
}
