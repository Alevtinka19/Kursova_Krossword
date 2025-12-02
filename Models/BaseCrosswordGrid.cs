using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Models
{
    // Абстрактный базовый класс для игровой сетки кроссворда. Определяет общий интерфейс и базовую функциональность для всех типов сеток
    public abstract class BaseCrosswordGrid
    {
        public int Size { get; protected set; }
        protected BaseCrosswordCell[,] grid;
        protected int questionCounter = 1;
        // Конструктор базового класса сетки
        protected BaseCrosswordGrid(int size)
        {
            Size = size;
            InitializeGrid();
        }

        protected abstract void InitializeGrid(); // метод для реализации сетки
        public abstract BaseCrosswordCell GetCell(int row, int col); // получение клетки по координатам
        public abstract bool CanPlaceWord(string word, int row, int col, Direction direction); // проверка возможности размещения слова в указанной позиции
        public abstract void PlaceWord(string word, int row, int col, Direction direction); // размещение слова на сетке
        public abstract void RevealWord(string word, int row, int col, Direction direction); // Раскрытие слова
        public abstract List<WordPosition> AutoPlaceWords(List<string> words); // Автоматическое размещение списка слов на сетке

        // Сбрасывает все клетки в начальное состояние и обнуляет счетчик вопросов
        public virtual void ClearGrid()
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    grid[i, j].ClearCell();
                }
            }
            questionCounter = 1;
        }
    }
    // Конкретная реализация игровой сетки кроссворда
    public class CrosswordGrid : BaseCrosswordGrid
    {
        private List<WordPosition> placedWordPositions;

        public CrosswordGrid(int size) : base(size)
        {
            placedWordPositions = new List<WordPosition>();
        }
        // Инициализация сетки - создание массива клеток типа CrosswordCell
        protected override void InitializeGrid()
        {
            grid = new CrosswordCell[Size, Size];
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    grid[i, j] = new CrosswordCell();
                }
            }
        }
        // Получение клетки с проверкой границ массива
        public override BaseCrosswordCell GetCell(int row, int col)
        {
            if (row >= 0 && row < Size && col >= 0 && col < Size)
                return grid[row, col];
            return null;
        }

        public override bool CanPlaceWord(string word, int row, int col, Direction direction)
        {
            if (direction == Direction.Horizontal)
            {
                if (col + word.Length > Size) return false;

                for (int i = 0; i < word.Length; i++)
                {
                    var cell = (CrosswordCell)grid[row, col + i];
                    if (!cell.IsEmpty && cell.Letter != word[i])
                        return false;
                }
            }
            else
            {
                if (row + word.Length > Size) return false;

                for (int i = 0; i < word.Length; i++)
                {
                    var cell = (CrosswordCell)grid[row + i, col];
                    if (!cell.IsEmpty && cell.Letter != word[i])
                        return false;
                }
            }
            return true;
        }
        // Размещение слова на сетке
        public override void PlaceWord(string word, int row, int col, Direction direction)
        {
            if (!CanPlaceWord(word, row, col, direction)) return;

            // Запоминаем позицию слова
            placedWordPositions.Add(new WordPosition
            {
                Word = word,
                Row = row,
                Column = col,
                Direction = direction
            });

            // Устанавливаем номер вопроса только для ПЕРВОЙ ячейки
            grid[row, col].QuestionNumber = questionCounter++;

            if (direction == Direction.Horizontal)
            {
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row, col + i].Letter = word[i];
                    grid[row, col + i].IsEmpty = false;

                    // СКРЫВАЕМ ВСЕ БУКВЫ ПРИ РАЗМЕЩЕНИИ
                    if (i > 0) // Все буквы кроме первой (где номер вопроса)
                    {
                        grid[row, col + i].Letter = '\0'; // Скрываем букву
                    }
                }
            }
            else
            {
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row + i, col].Letter = word[i];
                    grid[row + i, col].IsEmpty = false;

                    // СКРЫВАЕМ ВСЕ БУКВЫ ПРИ РАЗМЕЩЕНИИ
                    if (i > 0) // Все буквы кроме первой (где номер вопроса)
                    {
                        grid[row + i, col].Letter = '\0'; // Скрываем букву
                    }
                }
            }
        }

        public override void RevealWord(string word, int row, int col, Direction direction)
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

        public bool TryAutoPlaceWord(string word)
        {
            var random = new Random();
            var attempts = 0;
            const int maxAttempts = 100;

            var directions = new[] { Direction.Horizontal, Direction.Vertical };

            while (attempts < maxAttempts)
            {
                var direction = directions[random.Next(directions.Length)];
                int row, col;

                if (direction == Direction.Horizontal)
                {
                    row = random.Next(Size);
                    col = random.Next(Size - word.Length + 1);
                }
                else
                {
                    row = random.Next(Size - word.Length + 1);
                    col = random.Next(Size);
                }

                if (CanPlaceWord(word, row, col, direction))
                {
                    PlaceWord(word, row, col, direction);
                    return true;
                }

                attempts++;
            }

            return false;
        }

        public override List<WordPosition> AutoPlaceWords(List<string> words)
        {
            placedWordPositions.Clear(); // Очищаем предыдущие позиции
            var random = new Random();

            // Сортируем слова по длине (сначала длинные)
            var sortedWords = words.OrderByDescending(w => w.Length).ToList();

            foreach (var word in sortedWords)
            {
                if (!TryAutoPlaceWord(word))
                {
                    // Если не удалось разместить слово, пропускаем его
                    continue;
                }
            }

            return new List<WordPosition>(placedWordPositions);
        }


        //// Простой метод для ручного размещения слов (для отладки)
        //public void PlaceWordSimple(string word, int row, int col, Direction direction)
        //{
        //    PlaceWord(word, row, col, direction);
        //}

        public List<WordPosition> GetPlacedWords()
        {
            return new List<WordPosition>(placedWordPositions);
        }
    }
    // Класс определяющий позицию слова
    public class WordPosition
    {
        public string Word { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public Direction Direction { get; set; }
    }
}