using System;

class Program
{
    static void Main(string[] args)
    {
        // Create Person with default values
        Person bob = new Person();
        Console.WriteLine(bob.IsValidated()); // Expected: False

        // Create Person with values
        Person kim = new Person("kim", "smith");
        Console.WriteLine(kim.IsValidated()); // Expected: True
    }
}