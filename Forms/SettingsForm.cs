using System;
using System.Windows.Forms;
using TicTacToe.Properties;

namespace TicTacToe
{
    /// <summary>
    /// Represents the settings window for Tic Tac Toe.
    /// Allows configuration of player names, symbols, and game mode.
    /// </summary>
    public partial class SettingsForm : Form
    {
        private TicTacToeForm _ticTacToeForm; // Reference to the main game form

        /// <summary>
        /// Initializes a new instance of the SettingsForm class.
        /// Sets default values for all selection boxes.
        /// </summary>
        public SettingsForm(TicTacToeForm ticTacToeForm)
        {
            InitializeComponent();

            _ticTacToeForm = ticTacToeForm;
            player1Symbol.SelectedIndex = 0;
            player2Symbol.SelectedIndex = 1;
            startGame.SelectedIndex = 0;
            gameWithComputer.SelectedIndex = 0;
        }

        /// <summary>
        /// Ensures player 1 and player 2 symbols are always different.
        /// </summary>
        private void player1Symbol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (player1Symbol.SelectedIndex != player2Symbol.SelectedIndex && player2Symbol.SelectedIndex != -1)
                return;

            if (player1Symbol.SelectedIndex == 0)
                player2Symbol.SelectedIndex = 1;
            else
                player2Symbol.SelectedIndex = 0;
        }

        /// <summary>
        /// Ensures player 2 and player 1 symbols are always different.
        /// </summary>
        private void player2Symbol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (player1Symbol.SelectedIndex != player2Symbol.SelectedIndex && player1Symbol.SelectedIndex != -1)
                return;

            if (player2Symbol.SelectedIndex == 0)
                player1Symbol.SelectedIndex = 1;
            else
                player1Symbol.SelectedIndex = 0;
        }

        /// <summary>
        /// Validates and saves all settings into the main TicTacToe form.
        /// </summary>
        private void save_Click(object sender, EventArgs e)
        {
            // Validate all fields
            if (player1Symbol.SelectedIndex == -1 || player2Symbol.SelectedIndex == -1 ||
                startGame.SelectedIndex == -1 || gameWithComputer.SelectedIndex == -1 ||
                player1Name.Text.Length == 0 || player2Name.Text.Length == 0)
            {
                MessageBox.Show("Make sure to fill in all boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Prevent duplicate player names
            if (player1Name.Text == player2Name.Text)
            {
                MessageBox.Show("Both players cannot have the same name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save configuration to main form
            _ticTacToeForm.Start = (TicTacToeForm.StartGame)startGame.SelectedIndex;
            _ticTacToeForm.GameWithComputer = gameWithComputer.SelectedIndex == 0;
            _ticTacToeForm.Player1Name = player1Name.Text;
            _ticTacToeForm.Player2Name = player2Name.Text;
            _ticTacToeForm.Player1Symbol = player1Symbol.Text;
            _ticTacToeForm.Player2Symbol = player2Symbol.Text;

            // Update player icons based on selected symbols
            if (player1Symbol.Text == "x")
            {
                _ticTacToeForm.Player1Image = Resources.x_icon;
                _ticTacToeForm.Player2Image = Resources.o_icon;
            }
            else
            {
                _ticTacToeForm.Player1Image = Resources.o_icon;
                _ticTacToeForm.Player2Image = Resources.x_icon;
            }

            Close();
        }

        /// <summary>
        /// Updates the Player 2 name and enables/disables the textbox
        /// based on whether the game is vs computer or player.
        /// </summary>
        private void gameWithComputer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gameWithComputer.SelectedIndex == 1)
            {
                player2Name.Text = "player2";
                player2Name.Enabled = true;
            }
            else
            {
                player2Name.Text = "computer";
                player2Name.Enabled = false;
            }
        }

        /// <summary>
        /// Updates the character counter for Player 1 name.
        /// </summary>
        private void player1Name_TextChanged(object sender, EventArgs e)
        {
            player1Counter.Text = player1Name.Text.Length.ToString() + "/" + "10";
        }

        /// <summary>
        /// Updates the character counter for Player 2 name.
        /// </summary>
        private void player2Name_TextChanged(object sender, EventArgs e)
        {
            player2Counter.Text = player2Name.Text.Length.ToString() + "/" + "10";
        }
    }
}
