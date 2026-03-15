namespace DapperLibrary.Entities
{
    public class Visitor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateTime BirthDate { get; set; }

        public Passport Passport { get; set; } = null!;

        public override string ToString()
        {
            return $"{FullName} -- {PhoneNumber} -- {BirthDate:d} -- {Passport.PassportNumber}";
        }
    }
}
