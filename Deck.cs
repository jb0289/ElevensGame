using System;
using System.Collections.Generic;

namespace ElevensGame
{
    // Deck class
    public class Deck
    {
        private List<Card> cards = new List<Card>();
        private int nextCard;

        // constructor - makes a deck with 52 cards
        public Deck()
        {
            for (int i = 0; i < Card.Suits.Length; i++)
            {
                for (int j = 0; j < Card.Values.Length; j++)
                {
                    // j+1 because card values go from 1-13
                    cards.Add(new Card(Card.Suits[i], j + 1));
                }
            }
            nextCard = 0;
        }

        // shuffle the deck
        public void Shuffle()
        {
            Random rand = new Random();
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                // swap the cards
                Card temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
            nextCard = 0;
        }

        // deal the next card
        public Card Deal()
        {
            if (IsEmpty())
            {
                return null;
            }
            return cards[nextCard++];
        }

        // check if deck is empty
        public bool IsEmpty()
        {
            return nextCard >= cards.Count;
        }

        // cards left in deck
        public int Size()
        {
            return cards.Count - nextCard;
        }
    }
}
