namespace Connect4.Solution
{
    public partial class Form1 : Form
    {
        private Rectangle[] BoardColumns;
        private int[,] board;
        private int turn;
        private Button restartButton;
        private Button exitButton;
        public Form1()
        {
            InitializeComponent();
            this.BoardColumns = new Rectangle[7];
            this.Paint += Form1_Paint;
            this.board = new int[6, 7];
            this.turn = 1;
            this.MouseClick += Form1_MouseClick;

            restartButton = new Button();
            restartButton.Text = "Restart";
            restartButton.Size = new Size(80, 30);
            restartButton.Location = new Point(24, 340);
            restartButton.Click += RestartButton_Click;
            this.Controls.Add(restartButton);

            exitButton = new Button();
            exitButton.Text = "Exit";
            exitButton.Size = new Size(80, 30);
            exitButton.Location = new Point(280, 340);
            exitButton.Click += ExitButton_Click;
            this.Controls.Add(exitButton);


        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }




        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Blue, 24, 24, 340, 300);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (i == 0)
                    {
                        this.BoardColumns[j] = new Rectangle(32 + 48 * j, 24, 32, 280);
                    }
                    e.Graphics.FillEllipse(Brushes.White, 32 + 48 * j, 32 + 48 * i, 32, 32);
                }
            }
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            int ColumnIndex = this.ColumnNumber(e.Location);
            if (ColumnIndex != -1)
            {
                int RowIndex = this.EmptyRow(ColumnIndex);
                if (RowIndex != -1)
                { this.board[RowIndex, ColumnIndex] = this.turn;
                    if (this.turn == 1)
                    {
                        Graphics g = this.CreateGraphics();
                        g.FillEllipse(Brushes.Red, 32 + 48 * ColumnIndex, 32 + 48 * RowIndex, 32, 32); }

                    else if (this.turn == 2)
                    {
                        Graphics g = this.CreateGraphics(); g.FillEllipse(Brushes.Yellow, 32 + 48 * ColumnIndex, 32 + 48 * RowIndex, 32, 32); 
                    }


                    int winner = this.WinnerPlayer(this.turn); 
                    if (winner != -1) 
                    {
                        string player = (winner == 1) ? "Red" : "Yellow"; MessageBox.Show($"{player} wins!");
                        Application.Restart(); 
                    }

                    if (this.turn == 1) 
                    {
                        this.turn = 2; 
                    } 
                    else if (this.turn == 2) 
                    { 
                        this.turn = 1; 
                    } 

                } 
            } 
        }


        private int WinnerPlayer(int playerToCheck)
        {
            //vertical win check
            for(int row = 0; row < this.board.GetLength(0)-3; row++)
            {
                for (int col = 0; col < this.board.GetLength(1); col++)
                {
                    if (this.AllNumbersEqual(playerToCheck, this.board[row, col], this.board[row + 1, col], this.board[row + 2, col], this.board[row + 3, col]))
                    return playerToCheck;
                }
            }

            //Horizantal win check

            for (int row = 0; row < this.board.GetLength(0); row++)
            {
                for (int col = 0; col < this.board.GetLength(1) - 3; col++)
                {
                    if (this.AllNumbersEqual(playerToCheck, this.board[row, col], this.board[row, col + 1], this.board[row, col + 2], this.board[row, col + 3]))
                    return playerToCheck;
                }
            }


            // top left Diagonal win check \
            for (int row = 0; row < this.board.GetLength(0) -3; row++)
            {
                for (int col = 0; col < this.board.GetLength(1) - 3; col++)
                {
                    if (this.AllNumbersEqual(playerToCheck, this.board[row, col], this.board[row + 1, col + 1], this.board[row + 2, col + 2], this.board[row + 3, col + 3]))
                    return playerToCheck;
                }
            }

            // top right Diagonal win check /
            for (int row = 0; row < this.board.GetLength(0) - 3; row++)
            {
                for (int col = 3; col < this.board.GetLength(1); col++)
                {
                    if (this.AllNumbersEqual(playerToCheck, this.board[row, col], this.board[row + 1, col - 1], this.board[row + 2, col - 2], this.board[row + 3, col - 3]))
                    return playerToCheck;
                }
            }

            return -1;
        }

        private bool AllNumbersEqual(int toCheck, params int[] numbers)
        {
            foreach (var n in numbers)
            {
                if (n != toCheck)
                    return false;
            }
            return true;
        }


        //private int ColumnNumber(Point mouse)
        //{
        //    for (int i = 0; i < this.BoardColumns.Length; i++)
        //    {
        //        if ((mouse.X >= this.BoardColumns[i].X) && ((mouse.Y >= this.BoardColumns[i].Y)))
        //        {
        //            if ((mouse.X >= this.BoardColumns[i].X + this.BoardColumns[i].Width) && (mouse.Y >= this.BoardColumns[i].Y + this.BoardColumns[i].Width))
        //            {
        //                return i;
        //            }
        //        }
        //    }
        //    return -1;
        //}

        private int ColumnNumber(Point mouse)
        {
            for (int i = 0; i < this.BoardColumns.Length; i++)
            {
                if (this.BoardColumns[i].Contains(mouse))
                {
                    return i;
                }
            }
            return -1;
        }

        private int EmptyRow(int column)
        {
            for (int i = 5; i >= 0; i--)
            {
                if (this.board[i, column] == 0)
                {
                    return i;
                }
            }
            return -1;
        }





        #region AI

        #endregion



    }
}
