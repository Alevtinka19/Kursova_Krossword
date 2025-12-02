using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Models
{
    public enum Direction  // определяем ориентацию слова в поле
    {
        Horizontal,
        Vertical
    }
    // Абстрактный базовый класс для вопроса/задания в кроссворде
    public abstract class BaseCrosswordQuestion
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Row { get; set; }  // Номер сроки начала слова
        public int Column { get; set; } // Номер столбца начала слова
        public Direction Direction { get; set; } // Направление
        public bool IsSolved { get; set; } // Решён или нет пользователем
        public int Points { get; protected set; }
        // Инициализирует значения по умолчанию для всех вопросов
        protected BaseCrosswordQuestion()
        {
            Points = 10;
            IsSolved = false;
        }

        public abstract int CalculatePoints(); // Подсчёт очков
        public virtual string GetHint() => Answer.Substring(0, 1) + new string('*', Answer.Length - 1);
    }
    // Стандартный класс вопроса кроссворда. Базовая реализация для обычных вопросов средней сложности
    public class CrosswordQuestion : BaseCrosswordQuestion
    {
        public CrosswordQuestion() : base()
        {
            Points = 10; // Стандартные 10 очков за обычный вопрос
        }

        public override int CalculatePoints() // Если вопрос решён, начисляем очки
        {
            return IsSolved ? Points : 0;
        }

        public override string GetHint()
        {
            if (Answer.Length <= 2)
                return base.GetHint();

            return Answer[0] + new string('*', Answer.Length - 2) + Answer[Answer.Length - 1];
        }
    }
    // Реализация для сложного уровня
    public class HardCrosswordQuestion : CrosswordQuestion
    {
        public HardCrosswordQuestion() : base()
        {
            Points = 20;
        }

        public override string GetHint()
        {
            return Answer.Substring(0, 1) + new string('*', Answer.Length - 1);
        }
    }
}