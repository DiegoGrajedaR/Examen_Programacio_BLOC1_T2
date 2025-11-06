using System;

public class Program
{
    public static void Main()
    {

        const string IntroMsg = "Let's start the game. If you have 5 coins you win but if you lost your 3 lives you lose.";
        const string WinMsg= "You've won!";
        const string LoseMsg= "You've lost!";
        const string TrapMsg= "Trap found!";
        const string CoinsMsg= "Coin found!";
        const int TrapFound = 0;
        const int CoinFound = 1;
        const int CoinsWin = 5;

        int coins = 0;
        int lives = 3;
        int userFound = 0;
        bool youWin = false;
        Random random = new Random();


        Console.WriteLine(IntroMsg);
        while (lives > 0 && !youWin) 
        {
            userFound = random.Next(0,2);

            if (userFound == TrapFound) 
            {
                lives = lives - 1;
                Console.WriteLine(TrapMsg);
                Console.WriteLine($"Lives: {lives}");
                Console.WriteLine($"Coins: {coins}");
            }
            else if (userFound == CoinFound)
            {
                coins = coins + 1;
                Console.WriteLine(CoinsMsg);
                Console.WriteLine($"Lives: {lives}");
                Console.WriteLine($"Coins: {coins}");
                if (coins == CoinsWin) 
                {
                    youWin = true;
                }
            }

        }
        if (youWin)
        {
            Console.WriteLine(WinMsg);
        }
        else 
        {
            Console.WriteLine(LoseMsg);
        }

    }
}