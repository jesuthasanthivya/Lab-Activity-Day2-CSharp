namespace Day2_Activity6_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter year: ");
            int year=int.Parse(Console.ReadLine());

            if ((year % 4==0 && year % 100!=0)||(year %400==0))
            {
                Console.WriteLine("It is a leap year!");
            }
            else
            {
                Console.WriteLine("Is not a leap year!");
            }
        }
    }
}
