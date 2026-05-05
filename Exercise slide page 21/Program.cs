using System.ComponentModel.Design;

internal class program
{
    public static void Main()
    {
//1.Check whether a given number is even or odd
        Console.WriteLine("Enter a number:");
        int number = int.Parse(Console.ReadLine());
        if (number % 2 == 0)
        {
            Console.WriteLine($"{number} is an even number.");
        }
        else
        {
            Console.WriteLine($"{number} is an odd number.");
        }
//2.Find the largest of three numbers
    int a = int.Parse(Console.ReadLine());
    int b = int.Parse(Console.ReadLine());
    int c = int.Parse(Console.ReadLine());
    int max = a;
    if ( b> max) { max = b; } 
    if (c > max) { max = c; }
    Console.WriteLine($"The largest number is: {max}");
//3.Accept a coordinate point in an XY coordinate system and determine in which quadrant the coordinate point lies
    Console.WriteLine ("Enter the X coordinate:");
    int x = int.Parse(Console.ReadLine());
    Console.WriteLine ("Enter the Y coordinate:");
    int y = int.Parse(Console.ReadLine());
    if (x > 0 && y > 0)
    {
        Console.WriteLine("The point is in the first quadrant.");
    }
    else if (x < 0 && y > 0)
    {
        Console.WriteLine("The point is in the second quadrant.");
    }
    else if (x < 0 && y < 0)
    {
        Console.WriteLine("The point is in the third quadrant.");
    }
    else if (x > 0 && y < 0)
    {
        Console.WriteLine("The point is in the fourth quadrant.");
    else
     Console.WriteLine(" The Ponit lies on the axis.");

        }
}