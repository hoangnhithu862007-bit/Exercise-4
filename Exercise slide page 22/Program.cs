internal class program
{
   public static void Main()
    {
//1. Check whether a trianggle is Equilateral, Isosceles, Isosceles or Scalene
   Console.WriteLine("side 1:");
    int s1 = int.Parse(Console.ReadLine());
    Console.WriteLine("side 2:");
    int s2 = int.Parse(Console.ReadLine());
    Console.WriteLine("side 3:");
    int s3 = int.Parse(Console.ReadLine());
    if (s1 == s2 && s2 == s3)
    {
        Console.WriteLine("The triangle is Equilateral.");
    }
    else if (s1 == s2 || s2 == s3 || s1 == s3)
    {
        Console.WriteLine("The triangle is Isosceles.");
    }
    else
    {
        Console.WriteLine("The triangle is Scalene.");
 //2.Read 10 numbers and find their avergae and sum
     int sum = 0;
     for (int i = 0; i < 10; i++)
     {
     Console.WriteLine($"Number {i}:");
     sum + = int.Parse(Console.ReadLine());
     }
     Console.WriteLine($"Sum: {sum}, Average:{sum / 10.0} ");
 //3.Display the multiplication table of a given interger
     Console.WriteLine("Enter an integer:");
    int n = int.Parse(Console.ReadLine());
    for( int i = 1; i <= 10; i++ )
            {
    Console.WriteLine($"{n} x {i} = {n * i}");
            }
//4.Display a pattern like triangles with number 
     Console.WriteLine("Enter the number of rows:");
     int rows = int.Parse(Console.ReadLine());
            for (int i = 1; i <= rows; i++) {
                for (int j = 1; j <= i; j++)
                    Console.WriteLine($"{j} ");
                Console.WriteLine(); }
 //6.Dispaly the n terms of harmonic series and their sum . 1+1/2+ 1/3 + 1/4 + 1/5+... + 1/n terms
     Console.WriteLine("Enter the number of terms:");
     int n = int.Parse(Console.ReadLine());
     double sum = 0.0;
     for ( int i = 1; i <= n; i++)
            {
                sum += 1.0 / i;
            }
     Console.WriteLine( $" Sum of Harmonic series up to {n} terms: {sum}");
 //7. Find the 'perfect' numbers wthin a given number range
     Console.WriteLine("Range limit :");
     int limit = int.Parse(Console.ReadLine());
     for ( int num = 1; num <= limit; num++ ) {
          int sum = 0;
     for ( int i = 1; i < num; i++ ) {
                if (num % i == 0) { sum += i; }
     if (sum == num) { Console.WriteLine($"{num} is a perfect number."); }
//8. Determine whether a given is prime or not 
      Console.WriteLine ("Enter a number:");
      int n = int.Parse(Console.ReadLine());    
      bool isPrime = true;
      for ( int i = 2; i <= Math.Sqrt(n); i++ )
       { if (n % i == 0) { isPrime = false; break; }
       Console.WriteLine(isPrime ? $"{n} is a prime number." : $"{n} is not a prime number.");
       }
    }
