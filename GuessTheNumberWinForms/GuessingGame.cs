using System;

namespace GuessTheNumberWinForms
{
    // ==========================================
    // 1. CLASS: GAME LOGIC
    // ==========================================
    public class GuessingGame
    {
        private readonly Random _random = new Random();

        public int TargetNumber { get; private set; }
        public int Attempts { get; private set; }
        public bool IsGameOver { get; private set; }

        public void StartNewGame()
        {
            TargetNumber = _random.Next(1, 101); // Náhodné číslo 1 až 100
            Attempts = 0;
            IsGameOver = false;
        }

        public GameResult MakeGuess(int guess)
        {
            Attempts++;

            if (guess == TargetNumber)
            {
                IsGameOver = true;
                return GameResult.Correct;
            }

            return guess < TargetNumber ? GameResult.TooLow : GameResult.TooHigh;
        }
    }

    // Enum pro čisté předávání výsledku tahu
    public enum GameResult
    {
        TooLow,
        TooHigh,
        Correct
    }
}