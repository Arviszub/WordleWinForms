using System;
using System.Drawing;
using System.Windows.Forms;

namespace WordleWinForms
{
    public partial class Form1 : Form
    {
        Label[,] letters = new Label[6, 5];
        List<string> wordList = new List<string>
        {
            "APPLE", "BRAIN", "HOUSE", "PLANT", "STONE", "CHAIR",
            "TABLE", "LIGHT", "WATER", "MOUSE", "PHONE", "SUGAR",
            "GRAPE", "PLATE", "CLOUD", "RIVER", "SHIRT", "CLOCK"
        };

        string Word;
        int currentRow = 0;

        public Form1()
        {
            InitializeComponent();
            CreateBoard();
            Start();
        }

        void CreateBoard()
        {
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    Label lbl = new Label();
                    lbl.Text = "";
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.BorderStyle = BorderStyle.FixedSingle;
                    lbl.BackColor = Color.White;

                    tableLayoutPanel1.Controls.Add(lbl, c, r);
                    letters[r, c] = lbl;
                }
            }
        }
        void Start()
        {
            Random rnd = new Random();
            Word = wordList[rnd.Next(wordList.Count)];
            currentRow = 0;
            textBox1.Text = "";

            for (int r = 0; r < 6; r++)
                for (int c = 0; c < 5; c++)
                {
                    letters[r, c].Text = "";
                    letters[r, c].BackColor = Color.White;
                }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string guess = textBox1.Text.ToUpper();

            if (guess.Length != 5)
            {
                MessageBox.Show("Enter a 5-letter word!");
                return;
            }

            if (currentRow >= 6)
                return;

            for (int i = 0; i < 5; i++)
            {
                letters[currentRow, i].Text = guess[i].ToString();

                if (guess[i] == Word[i])
                    letters[currentRow, i].BackColor = Color.Green;
                else if (Word.Contains(guess[i]))
                    letters[currentRow, i].BackColor = Color.Yellow;
                else
                    letters[currentRow, i].BackColor = Color.LightGray;
            }

            if (guess == Word)
            {
                button1.Enabled = false;
                return;
            }

            currentRow++;
            textBox1.Text = "";

            if (currentRow == 6)
            {
                textBox1.Text = $"Game Over! Word was " + Word;
                button1.Enabled = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.MaxLength = 5;
            textBox1.CharacterCasing = CharacterCasing.Upper;
        }
    }
}
