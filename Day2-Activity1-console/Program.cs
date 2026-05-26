namespace Day2_Activity1_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            if(age>=18)
            {
                Console.WriteLine("you are eligible to vote!");
            }
            else
            {
                Console.WriteLine("you are not eligible to vote!");
            }
        }
    }
}
