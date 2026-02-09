
using System;
using ElevensGame;

// Main program that runs the Elevens card game
class Program
{
    static void Main(string[] args)
    {
        bool newGame = true;

        while (newGame)
        {
            // Display welcome message and rules
            Console.WriteLine("====================");
            Console.WriteLine("Welcome to Elevens!");
            Console.WriteLine("====================\n");
            Console.WriteLine("  -----------");
            Console.WriteLine("  |  Rules: |");
            Console.WriteLine("  -----------");
            Console.WriteLine("You can remove pairs of cards that sum to 11 (ex. A+10, 2+9, 3+8, 4+7, 5+6)");
            Console.WriteLine("You can remove sets of J, Q, K (all three face cards together(suit does not matter)");
            Console.WriteLine("Win by clearing every card from the board");
            Console.WriteLine();

            // Creates and starts a new game
            GameController game = new GameController();
            game.StartGame();

            // Main loop for the game and continues until the game is over
            while (!game.IsGameOver())
            {
                Console.Clear();  // Clear screen for cleaner display
                game.DisplayBoard();

            // Checks if a player has any valid moves left
            if (!game.HasValidMoves())
            {
                Console.WriteLine("\nThere are no more valid moves available!");
                break;
            }

            // Get player's move choice
            Console.WriteLine("\nEnter move type (P for pair, T for triple, Q to quit): ");
            string? moveType = Console.ReadLine()?.ToUpper();

            // Option to quit game
            if (moveType == "Q")
            {
                break;  // Exit the game loop
            }

            // Handles the removal of valid pairs
            if (moveType == "P")
            {
                Console.Write("Enter your first card selection (0-8): ");
                if (!int.TryParse(Console.ReadLine(), out int selection1) || selection1 < 0 || selection1 > 8)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                Console.Write("Enter your second card selection (0-8): ");
                if (!int.TryParse(Console.ReadLine(), out int selection2) || selection2 < 0 || selection2 > 8)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                if (game.IsValidPairMove(selection1, selection2))
                {
                    game.RemovePair(selection1, selection2);
                    Console.WriteLine("Nice! That pair adds to 11.");
                }
                else
                {
                    Console.WriteLine("Sorry! Those cards don't sum up to 11.");
                }
            }
            // Handles the removal of Face Cards
            else if (moveType == "T")
            {
                Console.Write("Enter your first card selection (0-8): ");
                if (!int.TryParse(Console.ReadLine(), out int selection1) || selection1 < 0 || selection1 > 8)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                Console.Write("Enter your second card selection (0-8): ");
                if (!int.TryParse(Console.ReadLine(), out int selection2) || selection2 < 0 || selection2 > 8)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                Console.Write("Enter your third card selection (0-8): ");
                if (!int.TryParse(Console.ReadLine(), out int selection3) || selection3 < 0 || selection3 > 8)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                if (game.IsValidFaceCardSet(selection1, selection2, selection3))
                {
                    game.RemoveFaceCards(selection1, selection2, selection3);
                    Console.WriteLine("Excellent! Face cards removed.");
                }
                else
                {
                    Console.WriteLine("Your selections are invalid! Those are not the required face cards (J, Q, K).");
                }
            }
            else
            {
                Console.WriteLine("Sorry! That move is not valid!");
            }
        }

            // Game over
            game.DisplayBoard();

            Console.WriteLine("\n===== GAME OVER =====\n");

            if (game.IsGameWon())
            {
                Console.WriteLine("Congratulations! You won!\n");
            }
            else
            {
                Console.WriteLine("No more valid moves.\n");
            }

            Console.WriteLine($"Final Score: {game.GetScore()}");
            Console.WriteLine($"Total Moves: {game.GetMoveCount()}");
            Console.WriteLine("=====================");

            // Play again?
            Console.WriteLine("\nPlay again? (Y/N): ");
            newGame = Console.ReadLine()?.ToUpper() == "Y";

            if (newGame)
            {
                Console.Clear();  // Clears the screen for a new game
            }
        }

        Console.WriteLine("\nThanks for playing Elevens!");
    }
}
