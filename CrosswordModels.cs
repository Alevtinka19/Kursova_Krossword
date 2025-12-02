using System.Collections.Generic;

namespace Kursova
{
    public enum Direction
    {
        Horizontal,
        Vertical
    }

    public class CrosswordCell
    {
        public char Letter { get; set; }
        public bool IsEmpty { get; set; }
        public int QuestionNumber { get; set; }

        public CrosswordCell()
        {
            IsEmpty = true;
            QuestionNumber = 0;
        }
    }

    public class CrosswordQuestion
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public Direction Direction { get; set; }
        public bool IsSolved { get; set; }
    }

    public class CrosswordGrid
    {
        public int Size { get; private set; }
        private CrosswordCell[,] grid;
        private int questionCounter = 1;

        public CrosswordGrid(int size)
        {
            Size = size;
            grid = new CrosswordCell[size, size];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    grid[i, j] = new CrosswordCell();
                }
            }
        }

        public CrosswordCell GetCell(int row, int col)
        {
            if (row >= 0 && row < Size && col >= 0 && col < Size)
                return grid[row, col];
            return null;
        }

        public bool CanPlaceWord(string word, int row, int col, Direction direction)
        {
            if (direction == Direction.Horizontal)
            {
                if (col + word.Length > Size) return false;

                for (int i = 0; i < word.Length; i++)
                {
                    var cell = grid[row, col + i];
                    if (!cell.IsEmpty && cell.Letter != word[i])
                        return false;
                }
            }
            else
            {
                if (row + word.Length > Size) return false;

                for (int i = 0; i < word.Length; i++)
                {
                    var cell = grid[row + i, col];
                    if (!cell.IsEmpty && cell.Letter != word[i])
                        return false;
                }
            }
            return true;
        }

        public void PlaceWord(string word, int row, int col, Direction direction)
        {
            if (!CanPlaceWord(word, row, col, direction)) return;

            grid[row, col].QuestionNumber = questionCounter++;

            if (direction == Direction.Horizontal)
            {
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row, col + i].Letter = word[i];
                    grid[row, col + i].IsEmpty = false;
                }
            }
            else
            {
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row + i, col].Letter = word[i];
                    grid[row + i, col].IsEmpty = false;
                }
            }
        }

        public void RevealWord(string word, int row, int col, Direction direction)
        {
            if (direction == Direction.Horizontal)
            {
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row, col + i].Letter = word[i];
                    grid[row, col + i].IsEmpty = false;
                }
            }
            else
            {
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row + i, col].Letter = word[i];
                    grid[row + i, col].IsEmpty = false;
                }
            }
        }
    }
}