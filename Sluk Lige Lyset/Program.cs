namespace Sluk_Lige_Lyset
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("For at tænde eller slukke lyset bedes du taste tænd/sluk: ");
            string input = Console.ReadLine().ToLower();
            
            while (input != "stop")
            {

                if (input == "tænd")
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Clear();                                    //Console.Clear er nødvendigt for at ændre HELE baggrunden
                    Console.WriteLine("Lyset er nu tændt");
                    Console.WriteLine("Tast tænd eller sluk:");
                    input = Console.ReadLine().ToLower();

                }
                if (input == "sluk")
                {
                    Console.ResetColor();
                    Console.Clear();                                   //igen er Console.Clear nødvendig for at reset HELE baggrunden
                    Console.WriteLine("Lyset er slukket");
                    Console.WriteLine("Tænd eller sluk eller tast stop:");
                    input = Console.ReadLine().ToLower();
                }
            }
            Console.WriteLine("Tak for idag");

            /*husk at du skal have nyt input fra brugeren, når du bruger if loops i en while loop 
             * da programmet kun læser indenfor tuborgklammen*/          

        }
    }
}
