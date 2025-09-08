namespace NumbersGame
{
    internal class Program
    {
        static void NumberGame()
        {
            Random rnd = new Random();//CREATES AN INSTANCE OF THE CLASS "RANDOM"
            int random = rnd.Next(1, 21);/*WILL SPAWN NUMBER BETWEEN 1 AND 20. NEED TO HAVE 21 
                                          BECAUSE LAST NUMBER IN RND GETS EXCLUDED*/
            int counter = 4;
            

            int guess = int.Parse(Console.ReadLine());

            while (random != guess)
            {

                if (counter == 0)
                {
                    Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök!");
                    break;
                }

                if (guess > random)
                {
                    Console.WriteLine("Tyvärr du gissade för högt");
                }
                else if (guess < random)
                {
                    Console.WriteLine("Tyvärr du gissade för lågt");
                }

                Console.WriteLine("Försök igen");
                Console.WriteLine("Du har " + (counter--) + " försök kvar.");
                guess = int.Parse(Console.ReadLine());

            }
            if (guess == random)
            {
                Console.WriteLine("Wohoo! Du gjorde det!");
            }

        }
       

        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");
            NumberGame();

        }
    }
}
