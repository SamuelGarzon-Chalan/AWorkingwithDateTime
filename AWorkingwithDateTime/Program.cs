using System.Security.Cryptography.X509Certificates;

public class program
{
   static void Main(string[] args)
   {
        Console.WriteLine("Enter your day like monday ");
        string day = Console.ReadLine();
        Console.WriteLine("Write a day of the week");
        int dayOfWeek = int.Parse(Console.ReadLine());
        Console.WriteLine("Write a month");
        int month = int.Parse(Console.ReadLine());
        Console.WriteLine("Write a year");
        int year = int.Parse(Console.ReadLine());
        Console.WriteLine($"you entered :{day} {dayOfWeek} , {month}, {year}");
        DateTime date = new DateTime(year, month, dayOfWeek);
        DateTime now = DateTime.Now;
      TimeSpan difference = now - date;
      Console.WriteLine($"Difference in days: {Math.Abs(difference.Days)}");
    }
}