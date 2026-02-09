# Elevens Card Game

Console-based card game written in C#.

## About

Elevens is a solitaire game where you remove pairs of cards that sum to 11, or sets of J, Q, K. The goal is to clear all the cards from the board.

## Rules

- Nine cards are dealt face-up
- Remove pairs that add up to 11 (like 3 + 8, or A + 10)
- Remove J, Q, K as a set of three
- Removed cards get replaced from the deck
- You win if you clear all cards
- You lose when no moves are left

## How to Run

```bash
dotnet run
```

## Controls

- `P` - remove a pair
- `T` - remove J, Q, K triple
- `Q` - quit game
- Enter card numbers (0-8) when asked

## Scoring

- Pairs = 10 points
- Triples = 15 points

## Files

- `Card.cs` - card class
- `Deck.cs` - deck with shuffle
- `GameController.cs` - game logic
- `Program.cs` - main program

## AI Use

- Used AI for debugging to help fix errors in my code. 
- Also got help with using TryParse for input validation.
