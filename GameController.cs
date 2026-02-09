using System;
using System.Collections.Generic;

namespace ElevensGame
{
    // Game controller class
    public class GameController
    {
        private Deck deck;
        private Card[] board;
        private const int NumberOfCards = 9;
        private int moveCount;
        private int score;

        public GameController()
        {
            deck = new Deck();
            board = new Card[NumberOfCards];
            moveCount = 0;
            score = 0;
        }

        public int GetMoveCount()
        {
            return moveCount;
        }

        public int GetScore()
        {
            return score;
        }

        // shuffles and deal 9 cards to start
        public void StartGame()
        {
            deck.Shuffle();
            for (int i = 0; i < NumberOfCards; i++)
            {
                board[i] = deck.Deal();
            }
        }

        // Shows all cards on the board
        public void DisplayBoard()
        {
            Console.WriteLine("\n====== GAME BOARD ======\n");

            for (int i = 0; i < NumberOfCards; i++)
            {
                if (board[i] == null)
                {
                    Console.WriteLine($"[{i}] Empty");
                }
                else
                {
                    Console.WriteLine($"[{i}] {board[i].GetDisplayName()}");
                }
            }

            Console.WriteLine($"\n     Cards left: {deck.Size()} | Moves: {moveCount} | Score: {score}");
            Console.WriteLine("==================================================\n");
        }

        // Checks if pair adds to 11
        public bool IsValidPairMove(int move1, int move2)
        {
            if (board[move1] == null || board[move2] == null)
                return false;

            int sum = board[move1].Get_Value() + board[move2].Get_Value();
            return sum == 11;
        }

        // Checks if the three cards are all face cards (J, Q, K)
        public bool IsValidFaceCardSet(int move1, int move2, int move3)
        {
            if (board[move1] == null || board[move2] == null || board[move3] == null)
                return false;

            return board[move1].IsItAFaceCard() 
                   &&
                   board[move2].IsItAFaceCard() 
                   &&
                   board[move3].IsItAFaceCard();
        }

        // Removes valid pairs and replaces them with new cards from the deck
        public void RemovePair(int move1, int move2)
        {
            board[move1] = deck.Deal();
            board[move2] = deck.Deal();
            moveCount++;
            
            score += 10; // 10 points for a pair
        }

        // Removes the face cards and replaces them with new cards
        public void RemoveFaceCards(int move1, int move2, int move3)
        {
            board[move1] = deck.Deal();
            board[move2] = deck.Deal();
            board[move3] = deck.Deal();
            moveCount++;
            
            score += 15; // 15 points for a triple
        }

        // Checks if any valid moves exist on the current board
        public bool HasValidMoves()
        {
            // Check all possible pairs to see if any sum to 11
            for (int i = 0; i < NumberOfCards; i++)
            {
                for (int j = i + 1; j < NumberOfCards; j++)
                {
                    if (IsValidPairMove(i, j))
                        return true;
                }
            }

            // Checks all possible combinations of 3 cards for face cards
            // Triple loop checks every combination without duplicates
            for (int i = 0; i < NumberOfCards; i++)
            { 
                for (int j = i + 1; j < NumberOfCards; j++)
                {
                    for (int k = j + 1; k < NumberOfCards; k++)
                    {
                        if (IsValidFaceCardSet(i, j, k))
                            return true;
                    }
                }
            }

            return false;  // No valid moves left
        }

        // Win condition: all cards have been removed from the board
        public bool IsGameWon()
        {
            foreach (Card card in board)
            {
                if (card != null)
                    return false;
            }
            return true;
        }

        // Game ends when won or when no moves are left, and the deck is empty
        public bool IsGameOver()
        {
            return IsGameWon() || (!HasValidMoves() && deck.IsEmpty());
        }
    }
}
