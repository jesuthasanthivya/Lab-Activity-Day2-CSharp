namespace Day2_Activity5_console
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double basePrice = 12.50;
            double finalprice = basePrice;

            Console.Write("Enter your age: ");
            int age=int.Parse(Console.ReadLine());

            Console.Write("are you a student? (yes/no): ");
            string student=Console.ReadLine();

            if (age <=12 || age>=60)
            {
                finalprice = basePrice * 0.5;
                Console.WriteLine("50 % discount applied for child/senior");
            }

            else if (student=="yes")
            {
                finalprice = basePrice * 0.75;
                Console.WriteLine("25% discount applide");
            }

            else
            {
                Console.WriteLine("No Discount Applied");
            }

            Console.WriteLine($"finalTicketPrice:{finalprice}");
        }
    }
}
