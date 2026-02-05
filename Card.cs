using System;
using System.Collections.Generic;

class Card
{
    public static  string[] Suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
    public static string[] Values = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

    private string suit;
    private int value;

    public Card(string suit, int value)
    {
        this.suit = suit;
        this.value = value;
    }

public int Get_Value()
{
    return value;
}

public string Get_Suit()
{
    return suit;
}

    
public bool IsItAFaceCard()
{
    return value >= 11 && value <= 13;
}

public string To_String()
{
    return value + suit;
}
}