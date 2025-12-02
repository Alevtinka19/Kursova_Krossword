using Kursova.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kursova
{
    public partial class MainForm : Form
    {
        private BaseCrosswordGrid crosswordGrid;
        private List<BaseCrosswordQuestion> questions;
        private int currentQuestionIndex = 0;
        private int totalPoints = 0;
        private string difficulty;

        public MainForm(string selectedDifficulty)
        {
            InitializeComponent();
            difficulty = selectedDifficulty;
            SetupDifficulty();
            InitializeCrossword();
            UpdateGridDisplay();
            UpdateQuestionsList();
            ShowCurrentQuestion();
            UpdatePointsDisplay();
        }

        private void CheckForCompletion()
        {
            // Проверяем, все ли вопросы решены
            bool allSolved = questions.All(q => q.IsSolved);

            if (allSolved && questions.Count > 0)
            {
                ShowCongratulations();
            }
        }
        private void ShowCongratulations()
        {
            // Считаем дополнительную статистику
            int hardQuestions = questions.Count(q => q is HardCrosswordQuestion);
            int solvedHardQuestions = questions.Count(q => q is HardCrosswordQuestion && q.IsSolved);

            string performance = totalPoints >= 50 ? "Отлично" :
                                totalPoints >= 30 ? "Хорошо" : "Нормально";

            string message = $@"ПОЗДРАВЛЯЕМ!

            Вы успешно разгадали весь кроссворд!

            ВАША СТАТИСТИКА:
            • Уровень сложности: {difficulty}
            • Всего слов: {questions.Count}
            • Сложных слов: {hardQuestions}
            • Набрано очков: {totalPoints}
            • Результат: {performance}

            Уровень: {GetCongratulationMessage(totalPoints)}

            Хотите сыграть еще?";

            string caption = "Кроссворд завершен!";

            DialogResult result = MessageBox.Show(message, caption,
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                newGameButton_Click(null, EventArgs.Empty);
            }
            else
            {
                // Можно добавить дополнительные действия при "Нет"
                statusLabel.Text = "Спасибо за игру!";
            }
        }

        private string GetCongratulationMessage(int points)
        {
            if (points >= 80)
                return "Великолепный результат! Вы настоящий мастер кроссвордов!";
            else if (points >= 60)
                return "Отличная работа! Вы очень внимательны!";
            else if (points >= 40)
                return "Хороший результат! Продолжайте в том же духе!";
            else if (points >= 20)
                return "Неплохо! С каждой игрой будет получаться лучше!";
            else
                return "Первый шаг к мастерству! Попробуйте еще раз!";
        }
        private void SetupDifficulty()
        {
            switch (difficulty)
            {
                case "Сложный":
                    this.BackColor = Color.LightCoral;
                    this.Text = "Сканворд - Сложный уровень";
                    break;
                case "Средний":
                    this.BackColor = Color.LightYellow;
                    this.Text = "Сканворд - Средний уровень";
                    break;
                default:
                    this.BackColor = Color.LightGreen;
                    this.Text = "Сканворд - Легкий уровень";
                    break;
            }
        }

        private void InitializeCrossword()
        {
            try
            {
                // Получаем размер сетки и количество слов
                int gridSize = DictionaryManager.GetGridSizeForDifficulty(difficulty);
                int wordCount = DictionaryManager.GetWordCountForDifficulty(difficulty);

                // Создаем сетку
                crosswordGrid = new CrosswordGrid(gridSize);

                // Получаем слова из словаря
                var crosswordWords = DictionaryManager.GetWordsForDifficulty(difficulty, wordCount);

                // Автоматически размещаем слова в сетке
                var wordList = crosswordWords.Select(w => w.Word).ToList();
                var placedWords = crosswordGrid.AutoPlaceWords(wordList);

                // ДОБАВЛЯЕМ: Скрываем все буквы после размещения
                HideAllLetters();

                // Создаем вопросы для размещенных слов
                questions = new List<BaseCrosswordQuestion>();

                for (int i = 0; i < placedWords.Count; i++)
                {
                    var placedWord = placedWords[i];
                    var wordInfo = crosswordWords.First(w => w.Word == placedWord.Word);

                    BaseCrosswordQuestion question = difficulty == "Сложный"
                        ? new HardCrosswordQuestion()
                        : new CrosswordQuestion();

                    question.Question = wordInfo.Question;
                    question.Answer = placedWord.Word;
                    question.Row = placedWord.Row;
                    question.Column = placedWord.Column;
                    question.Direction = placedWord.Direction;

                    questions.Add(question);
                }

                // Инициализируем DataGridView с правильным размером
                InitializeDataGridView(gridSize);

                // Показываем информацию о размещенных словах
                statusLabel.Text = $"Размещено {placedWords.Count} из {wordCount} слов";

                if (placedWords.Count < wordCount)
                {
                    statusLabel.Text += $" (не размещено: {wordCount - placedWords.Count})";
                    statusLabel.ForeColor = Color.Orange;
                }
            }
            catch (Exception)
            {
                // Создаем простой кроссворд при ошибке
                CreateFallbackCrossword();
            }
        }

        private void CreateFallbackCrossword()
        {
            int gridSize = 8;
            crosswordGrid = new CrosswordGrid(gridSize);
            questions = new List<BaseCrosswordQuestion>();

            // Простые слова для всех уровней при ошибке
            AddQuestion("Город в России", "МОСКВА", 0, 0, Direction.Horizontal);
            AddQuestion("Большая река", "ВОЛГА", 2, 1, Direction.Vertical);
            AddQuestion("Домашнее животное", "КОТ", 4, 3, Direction.Horizontal);

            InitializeDataGridView(gridSize);
            statusLabel.Text = "Кроссворд загружен";
        }

        private void AddQuestion(string questionText, string answer, int row, int col, Direction direction)
        {
            var question = new CrosswordQuestion
            {
                Question = questionText,
                Answer = answer,
                Row = row,
                Column = col,
                Direction = direction
            };
            crosswordGrid.PlaceWord(answer, row, col, direction);
            questions.Add(question);
        }
        private void HideAllLetters()
        {
            if (crosswordGrid == null) return;

            for (int i = 0; i < crosswordGrid.Size; i++)
            {
                for (int j = 0; j < crosswordGrid.Size; j++)
                {
                    var cell = crosswordGrid.GetCell(i, j);
                    if (cell != null && !cell.IsEmpty && cell.QuestionNumber == 0)
                    {
                        // Скрываем все буквы, которые не являются началом слова
                        cell.Letter = '\0';
                    }
                }
            }
        }
        private void InitializeDataGridView(int gridSize)
        {
            if (gridView == null) return;

            gridView.Columns.Clear();
            gridView.Rows.Clear();

            // Автоматически подбираем размер ячейки
            int cellSize = 35;
            if (gridSize > 10) cellSize = 30;
            if (gridSize > 12) cellSize = 25;

            for (int i = 0; i < gridSize; i++)
            {
                gridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Width = cellSize,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }

            gridView.Rows.Add(gridSize);
            for (int i = 0; i < gridSize; i++)
            {
                gridView.Rows[i].Height = cellSize;
            }

            // Настраиваем отображение
            gridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (gridSize <= 8)
                gridView.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            else if (gridSize <= 10)
                gridView.DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            else
                gridView.DefaultCellStyle.Font = new Font("Arial", 8, FontStyle.Bold);
        }

        private void UpdateGridDisplay()
        {
            if (crosswordGrid == null || gridView == null) return;

            for (int i = 0; i < crosswordGrid.Size; i++)
            {
                for (int j = 0; j < crosswordGrid.Size; j++)
                {
                    var cell = crosswordGrid.GetCell(i, j);
                    if (cell == null) continue;

                    // Сбрасываем стиль
                    gridView[j, i].Style.BackColor = Color.White;
                    gridView[j, i].Style.Font = gridView.DefaultCellStyle.Font;
                    gridView[j, i].Value = "";

                    if (cell.IsEmpty)
                    {
                        // Пустая ячейка
                        gridView[j, i].Style.BackColor = Color.White;
                    }
                    else if (cell.QuestionNumber > 0 && cell.Letter != '\0')
                    {
                        // Ячейка с номером вопроса и буквой - показываем номер сверху, букву снизу
                        gridView[j, i].Value = $"{cell.QuestionNumber}\n{cell.Letter}";
                        gridView[j, i].Style.BackColor = Color.LightYellow;
                        gridView[j, i].Style.Font = new Font("Arial", 8, FontStyle.Bold);
                    }
                    else if (cell.QuestionNumber > 0)
                    {
                        // Только номер вопроса (буква скрыта)
                        gridView[j, i].Value = cell.QuestionNumber.ToString();
                        gridView[j, i].Style.BackColor = Color.LightYellow;
                        gridView[j, i].Style.Font = new Font("Arial", 8, FontStyle.Bold);
                    }
                    else if (cell.Letter != '\0')
                    {
                        // Раскрытая буква (после правильного ответа)
                        gridView[j, i].Value = cell.Letter.ToString();
                        gridView[j, i].Style.BackColor = Color.LightGray;
                    }
                    else
                    {
                        // Скрытая буква (показываем пусто)
                        gridView[j, i].Style.BackColor = Color.LightBlue;
                    }
                }
            }
        }

        private void UpdateQuestionsList()
        {
            if (questionsListBox == null) return;

            questionsListBox.Items.Clear();
            for (int i = 0; i < questions.Count; i++)
            {
                string status = questions[i].IsSolved ? "✓" : "○";
                string difficulty = questions[i] is HardCrosswordQuestion ? "[Сложный]" : "[Легкий]";
                questionsListBox.Items.Add($"{status} {difficulty} {i + 1}. {questions[i].Question}");
            }
        }

        private void ShowCurrentQuestion()
        {
            if (currentQuestionIndex >= 0 && currentQuestionIndex < questions.Count)
            {
                var currentQuestion = questions[currentQuestionIndex];
                questionTextBox.Text = $"{currentQuestionIndex + 1}. {currentQuestion.Question}";
                questionNumberLabel.Text = $"Вопрос {currentQuestionIndex + 1} из {questions.Count}";
                answerTextBox.Text = "";
                answerTextBox.Focus();

                if (questionsListBox != null)
                    questionsListBox.SelectedIndex = currentQuestionIndex;

                statusLabel.Text = "Введите ответ...";
                statusLabel.ForeColor = Color.Blue;
            }
        }

        private void UpdatePointsDisplay()
        {
            if (pointsLabel != null)
                pointsLabel.Text = $"Очки: {totalPoints}";
        }

        private void questionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (questionsListBox.SelectedIndex >= 0)
            {
                currentQuestionIndex = questionsListBox.SelectedIndex;
                ShowCurrentQuestion();
            }
        }

        private void answerTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                checkButton_Click(sender, e);
                e.Handled = true;
            }
        }

        private void checkButton_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex >= 0 && currentQuestionIndex < questions.Count)
            {
                var currentQuestion = questions[currentQuestionIndex];
                string userAnswer = answerTextBox.Text.Trim().ToUpper();

                if (userAnswer == currentQuestion.Answer)
                {
                    crosswordGrid.RevealWord(currentQuestion.Answer,
                        currentQuestion.Row, currentQuestion.Column, currentQuestion.Direction);

                    UpdateGridDisplay();
                    statusLabel.Text = "Правильно!";
                    statusLabel.ForeColor = Color.Green;

                    currentQuestion.IsSolved = true;
                    totalPoints += currentQuestion.CalculatePoints();
                    UpdatePointsDisplay();
                    UpdateQuestionsList();

                    // ПРОВЕРЯЕМ ЗАВЕРШЕНИЕ КРОССВОРДА
                    CheckForCompletion();

                    if (currentQuestionIndex < questions.Count - 1)
                    {
                        currentQuestionIndex++;
                        ShowCurrentQuestion();
                    }
                    else
                    {
                        statusLabel.Text = "Поздравляем! Вы завершили кроссворд!";
                    }
                }
                else
                {
                    statusLabel.Text = "Неверно. Попробуйте еще раз.";
                    statusLabel.ForeColor = Color.Red;
                }
            }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                ShowCurrentQuestion();
                statusLabel.Text = $"Вопрос {currentQuestionIndex + 1}";
            }
        }

        private void prevButton_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                ShowCurrentQuestion();
                statusLabel.Text = $"Вопрос {currentQuestionIndex + 1}";
            }
        }

        private void showHintButton_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex >= 0 && currentQuestionIndex < questions.Count)
            {
                var question = questions[currentQuestionIndex];
                string hint = question.GetHint();
                answerTextBox.Text = hint;
                statusLabel.Text = "Подсказка показана!";
                statusLabel.ForeColor = Color.Orange;
            }
        }

        private void solveButton_Click(object sender, EventArgs e)
        {
            foreach (var question in questions)
            {
                crosswordGrid.RevealWord(question.Answer, question.Row, question.Column, question.Direction);
                question.IsSolved = true;
            }
            UpdateGridDisplay();
            UpdateQuestionsList();
            statusLabel.Text = "Все слова раскрыты!";
            statusLabel.ForeColor = Color.Red;

            // ПРОВЕРЯЕМ ЗАВЕРШЕНИЕ
            CheckForCompletion();
        }

        private void newGameButton_Click(object sender, EventArgs e)
        {
            currentQuestionIndex = 0;
            totalPoints = 0;
            InitializeCrossword();
            UpdateGridDisplay();
            UpdateQuestionsList();
            ShowCurrentQuestion();
            UpdatePointsDisplay();
            statusLabel.Text = "Новая игра начата!";
            statusLabel.ForeColor = Color.Blue;
        }

        private void menuButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }
    }
}