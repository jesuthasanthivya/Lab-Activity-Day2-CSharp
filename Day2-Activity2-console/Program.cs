namespace day2_Activity2_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the student score (0-100): ");
            int score = int.Parse(Console.ReadLine());

            if (score < 0 || score > 100)
            {
                Console.WriteLine("Invalid input scores below 0 or above 100)");
            }
            else if (score >= 90)
            {
                Console.WriteLine("Grade:A");
            }
            else if(score >= 80)
            {
                Console.WriteLine("Grade:B");
            }
            else if (score >= 70)
            {
                Console.WriteLine("Grade:C");
            }
            else if (score >=60)
            {
                Console.WriteLine("Grade:S");
            }
            else
            {
                Console.WriteLine("grade:F");
            }

            

        }
    }
}
