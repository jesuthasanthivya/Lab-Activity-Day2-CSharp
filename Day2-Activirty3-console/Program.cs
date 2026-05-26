namespace Day2_Activirty3_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter weight in Kg: ");
            double weight = double.Parse(Console.ReadLine());
            Console.WriteLine();

            Console.Write("Enter height in meters: ");
            double height = double.Parse(Console.ReadLine());

            double bmi = weight / height * height;
            Console.WriteLine($"your bmi: {bmi}");

            if (bmi < 19.5)
            {
                Console.WriteLine("Under Weiht!");
            }
            else if (bmi < 25)
            {
                Console.WriteLine("Normal Weight!");
            }

            else if (bmi < 50)
            {
                Console.WriteLine("Over Weight!");
            }
            else
            {
                Console.WriteLine("obesity");
            }
        }
    }
}
