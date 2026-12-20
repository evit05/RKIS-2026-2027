class Profile
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public int BirthYear { get; private set; }

    public Profile(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public string GetInfo()
    {
        return $"{FirstName} {LastName}, возраст {GetAge()}";
    }

    private int GetAge()
    {
        return DateTime.Now.Year - BirthYear;
    }
}
