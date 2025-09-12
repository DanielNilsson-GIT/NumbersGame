namespace NumbersGame
{
    internal class Program
    {
        static void PlayerGreet()//METHOD FOR GREETING PLAYER
        {
            Console.WriteLine("Hej! Vad heter du?");
            string name = Console.ReadLine();
            Console.Clear();
            Console.WriteLine($"Välkommen {name}! Nu spelar vi!");
            
        }
        static void Main(string[] args)
        {
            PlayerGreet();//METHOD FOR GREETING PLAYER
            bool play = true;
            bool menu = true;
            do //WHOLE GAME IS INSIDE A DO_WHILE-LOOP, MANAGED BY "PLAY"-BOOLEAN.
            {
                Random rnd = new Random();//CREATES AN INSTANCE OF THE CLASS "RANDOM"

                int random = rnd.Next(1, 21);/*WILL SPAWN NUMBER BETWEEN 1 AND 20. NEED TO HAVE 21 
                                          BECAUSE LAST NUMBER IN RND GETS EXCLUDED*/
                

                int counter = 4;//KEEPS TRACK OF PLAYER GUESSES
                Console.WriteLine("Jag tänker på ett nummer mellan 1 till 20. Kan du gissa vilket? Du får fem försök.");

                int guess = int.Parse(Console.ReadLine());

                while (random != guess)
                {

                    if (counter == 0) //IF PLAYER RUNS OUT OF GUESSES
                    {
                        Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök!");
                        menu = true;
                        break;
                    }

                    if (guess > random)//IF PLAYER GUESS= TOO HIGH
                    {
                        Console.WriteLine("Tyvärr du gissade för högt");
                    }
                    else if (guess < random)//IF PLAYER GUESS = TOO LOW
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
                    menu = true;
                }



                while (menu)
                {


                    Console.WriteLine("Vill du spela igen? (Y/N)");
                    char answer = char.Parse(Console.ReadLine());

                    if (answer == 'y')
                    {
                        Console.Clear();
                        menu = false;
                    }
                    else if (answer == 'n')
                    {
                        Console.WriteLine("Tack för att du spelade!");
                        menu = false;
                        play = false;//QUITS GAME BY BREAKING LOOP
                    }
                    else
                    {
                        Console.WriteLine("Fel inmatning. Var god ange Y eller N");
                    }
                }
                
            } while (play);//BOOL THAT KEEPS THE GAME RUNNING UNTIL PLAYER QUITS AND BOOL=FALSE

           
            
            
        }
    }
}
