using System.Windows;
using System.Windows.Controls;

namespace TicTacToe
{
    public partial class MainWindow : Window
    {
        private string[] board = new string[9];
        private string currentPlayer = "X";
        private int moveCount = 0;
        private bool gameOver = false;
        private string winner;
        private int xWins = 0;
        private int oWins = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (gameOver) return;

            Button btn = (Button)sender;
            if (btn.Tag == null) return;
            int index = int.Parse(btn.Tag.ToString());

            if (btn.Content != null) return;
            btn.Content = currentPlayer;
            board[index] = currentPlayer;
            currentPlayer = currentPlayer == "X" ? "O" : "X";
            moveCount++;
            if (moveCount < 5) return;
            else 
            {
                winner = CheckWinner();
                if (winner != null)
                {
                    MessageBox.Show($"{winner} wins!");
                    gameOver = true;
                    UpdateScore(winner);
                    ClearBoard();
                }
                else if (moveCount ==9)
                {
                    MessageBox.Show("Draw!");
                    gameOver = true;
                    ClearBoard();
                }

            }
        }

        private string CheckWinner()
        {
            int[][] winningLines =
            [
                [0,1,2],
                [3,4,5],
                [6,7,8],
                [0,3,6],
                [1,4,7],
                [2,5,8],
                [0,4,8],
                [2,4,6]
            ];

            foreach (int[] line in winningLines)
            {
                int a = line[0];
                int b = line[1];
                int c = line[2];

                if (board[a] != null && board[a] == board[b] && board[a] == board[c])
                {
                    return board[a];
                }
            }

            return null;
        }

        private void NewGame_Click(object sender, EventArgs e)
        {
            ClearBoard();
        }

        private void ClearBoard()
        {
            moveCount = 0;
            gameOver = false;
            currentPlayer = "X";

            for (int i = 0; i < board.Length; i++)
            {
                board[i] = null;
            }
            foreach (Button btn in GameGrid.Children)
            {
                btn.Content = null;
            }
        }

        private void PVP_Click(object sender, EventArgs e)
        {
            Grid MainMenuPnl = MainMenuPanel;
            Grid GamePnl = GamePanel;

            MainMenuPanel.Visibility = Visibility.Collapsed;
            GamePnl.Visibility = Visibility.Visible;

        }

        private void PVE_Click(object sender, EventArgs e)
        {
            /*
            Grid MainMenuPnl = MainMenuPanel;
            Grid GamePnl = GamePanel;

            MainMenuPanel.Visibility = Visibility.Collapsed;
            GamePnl.Visibility = Visibility.Visible;

            //CPU Logic
            */
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainMenu_Click(object sender, EventArgs e)
        {
            Grid MainMenuPnl = MainMenuPanel;
            Grid GamePnl = GamePanel;

            MainMenuPanel.Visibility = Visibility.Visible;
            GamePnl.Visibility = Visibility.Collapsed;
        }

        private void UpdateScore(string winner)
        {
            if (winner == "X")
            {
                xWins++;
                XWinsText.Text = $"X Wins: {xWins}";
            }
            else if (winner == "O")
            {
                oWins++;
                OWinsText.Text = $"O Wins: {oWins}";
            }
        }
    }
}