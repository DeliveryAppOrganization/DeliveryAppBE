namespace Delivery.Model.DTO
{
    public class OrderDTO
    {
        public int id { get; set; }
        public string number { get; set; } = null!;
        public bool confirmed { get; set; }
        public string? details { get; set; }
    }
}
