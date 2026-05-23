namespace Four_seasons___De_4_aarstider
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Indtast måned: ");
            string month = Console.ReadLine().ToLower();
            while (month!="stop")
            {                
                Console.WriteLine(SeasonCalculator.GetSeason(month));
                Console.Write("\nIndtast måned, eller skriv stop ");
                month = Console.ReadLine().ToLower();
            }
           
        }
    }
}
