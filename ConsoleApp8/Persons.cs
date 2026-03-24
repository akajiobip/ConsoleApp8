// Person class inherits from BaseClass
public class Person : BaseClass
{
    // Property to store the first name
    public string FirstName { get; set; }

    // Property to store the last name
    public string LastName { get; set; }

    // Constructor with optional parameters (default = empty string)
    public Person(string firstName = "", string lastName = "")
    {
        // Assign parameter values to properties
        FirstName = firstName;
        LastName = lastName;
    }

    // Override the IsValidated method from BaseClass
    public override bool IsValidated()
    {
        // If FirstName is null, set it to empty string
        if (FirstName == null)
        {
            FirstName = "";
        }

        // If LastName is null, set it to empty string
        if (LastName == null)
        {
            LastName = "";
        }

        // Check if both FirstName and LastName have values
        if (FirstName.Length > 0 && LastName.Length > 0)
        {
            return true; // Valid if both have text
        }

        // Otherwise return false
        return false;
    }
}