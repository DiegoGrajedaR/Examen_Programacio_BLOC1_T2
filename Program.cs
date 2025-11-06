using System;

public class Program
{
    public static void Main()
    {

        const string InputMsg = "Introdueix un número (0 per sortir):";
        const string EndMsg = "Programa finalitzat";
        const string InvalidNumMsg = "El nombre introduit no és enter"; 

        int numUser;
        string divisors = "";
        bool exitGame = false;


        while (!exitGame) 
        {
            Console.WriteLine(InputMsg);
            numUser = Convert.ToInt32(Console.ReadLine());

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
                for (int i = 1; i <= numUser; i++) 
                {
                    if (numUser % i == 0) 
                    {
                        divisors = divisors + $"{i} ";
                    }
                }
                Console.WriteLine($"Els números divisors de {numUser} són: {divisors}");
            }
        }
        Console.WriteLine(EndMsg);


    }
}