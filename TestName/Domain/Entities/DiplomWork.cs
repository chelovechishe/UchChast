namespace Domain.Entities
{
    public class DiplomWork
    {
        public long Id { get; set; }
        public string? Theme { get; set; }
        public int? GradeId { get; set; }
        public DateTime? ProtocolDate { get; set; }
        public string? ProtocolNumber { get; set; }
        
        public Grade? Grade { get; set; }
        public Total? Total { get; set; }
    }
}
