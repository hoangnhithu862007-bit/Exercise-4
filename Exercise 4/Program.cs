//Bài tập slide trang 9
using System.ComponentModel.Design;

internal class program
{
    static void Main(string[] args)
    {

 //1.Takes two numbers as input and performs an operation ( =, -, *, x, /) on them and displays the result of that operation
        Console.WriteLine("Enter the first number:");
        double num1 = Convert.ToDouble(Console.ReadLine());                     
        Console.WriteLine("Enter the second number:");
        double num2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the operation (+, -, *, /):");
        char operation = Console.ReadLine()[0];
        Console.WriteLine();
        if (operation == '+') ;
        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        else if (operation == '-') ;
        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
        else if (operation == '*') ;
        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
        else if (operation == '/') ;
        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
         else
        {
            Console.WriteLine("Invalid operation.");
        }
//2. Display certain values of the function x= y^2+2y+1 ( using integer numbers for y , ranging from - 5 to + 5)

        Console.WriteLine("y\t\tx");
        for (int y = -5; y <= 5; y++)
            int x = y * y + 2 * y + 1;
            Console.WriteLine($"{y}\t\t{x}");
//3. Takes distance and time ( hours, minutes, seconds) as input and displays the speed in kilometers per hour (km/h) and miles per hour ( miles/h)
     Console.WriteLine("Input distance ( meters):");
         double distance = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter time (hours):");
        double hours = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter time (minutes):");
        double minutes = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter time (seconds):");
        double seconds = Convert.ToDouble(Console.ReadLine());
        double totalHours = hours + (minutes / 60) + (seconds / 3600);
        double speedKmh = (distance / 1000) / totalHours;
        double speedMph = speedKmh * 0.621371;
        Console.WriteLine($"Speed: {speedKmh} km/h");
        Console.WriteLine($"Speed: {speedMph} miles/h");
//4. Takes the radius of s sphere as input and calculates and displays the surface and volume of the sphere . V = 4/3* π * r^3
        Console.WriteLine("Enter the radius of the sphere:");
        double radius = Convert.ToDouble(Console.ReadLine());
        double volume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        double surfaceArea = 4 * Math.PI * Math.Pow(radius, 2);
        Console.WriteLine($"Volume of the sphere: {volume}");
        Console.WriteLine($"Surface area of the sphere: {surfaceArea}");
//5. Takes a character as input and checks if it is a vowel, a digit , or any other symbol.
        Console.WriteLine(" Enter a character : ");
        char symbol = Console.ReadKey().KeyChar;
        Console.WriteLine();
        if ( Char.IsDigit(symbol))
            Console.WriteLine(" It's a digit.");
        else if ( "aeiuAEIOU" .Contains(symbol))
            Console.WriteLine(" It's a vowel.");
        else
            Console.WriteLine(" It's another symbol.");
    }
}