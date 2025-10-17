namespace WestCoastEd.Domain;

public class Course
{
    public string CourseNumber { get; set; }
    public string Titel { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<Student> Students { get; set; } = [];
    public Teacher? ResponsibleTeacher { get; set; }

    public int DurationDays => (EndDate - StartDate).Days;
    public Course(string courseNumber, string titel, DateTime startDate, DateTime endDate)
    {
        CourseNumber = courseNumber;
        Titel = titel;
        StartDate = startDate;
        EndDate = endDate;
    }

    public void AddStudent(Student student)
    {
        if (!Students.Contains(student))
        {
            Students.Add(student);
        }
    }

    public void RemoveStudent(Student student)
    {
        Students.Remove(student);
    }

    public void ListStudent()
    {
        if (Students.Count == 0)
        {
            Console.WriteLine("Inga studenter registrerade");
            return;
        }
        foreach (var s in Students)
        {
            Console.WriteLine($" {s.FirstName} {s.LastName}");
        }
    }

    public override string ToString()
    {
        string teacherInfo = ResponsibleTeacher != null ? ResponsibleTeacher.FirstName + " " + ResponsibleTeacher.LastName : "Ingen ansvarig lärare";
        return $"{CourseNumber}: {Titel} ({DurationDays} dagar), Lärare: {teacherInfo}, Studenter: {Students.Count}";
    }
}
