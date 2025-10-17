namespace WestCoastEd.Domain;

public class Student : Person
{
    public Student(string firstName, string lastName, string phone, string ssn,
     PostInfo postaddress) : base(firstName, lastName, phone, ssn)
    {
    }
    public override string ToString()
    {
        return $"Studerande: {base.ToString()}";
    }



}
