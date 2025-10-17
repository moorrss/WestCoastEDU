
namespace WestCoastEd.Domain.Models
{
    public class CreateStudent
    {
        public Student Run()
        {
            Console.Write("Förnamn: ");
            string firstName = Console.ReadLine() ?? "";
            Console.Write("Efternamn: ");
            string lastName = Console.ReadLine() ?? "";
            Console.Write("Telefon: ");
            string phone = Console.ReadLine() ?? "";
            Console.Write("Personnummer: ");
            string ssn = Console.ReadLine() ?? "";
            Console.Write("Adress: ");
            string address = Console.ReadLine() ?? "";
            Console.Write("Postnummer: ");
            string postcode = Console.ReadLine() ?? "";
            Console.Write("Ort: ");
            string city = Console.ReadLine() ?? "";

            var student = new Student(firstName, lastName, phone, ssn, new PostInfo(address, postcode, city));

            Console.WriteLine($"Student {student.FirstName} {student.LastName} registrerad!");

            return student;
        }

    }
}