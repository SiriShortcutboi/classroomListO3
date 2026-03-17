using System;
					
public class Program
{
	public static void Main()
	{
		Console.WriteLine("Hello World");
	} //fixing this a little bit incase future me needs 
    // to use it. for the student class pretty sure look at 
    // the bottom not the comment block down there
}

public class Student
{
    string Name;
    string Grade;
}

// Define the following properties: Name, Grade;

/* public static string Student()
    {
        
    } */

    public class Studentbruh //new class gets curly braces, no activating ()
{
    public string Name {get; set;}

    public string Grade {get; set;}

    private bool IsActive {get; set;}

    //constructor looks like class declare without the word class
    public Client(string name, string email) //constructor
    {   //this is where objects are passed in for you to say
        //Name = name; or thisName = name 
        Name = name;
        Email = email;
        Id = Guid.NewGuid();
        CreatedOn = DateTime.Now;
        IsActive = true;
    }
