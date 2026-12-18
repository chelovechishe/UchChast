namespace Domain.Entities
{
    public class DemonstrationExam
    {
        public long Id { get; set; }
        public DateTime? Date { get; set; }
        public int? GradeId { get; set; }
        public DateTime? ProtocolDate { get; set; }
        public string? ProtocolNumber { get; set; }
        public string? Qualification {  get; set; }

        public Grade? Grade { get; set; }
        public Total? Total { get; set; }
    }
}
