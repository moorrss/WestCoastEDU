using WestCoastEd.Domain.Interfaces;

namespace WestCoastEd.Domain
{
    public class Person : IPerson
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; } = "";
        public string Ssn { get; set; }
        public PostInfo? PostAddress { get; set; }

        public Person(string firstName, string lastName, string ssn, string Phone)
        {
            FirstName = firstName;
            LastName = lastName;
            Ssn = ssn;
            Phone = "";
            PostAddress = PostAddress;
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public override string ToString()
        {
            return $"{GetFullName()} ,Personnummer: {Ssn}, {PostAddress}";
        }
    }
}