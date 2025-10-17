using System;

namespace WestCoastEd.Domain.Interfaces
{
    public interface IPerson
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string Phone { get; set; }

        string GetFullName();

    }
}