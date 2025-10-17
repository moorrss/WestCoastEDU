namespace WestCoastEd.Domain;

public class OnSiteCourse : Course
{
    public string ClassroomLocation { get; set; }
    public OnSiteCourse(string courseNumber, string titel, DateTime startDate, DateTime endDate,
    string classroomLocation) : base(courseNumber, titel, startDate, endDate)
    {
        ClassroomLocation = classroomLocation;
    }

    public override string ToString()
    {
        return base.ToString() + $", Klassrum: {ClassroomLocation}";
    }
}
