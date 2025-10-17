using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace WestCoastEd.Domain.Create
{
    public class CreateAdmin
    {
        public Admin Run()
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

            var admin = new Admin(firstName, lastName, phone, ssn, new PostInfo(address, postcode, city), knowledge);



            Console.WriteLine($"Admin {admin.FirstName} {admin.LastName} registrerad!");
            return admin;
        }
    }
}