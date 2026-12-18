namespace Domain.Entities
{
    public class Movement
    {
        public long Id { get; set; }
        public string Course { get; set; }
        public long MoveNumber { get; set; }
        public DateTime MoveDate { get; set; }
        public long OrderId { get; set; }
        public long StudentId { get; set; }

        public Student? Student { get; set; }
        public Order? Order { get; set; }
    }
}
