
namespace WestCoastEd.Domain.Models
{
    public class CreateTeacher
    {
        public Teacher Run()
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
            Console.Write("Kunskapsområde: ");
            string knowledge = Console.ReadLine() ?? "";

            var teacher = new Teacher(firstName, lastName, phone, ssn, new PostInfo(address, postcode, city), knowledge);



            Console.WriteLine($"Lärare {teacher.FirstName} {teacher.LastName} registrerad!");
            return teacher;
        }
    }
}