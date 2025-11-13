using System;
using System.Drawing;
using System.Windows.Forms;
using TicTacToe.Properties;

namespace TicTacToe
{
    /// <summary>
    /// Represents the main game window for Tic Tac Toe.
    /// Handles player moves, AI logic, and game flow.
    /// </summary>
    public partial class TicTacToeForm : Form
    {
        /// <summary>
        /// Defines which player starts first.
        /// </summary>
        public enum StartGame
        {
            player1 = 0,
            player2 = 1
        }

        // --- Private Fields ---

        private Button[,] _cells;                   // The 3x3 grid of game cells
        private bool _isVsComputer;                 // True if the player is playing against the computer
        private string _player1Name, _player2Name;  // Player names
        private string _player1Symbol, _player2Symbol; // Player symbols ("x" or "o")
        private Image _player1Image, _player2Image; // Player images for display
        private StartGame _startingPlayer;          // Which player starts first
        private int _turnNumber;                    // Current turn counter
        private SettingsForm _settingsForm;         // Settings window reference

        // --- Public Properties ---

        /// <summary>Gets or sets whether the game is against the computer.</summary>
        public bool GameWithComputer { get => _isVsComputer; set => _isVsComputer = value; }

        /// <summary>Gets or sets which player starts the game.</summary>
        public StartGame Start { get => _startingPlayer; set => _startingPlayer = value; }

        /// <summary>Gets or sets Player 1 name.</summary>
        public string Player1Name { get => _player1Name; set => _player1Name = value; }

        /// <summary>Gets or sets Player 2 name.</summary>
        public string Player2Name { get => _player2Name; set => _player2Name = value; }

        /// <summary>Gets or sets Player 1 symbol (e.g., "x").</summary>
        public string Player1Symbol { get => _player1Symbol; set => _player1Symbol = value; }

        /// <summary>Gets or sets Player 2 symbol (e.g., "o").</summary>
        public string Player2Symbol { get => _player2Symbol; set => _player2Symbol = value; }

        /// <summary>Gets or sets Player 1 image.</summary>
        public Image Player1Image { get => _player1Image; set => _player1Image = value; }

        /// <summary>Gets or sets Player 2 image.</summary>
        public Image Player2Image { get => _player2Image; set => _player2Image = value; }

        /// <summary>
        /// Initializes the form and sets up the 3x3 button grid.
        /// </summary>
        public TicTacToeForm()
        {
            InitializeComponent();

            _settingsForm = new SettingsForm(this);
            _cells = new Button[3, 3];

            // Initialize 3x3 grid layout
            _cells[0, 0] = button3;
            _cells[0, 1] = button4;
            _cells[0, 2] = button5;

            _cells[1, 0] = button8;
            _cells[1, 1] = button7;
            _cells[1, 2] = button6;

            _cells[2, 0] = button11;
            _cells[2, 1] = button10;
            _cells[2, 2] = button9;
        }

        /// <summary>
        /// Resets the entire board to the default "?" state and hides replay controls.
        /// </summary>
        private void ResetBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _cells[i, j].Tag = "?";
                    _cells[i, j].BackgroundImage = Resources.questioMark_icon;
                }
            }
            playAgain.Visible = false;
            _turnNumber = 1;
        }

        /// <summary>
        /// Handles a player's move when clicking a cell, updates the board,
        /// checks for game status, and triggers computer move if applicable.
        /// </summary>
        private void MakeMove(Button button)
        {
            if (button.Tag.ToString() == "?" && !IsGameFinished())
            {
                if (_turnNumber == 1)
                    settings.Enabled = false;

                // Determine whose turn it is
                if (_turnNumber % 2 == 1)
                {
                    if (_isVsComputer || _startingPlayer == StartGame.player1)
                    {
                        button.BackgroundImage = _player1Image;
                        button.Tag = _player1Symbol;
                    }
                    else
                    {
                        button.BackgroundImage = _player2Image;
                        button.Tag = _player2Symbol;
                    }
                    _turnNumber++;
                }
                else
                {
                    if (_isVsComputer || _startingPlayer == StartGame.player2)
                    {
                        button.BackgroundImage = _player1Image;
                        button.Tag = _player1Symbol;
                    }
                    else
                    {
                        button.BackgroundImage = _player2Image;
                        button.Tag = _player2Symbol;
                    }
                    _turnNumber++;
                }

                // Let the computer play its turn
                if (_isVsComputer && !IsGameFinished())
                    MakeComputerMove();
            }
            else if (button.Tag.ToString() != "?" && !IsGameFinished())
            {
                MessageBox.Show("This cell is already taken (" + button.Tag.ToString().ToUpper() + ").",
                                "Invalid Move", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Check for win or draw
            if (IsGameFinished())
            {
                settings.Enabled = true;
                playAgain.Visible = true;

                string result;
                if (_turnNumber == 10)
                    result = "Draw!";
                else if (_turnNumber % 2 == 0 && _startingPlayer == StartGame.player1)
                    result = _player1Name + " wins!";
                else
                    result = _player2Name + " wins!";

                MessageBox.Show(result, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Shared event handler for all grid buttons.
        /// </summary>
        private void Shared_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            MakeMove(button);
        }

        /// <summary>
        /// Evaluates all rows, columns, and diagonals.
        /// Returns index (0–8) of an empty cell that completes a line.
        /// Returns 9 if no such line exists.
        /// </summary>
        private int FindLineSum(int sumX, int sumO)
        {
            int sum1 = 0, sum2 = 0;
            int emptySymbol1 = -1, emptySymbol2 = -1;
            int t = 0;
            for (int i = 0; i < 3; i++)
            {
                int sum3 = 0, sum4 = 0, emptySymbol3 = -1, emptySymbol4 = -1;
                for (int j = 0; j < 3; j++)
                {
                    sum3 += (int)_cells[i, j].Tag.ToString()[0];
                    sum4 += (int)_cells[j, i].Tag.ToString()[0];

                    if (_cells[i, j].Tag.ToString() == "?")
                        emptySymbol3 = t;

                    if (_cells[j, i].Tag.ToString() == "?")
                        emptySymbol4 = t + 2 * j - 2 * i;

                    if (i == j)
                    {
                        sum1 += (int)_cells[i, j].Tag.ToString()[0];
                        if (_cells[i, j].Tag.ToString() == "?")
                            emptySymbol1 = t;
                    }

                    if (i == 2 - j)
                    {
                        sum2 += (int)_cells[i, j].Tag.ToString()[0];
                        if (_cells[i, j].Tag.ToString() == "?")
                            emptySymbol2 = t;
                    }

                    t++;
                }
                if (sum3 == sumX || sum3 == sumO)
                    return emptySymbol3;
                if (sum4 == sumX || sum4 == sumO)
                    return emptySymbol4;
            }
            if (sum1 == sumX || sum1 == sumO)
                return emptySymbol1;
            if (sum2 == sumX || sum2 == sumO)
                return emptySymbol2;
            return 9;
        }

        /// <summary>
        /// Checks if the game has ended — either by win or draw.
        /// </summary>
        private bool IsGameFinished()
        {
            return (FindLineSum(3 * (int)'x', 3 * (int)'o') != 9) || _turnNumber == 10;
        }

        /// <summary>
        /// Finds a possible move index for the computer based on given pattern.
        /// </summary>
        private int FindComputerMove(int sum)
        {
            return FindLineSum(0, sum);
        }

        /// <summary>
        /// Executes the computer's move using a simple pattern-based AI.
        /// Priority: win → block → build line → empty → random mix.
        /// </summary>
        private void MakeComputerMove()
        {
            int[] playPatterns = new int[]
            {
                ((int)_player2Symbol[0]) * 2 + ((int)'?'),    // Try to win
                ((int)_player1Symbol[0]) * 2 + ((int)'?'),    // Block opponent
                ((int)_player2Symbol[0]) + ((int)'?') * 2,    // Build own line
                ((int)'?') * 3,                               // Empty line
                ((int)_player2Symbol[0]) + ((int)_player1Symbol[0]) + (int)'?' // Mixed
            };

            foreach (int pattern in playPatterns)
            {
                int result = FindComputerMove(pattern);
                if (result != 9)
                {
                    if (result < 3)
                    {
                        _cells[0, result].BackgroundImage = _player2Image;
                        _cells[0, result].Tag = _player2Symbol[0];
                    }
                    else if (result < 6)
                    {
                        _cells[1, result - 3].BackgroundImage = _player2Image;
                        _cells[1, result - 3].Tag = _player2Symbol[0];
                    }
                    else
                    {
                        _cells[2, result - 6].BackgroundImage = _player2Image;
                        _cells[2, result - 6].Tag = _player2Symbol[0];
                    }
                    _turnNumber++;
                    break;
                }
            }
        }

        /// <summary>
        /// Resets the board when the "Play Again" button is clicked.
        /// Starts computer move automatically if computer starts first.
        /// </summary>
        private void playAgain_Click(object sender, EventArgs e)
        {
            ResetBoard();

            if (_isVsComputer && _startingPlayer == StartGame.player2)
            {
                MakeComputerMove();
                settings.Enabled = false;
            }
        }

        /// <summary>
        /// Opens the settings window for player configuration.
        /// </summary>
        private void settings_Click(object sender, EventArgs e)
        {
            _settingsForm.ShowDialog();

            if (playAgain.Enabled == true && _isVsComputer && _startingPlayer == StartGame.player2)
            {
                MakeComputerMove();
                settings.Enabled = false;
            }
        }

        /// <summary>
        /// Initializes default game configuration when form loads.
        /// </summary>
        private void TicTacToeForm_Load(object sender, EventArgs e)
        {
            _isVsComputer = true;
            _player1Symbol = "x";
            _player2Symbol = "o";
            _player1Name = "player1";
            _player2Name = "computer";
            _player1Image = Resources.x_icon;
            _player2Image = Resources.o_icon;
            _startingPlayer = StartGame.player1;
            _turnNumber = 1;
        }
    }
}
