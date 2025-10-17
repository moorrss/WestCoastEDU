using WestCoastEd.Domain;
using WestCoastEd.Domain.Models;
using System.Text.Json;
using WestCoastEd.Domain.Create;

List<Student> students = Storage<Student>.ReadJson($"{Environment.CurrentDirectory}/Data/studentsInfo.json");
List<Teacher> teachers = Storage<Teacher>.ReadJson($"{Environment.CurrentDirectory}/Data/teachersInfo.json");
List<Course> courses = Storage<Course>.ReadJson($"{Environment.CurrentDirectory}/Data/coursesInfo.json");
List<EducationalLeader> educationalLeaders = Storage<EducationalLeader>.ReadJson($"{Environment.CurrentDirectory}/Data/educationallleadersInfo.json");
List<Admin> admin = Storage<Admin>.ReadJson($"{Environment.CurrentDirectory}/Data/adminsInfo.json");

bool running = true;

while (running)
{
    Console.WriteLine("\n--- Meny ---");
    Console.WriteLine("1. Skapa student");
    Console.WriteLine("2. Skapa lärare");
    Console.WriteLine("3. Skapa Utbildningsledare");
    Console.WriteLine("4. Skapa Admin");
    Console.WriteLine("5. Skapa kurs");
    Console.WriteLine("6. Lista kurser");
    Console.WriteLine("7. Lista studenter");
    Console.WriteLine("8. Lista Lärare");
    Console.WriteLine("9. Avsluta");

    Console.Write("Välj alternativ: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            var studentCreator = new CreateStudent();
            var student = studentCreator.Run();
            students.Add(student);
            Storage<Student>.WriteJson($"{Environment.CurrentDirectory}/Data/studentsInfo.json", students);
            break;
        case "2":
            var teacherCreator = new CreateTeacher();
            var teacher = teacherCreator.Run();
            teachers.Add(teacher);
            Storage<Teacher>.WriteJson($"{Environment.CurrentDirectory}/Data/teachersInfo.json", teachers);
            break;
        case "3":
            var educationallCreator = new CreateEduleader();
            var eduleader = educationallCreator.Run();
            teachers.Add(eduleader);
            Storage<EducationalLeader>.WriteJson($"{Environment.CurrentDirectory}/Data/educationallleadersInfo.json", educationalLeaders);
            break;
        case "4":
            var adminCreator = new CreateAdmin();
            var newAdmin = adminCreator.Run();
            admin.Add(newAdmin);
            Storage<Admin>.WriteJson($"{Environment.CurrentDirectory}/Data/adminsInfo.json", admin);
            break;
        case "5":
            var courseCreator = new CreateCourse();
            var course = courseCreator.Run(courses, teachers);
            if (course != null)
            {
                courses.Add(course);
            }
            Storage<Course>.WriteJson($"{Environment.CurrentDirectory}/Data/coursesInfo.json", courses);
            break;
        case "6":
            ListCourses();
            break;
        case "7":
            ListStudents();
            break;
        case "8":
            ListTeachers();
            break;
        case "9":
            running = false;
            break;
        default:
            Console.WriteLine("Ogiltigt val!");
            break;
    }
}

void ListCourses()
{
    if (courses.Count == 0)
    {
        Console.WriteLine("Inga kurser finns.");
        return;
    }

    foreach (var c in courses)
    {
        Console.WriteLine(c.ToString());
        c.ListStudent();
    }
}

void ListStudents()
{
    if (students.Count == 0)
    {
        Console.WriteLine("Inga studenter finns");
        return;
    }

    foreach (var s in students)
    {
        Console.WriteLine(s.ToString());
    }
}
void ListTeachers()
{
    if (teachers.Count == 0)
    {
        Console.WriteLine("Inga lärare finns");
        return;
    }

    foreach (var t in teachers)
    {
        Console.WriteLine(t.ToString());
    }
}


