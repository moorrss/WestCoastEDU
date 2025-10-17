using System.Text.Json.Serialization;
namespace WestCoastEd.Domain;

public class Admin : EducationalLeader
{
    public Admin(string firstName, string lastName, string phone, string ssn,
     PostInfo postaddress, string knowledgeArea) : base(firstName, lastName, phone, ssn, postaddress, knowledgeArea, DateTime.Now)
    {
    }
    public override string ToString()
    {
        return $"Admin: {base.ToString()}";
    }
}
