using System;
namespace BasicProgramming;

// PascalCase < Naming Convention
class Program
{   

    static string FullName(string firstName, string lastName)
    {
        var name = firstName + " " + lastName;
        return name;
    }

    static void Main(string[] args)
    {
        var age = 21;
        var name = "Muhammad Yusuf Arandy";

        age = 22;

        Console.WriteLine("Name: " + FullName("Muhammad", "Yusuf Arandy"));
        Console.WriteLine("Age: " + age);
        
        if (age > 30)
        {
            Console.WriteLine("Expired");
        }
        else if(age > 18) 
        {
            Console.WriteLine("");
        }
        else
        {
            Console.WriteLine("Yo");
        }

        // switch (age) 
        // {
        //     case 20:
        //         break;
        //     case 30:
        //         break;
        // }

        for(int i = 1; i <= 10; i++)
        {
            if(i%2 != 0)
            Console.WriteLine(i);
        }
    }
}

