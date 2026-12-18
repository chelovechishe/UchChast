namespace Domain.Entities
{
    public class Order
    {
        public long Id { get; set; }
        public string Name { get; set; }

        public IEnumerable<Movement>? Movements { get; set; }
    }
}
