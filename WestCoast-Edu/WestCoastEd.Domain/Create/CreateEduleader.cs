using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WestCoastEd.Domain.Create
{
    public class CreateEduleader
    {
        public EducationalLeader Run()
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
            DateTime employmentDate = DateTime.Now;
            Console.WriteLine($"Anställningsdatum: {employmentDate:d}");

            var eduleader = new EducationalLeader(firstName, lastName, phone, ssn, new PostInfo(address, postcode, city), knowledge, employmentDate);



            Console.WriteLine($"Utbildningsledare {eduleader.FirstName} {eduleader.LastName} registrerad!");
            return eduleader;
        }
    }
}