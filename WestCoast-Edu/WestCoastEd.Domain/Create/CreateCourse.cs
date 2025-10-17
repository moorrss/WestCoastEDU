

namespace WestCoastEd.Domain.Models
{
    public class CreateCourse
    {
        public Course Run(List<Course> courses, List<Teacher> teachers)
        {
            Console.Write("Kursnummer: ");
            string number = Console.ReadLine() ?? "";
            Console.Write("Titel: ");
            string title = Console.ReadLine() ?? "";

            if (courses.Exists(c => c.Titel.Equals(title, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Kursen finns redan!");
                return null!;
            }

            Console.Write("Startdatum (yyyy-mm-dd): ");
            DateTime start = DateTime.Parse(Console.ReadLine() ?? "");
            Console.Write("Slutdatum (yyyy-mm-dd): ");
            DateTime end = DateTime.Parse(Console.ReadLine() ?? "");
            Console.Write("Typ (1: Klassrum, 2: Distans): ");
            string type = Console.ReadLine() ?? "";

            Course course;

            if (type == "1")
            {
                Console.Write("Klassrum: ");
                string room = Console.ReadLine() ?? "";
                course = new OnSiteCourse(number, title, start, end, room);
            }
            else
            {
                Console.Write("Ditans: ");
                string platform = Console.ReadLine() ?? "";
                course = new OnlineCourse(number, title, start, end, platform);
            }


            if (teachers.Count > 0)
            {
                Console.WriteLine("Välj ansvarig lärare:");
                for (int i = 0; i < teachers.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {teachers[i].FirstName} {teachers[i].LastName}");
                }

                while (true)
                {
                    Console.WriteLine("Ange läare: ");
                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out int choice) && choice > 0 && choice <= teachers.Count)
                    {
                        course.ResponsibleTeacher = teachers[choice - 1];
                        Console.WriteLine($"Teacher {course.ResponsibleTeacher.FirstName} har blivit vald.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Testa igen, skriv en siffra från listan");
                    }
                }
            }

            Console.WriteLine($"Kurs {course.Titel} skapad!");
            return course;
        }
    }
}
