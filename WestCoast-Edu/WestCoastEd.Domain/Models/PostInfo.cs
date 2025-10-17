namespace WestCoastEd.Domain;

public class PostInfo(string address, string postcode, string city)
{

    public string Address { get; set; } = address;
    public string PostCode { get; set; } = postcode;
    public string City { get; set; } = city;

    public override string ToString()
    {
        return $"{Address}, {PostCode}, {City}";
    }

}
