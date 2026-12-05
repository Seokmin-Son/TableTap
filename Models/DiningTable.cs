namespace TableTap.Models
{
    public class DiningTable
    {
        public int Id { get; set; }

        public int TableNumber { get; set; }

        public int Capacity { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}