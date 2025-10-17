namespace WestCoastEd.Domain;

public class Teacher : Person
{
    public string KnowledgeArea { get; set; }
    public List<Course> CoursesManager { get; set; } = [];
    public Teacher(string firstName, string lastName, string phone, string ssn,
     PostInfo postaddress, string knowledgeArea) : base(firstName, lastName, phone, ssn)
    {
        KnowledgeArea = knowledgeArea;
    }


    public void AddCourse(Course course)
    {

        if (CoursesManager.Contains(course))
        {
            CoursesManager.Add(course);
        }

    }

    public override string ToString()
    {
        string course = CoursesManager.Count > 0
            ? string.Join(", ", CoursesManager)
            : "Inga kurser";

        return $"Lärare: {base.ToString()}, Kunskapsområde: {KnowledgeArea}, Kurser: {course}";
    }
}

