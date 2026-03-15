namespace DapperLibrary.Entities
{
    public class Passport
    {
        public int Id { get; set; }
        public string PassportNumber { get; set; } = null!;
        public int VisitorId { get; set; }
    }
}