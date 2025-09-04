using System.ComponentModel;
using System.Xml.Serialization;

namespace TicTacToe
{
    internal class Program
    {
        private static readonly string[] defaultCharachters = { "0", "1", "2", "3", "4", "5", "6", "7", "8" };
        private static string[] characters = (string[])defaultCharachters.Clone();
        private static bool isRunning = false;
        private static bool playerOneTurn = false;
        private static bool playerTwoTurn = false;
        private static int playerOnePoints = 0;
        private static int playerTwoPoints = 0;

        static void Main(string[] args)
        {
            RunGame();
        }

        private static void PlayingField()

        {
            Console.WriteLine("     |     |     \n" +
                             $"  {characters[0]}  |  {characters[1]}  |  {characters[2]}  \n" +
                              "     |     |     \n" +
                              "-----------------\n" +
                              "     |     |     \n" +
                             $"  {characters[3]}  |  {characters[4]}  |  {characters[5]}  \n" +
                              "     |     |     \n" +
                              "-----------------\n" +
                              "     |     |     \n" +
                             $"  {characters[6]}  |  {characters[7]}  |  {characters[8]}  \n" +
                              "     |     |     \n");
        }
        
        private static void RunGame()
        {
            SetPlayer();
            GameIsOn();
        }

        private static void SetPlayer()
        {
            Random rnd = new Random();
            bool player = rnd.Next(2) == 0;

            if(player == true)
            {
                Console.WriteLine("Player one starts!");
                playerOneTurn = true;
            }
            else if(player == false)
            {
                Console.WriteLine("Player two starts!");
                playerTwoTurn = true;
            }
        }

        private static void GameIsOn()
        {
            Console.WriteLine("Do you Want to start the game?\n1 = yes,\n2 = no");
            int startGame = int.Parse(Console.ReadLine());

            if (startGame == 1)
            {
                isRunning = true;
            }
            else if (startGame == 2)
            {
                isRunning = false;
            }

            PlayingField();

            while (isRunning)
            {
                if (playerOneTurn)
                {
                    Console.WriteLine("Player one, choose a number where you want to place the X:");
                    if (int.TryParse(Console.ReadLine(), out int choice) && UpdatePlayingField(choice))
                    {
                        playerOneTurn = false;
                        playerTwoTurn = true;
                    }
                }
                else if (playerTwoTurn)
                {
                    Console.WriteLine("Player two, choose a number where you want to place the O");
                    if (int.TryParse(Console.ReadLine(), out int choice) && UpdatePlayingField(choice))
                    {
                        playerTwoTurn = false;
                        playerOneTurn = true;
                    }
                }
                if (playerOnePoints == 1 || playerTwoPoints == 1)
                {
                    Console.WriteLine("Do you want to play another game?\n1 = yes\n2 = no");
                    int gameOn = int.Parse(Console.ReadLine());
                    if(gameOn == 1)
                    {
                        characters = (string[])defaultCharachters.Clone();
                        
                        PlayingField();
                        playerOnePoints = 0;
                        playerTwoPoints = 0;
                    }
                    else if(gameOn == 2)
                    {
                        break;
                    }
                }
            }
        }

        private static bool UpdatePlayingField(int choice)
        {
            if (choice < 0 || choice > 8)
            {
                Console.WriteLine("Ungültige Zahl. Bitte 0–8 eingeben.");
                return false;
            }

            if (characters[choice] == "X" || characters[choice] == "O")
            {
                Console.WriteLine("Dieses Feld ist belegt. Bitte ein anderes wählen.");
                return false;
            }

            characters[choice] = playerOneTurn ? "X" : "O";
            PlayingField();
            GameRule();
            return true;
        }

        private static void GameRule()
        {
            //horizontal check
            if (characters[0] == "X" && characters[1] == "X" && characters[2] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[0] == "O" && characters[1] == "O" && characters[2] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            else if (characters[3] == "X" && characters[4] == "X" && characters[5] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[3] == "O" && characters[4] == "O" && characters[5] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            else if (characters[6] == "X" && characters[7] == "X" && characters[8] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[6] == "O" && characters[7] == "O" && characters[8] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            //vertical check
            if (characters[0] == "X" && characters[3] == "X" && characters[6] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[0] == "O" && characters[3] == "O" && characters[6] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            else if (characters[1] == "X" && characters[4] == "X" && characters[7] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[1] == "O" && characters[4] == "O" && characters[7] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            else if (characters[2] == "X" && characters[5] == "X" && characters[8] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[2] == "O" && characters[5] == "O" && characters[8] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            //diagonal check
            if (characters[0] == "X" && characters[4] == "X" && characters[8] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[0] == "O" && characters[4] == "O" && characters[8] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            }
            else if (characters[2] == "X" && characters[4] == "X" && characters[6] == "X")
            {
                Console.WriteLine("Player one wins!");
                playerOnePoints++;
            }
            else if (characters[2] == "O" && characters[4] == "O" && characters[6] == "O")
            {
                Console.WriteLine("Player two wins!");
                playerTwoPoints++;
            } 
        }
    }
}
