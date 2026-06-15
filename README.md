# Guess the Number (WinForms)

A desktop graphical user interface (GUI) game built in C# using Windows Forms and Object-Oriented Programming (OOP) principles. The computer selects a random number between 1 and 100, and the player tries to guess it. The application provides visual feedback based on the player's guesses and tracks the number of attempts.

## Features

* **State Tracking:** Tracks the target number, total attempts, and game over states internally.
* **Visual Feedback (Hot/Cold System):** The UI dynamically changes colors based on the guess (Orange for "Too Low/Hot", Deep Sky Blue for "Too High/Cold", and Lime Green for victory).
* **Defensive Input Validation:** Prevents crashes and handles invalid inputs, empty strings, or numbers outside the 1–100 range safely.
* **Dark Mode UI:** Designed with a custom dark theme using Cyan, Yellow, and Dark Gray tones.
* **Decoupled Architecture:** Built with strict Separation of Concerns (SoC) between game logic and the visual form.

## Architecture

The code is split into two independent parts to ensure maintainability:

1.  **`GuessingGame` (Core Logic):** A pure C# class that manages the secret number, generates the random values, increments attempts, and evaluates guesses using a strongly-typed `GameResult` Enum. It has no dependency on the Windows Forms framework.
2.  **`Form1` (Presentation Layer):** Handles user interactions, click events, form rendering, color changes, and error displays.

## Getting Started

### Prerequisites
* .NET SDK (version 6.0 or newer recommended)
* Windows OS (Windows Forms requires Windows Desktop runtime)

### Running the Application
1. Clone this repository:
   ```bash
   git clone [https://github.com/AlexCzechRepublic/GuessTheNumberWinForms.git](https://github.com/AlexCzechRepublic/GuessTheNumberWinForms.git)
   cd GuessTheNumberWinForms
   dotnet run

### UI Component Names (For Reference)
If reconstructing the form in the Visual Studio Designer, the following control names are used:

* Label: lblTitle (Main game heading)
* Label: lblStatus (Dynamic hot/cold and error feedback text)
* TextBox: txtInput (User input field)
* Button: btnGuess (Submits the current guess)
* Button: btnReset (Starts a new game session)

### License
This project is open-source and available under the MIT License.