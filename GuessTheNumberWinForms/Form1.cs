using System;
using System.Drawing;
using System.Windows.Forms;

namespace GuessTheNumberWinForms
{
    // ==========================================
    // 2. CLASS: USER INTERFACE (WINFORMS FORM)
    // ==========================================
    public partial class Form1 : Form
    {
        // Inicializace herní logiky
        private readonly GuessingGame _game = new GuessingGame();

        public Form1()
        {
            InitializeComponent();
            SetupCustomStyles();
            _game.StartNewGame();
        }

        //Metoda pro nastavení barev a designu (Dark Mode jako u předchozích projektů)
        private void SetupCustomStyles()
        {
            this.BackColor = Color.FromArgb(18, 18, 18); //Tmavé pozadí
            this.Text = "🔒 Guess the Number Game";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle.ForeColor = Color.Cyan; //Azurový nadpis
            lblStatus.ForeColor = Color.Yellow; //Žlutá pro nápovědu
            btnGuess.BackColor = Color.Cyan;
            btnGuess.ForeColor = Color.FromArgb(18, 18, 18);
            btnReset.BackColor = Color.FromArgb(45, 45, 45);
            btnReset.ForeColor = Color.White;
        }

        //Událost při kliknutí na tlačítko "Guess"
        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (_game.IsGameOver)
            {
                DisplayError("The game is over! Click 'New Game' to play again.");
                return;
            }

            // Defenzivní programování: Validace vstupu
            if (!int.TryParse(txtInput.Text, out int userGuess) || userGuess < 1 || userGuess > 100)
            {
                DisplayError("Please enter a valid number between 1 and 100.");
                return;
            }

            // Odeslání tipu do herní logiky
            GameResult result = _game.MakeGuess(userGuess);
            UpdateUiBasedOnResult(result);

            txtInput.Clear();
            txtInput.Focus();
        }

        private void UpdateUiBasedOnResult(GameResult result)
        {
            switch (result)
            {
                case GameResult.TooLow:
                    lblStatus.Text = "🔥 Too Low! (Přihořívá - číslo je větší)";
                    lblStatus.ForeColor = Color.Orange; //Oranžová/červená pro žár
                    break;

                case GameResult.TooHigh:
                    lblStatus.Text = "❄️ Too High! (Samá voda - číslo je menší)";
                    lblStatus.ForeColor = Color.DeepSkyBlue; //Ledově modrá
                    break;

                case GameResult.Correct:
                    lblStatus.Text = $"🎉 Correct! You guessed it in {_game.Attempts} attempts!";
                    lblStatus.ForeColor = Color.LimeGreen; //Zelená pro úspěch
                    MessageBox.Show($"Congratulations! You won in {_game.Attempts} attempts!", "Victory!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void DisplayError(string message)
        {
            lblStatus.Text = $"❌ {message}";
            lblStatus.ForeColor = Color.Crimson; //Červená pro chybu
        }

        //Událost při kliknutí na tlačítko "New Game"
        private void btnReset_Click(object sender, EventArgs e)
        {
            _game.StartNewGame();
            lblStatus.Text = "New game started! Guess a number between 1 and 100.";
            lblStatus.ForeColor = Color.Yellow;
            txtInput.Clear();
            txtInput.Focus();
        }
    }
}