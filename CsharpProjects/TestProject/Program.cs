using System;

class Program
{
    static void Main()
    {
        // initialize variables - graded assignments 
        int currentAssignments = 5;

        int sophia1 = 93;
        int sophia2 = 87;
        int sophia3 = 98;
        int sophia4 = 95;
        int sophia5 = 100;

        decimal sophia = (decimal)(sophia1 + sophia2 + sophia3 + sophia4 + sophia5)
                          / currentAssignments;

        Console.Write("Students\t");
        Console.WriteLine("Grade");
        Console.Write("Sophia\t");
        Console.WriteLine($"\t{sophia}\tA");

        Random dice = new Random();
        int roll = dice.Next(1, 7);
        Console.WriteLine(roll);
    }
}
