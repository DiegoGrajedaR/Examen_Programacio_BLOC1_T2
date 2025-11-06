using System;

public class Program
{
    public static void Main()
    {

        const string InputMsg = "Introdueix el número secret del nivell:";
        const string DoorsGeneratedMsg = "S'han generat {0} portes";
        const string DoorsOpenedMsg = "Pots obrir les portes: "; 
        const string InvalidNumMsg = "Nombre invalid, no enter: "; 
        const string EndMsg = "Programa finalitzat"; 

        int numUser;
        string portes = "";
        bool exitGame = false;
        Random random = new Random();
        int numDoors = 0; 


        while (!exitGame) 
        {
            Console.WriteLine(InputMsg);
            numUser = Convert.ToInt32(Console.ReadLine());
            numDoors = random.Next(5, 16);

            if (numUser < 0)
            {
                Console.WriteLine(InvalidNumMsg);
            }
            else if (numUser == 0)
            {
                exitGame = true;
            }
            else 
            {
                for (int i = 1; i <= numDoors; i++) 
                {
                    if (i * numUser < numDoors) 
                    {
                        portes = portes + $"{i} ";
                    }
                }
                Console.WriteLine($"Pots obrir les portes: {portes}");
            }
        }
        Console.WriteLine(EndMsg);


    }
}