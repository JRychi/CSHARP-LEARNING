Week1-Intro/HelloWorld.cs

using System;

class Program
{
    static void Main()
    {

        Console.WriteLine("Enter your name");  
        String name = Console.ReadLine(); //John Rey B. Lacrete

        Console.WriteLine("Enter your age"); 
        string age = Console.ReadLine(); //18

        Console.WriteLine("Enter school"); 
        string school = Console.ReadLine(); //The College of Mary Immaculate

        Console.WriteLine("Enter year and course"); 
        string course = Console.ReadLine(); //1st Year BSCS student.

        Console.WriteLine("Enter reason for picking course"); 
        String reason = Console.ReadLine(); //I want to pursue a career in cybersecurity and learn more about technology.

        Console.WriteLine("Enter school performance"); 
        String performance = Console.ReadLine(); //I consistently perform well in academics.

        Console.WriteLine("Enter strength");
        String strength = Console.ReadLine(); //I am disciplined and passionate about learning

        Console.WriteLine("Enter weakness");
        String weakness = Console.ReadLine(); //I sometimes struggle with time management because I like to perfect every task I do.

        Console.WriteLine("Enter goal");
        String goal = Console.ReadLine(); //I want to become a professional that can efficiently solve problems, adapts to challenges, and contributes meaningfully to the tech industry.

        Console.WriteLine("Enter Oath");
        String oath = Console.ReadLine(); //I will stay focused, curious, and determined in everything I do.

        Console.WriteLine(); //space before the output

        Console.WriteLine(
           "Hello, my name is " + name + " and I'm " + age + " years old. " +
           "I'm currently studying at " + school + " as a " + course +
           " I chose this course because " + reason +
           performance+ " Furthermore, " + strength + ". However, I acknowledge that " + weakness +
           " Despite my challenges, I remain committed to achieving my goal: " + goal +
           " As a promise to myself, I live by this oath: " + oath);

    }
}
