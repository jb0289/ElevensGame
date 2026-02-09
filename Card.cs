using System;
using System.Collections.Generic;

// Card class 
public class Card
{
    // Arrays for values and suits
    public static  string[] Suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
    public static string[] Values = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

    private string suit;
    private int value;

    public Card(string suit, int value)
    {
        this.suit = suit;
        this.value = value;
    }

    // get the value
    public int Get_Value()
    {
        return value;
    }

    // get the suit
    public string Get_Suit()
    {
        return suit;
    }

    // check if it's a face card (J, Q, K)
    public bool IsItAFaceCard()
    {
        return value >= 11 && value <= 13;
    }

    public string To_String()
    {
        return value + suit;
    }

    // Formats the card for display
    public string GetDisplayName()
    {
        return Values[value - 1] + " of " + suit;
    }
}