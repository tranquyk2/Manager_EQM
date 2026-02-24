namespace Manager_EQM.Models
{
    public class Jig
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Rack { get; set; } = string.Empty;  // A, B, C, D
        public int SubRack { get; set; }  // 1, 2, 3, 4
        public int Level { get; set; }  // 1, 2, 3, 4 (từ dưới lên)
        public string ImagePath { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
