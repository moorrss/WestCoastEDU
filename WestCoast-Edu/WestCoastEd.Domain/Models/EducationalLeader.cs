namespace WestCoastEd.Domain;

using System.Text.Json.Serialization;

public class EducationalLeader : Teacher
{
    public DateTime EmploymentDate { get; set; }
    public EducationalLeader(string firstName, string lastName, string phone, string ssn, PostInfo postaddress,
    string knowledgeArea, DateTime employmentDate) : base(firstName, lastName, phone, ssn, postaddress, knowledgeArea)
    {
        EmploymentDate = employmentDate;
    }


    public override string ToString()
    {
        return $"Utbildnings Ledare: {base.ToString()},Anställningsdatum : {EmploymentDate:yyyy-MM-dd}";
    }

}
