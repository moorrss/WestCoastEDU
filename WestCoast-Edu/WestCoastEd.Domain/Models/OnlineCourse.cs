

namespace WestCoastEd.Domain;

public class OnlineCourse : Course
{
    public string OnlinePlatform { get; set; }
    public OnlineCourse(string courseNumber, string titel, DateTime startDate,
     DateTime endDate, string onlinePlatform) : base(courseNumber, titel, startDate, endDate)
    {
        OnlinePlatform = onlinePlatform;
    }

    public override string ToString()
    {
        return base.ToString() + $"{OnlinePlatform}";
    }
}
