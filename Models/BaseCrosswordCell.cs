using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Models
{
    // Абстрактный базовый класс для клетки кроссворда. Определяет общие свойства и методы для всех типов клеток
    public abstract class BaseCrosswordCell
    {
        public char Letter { get; set; } // Буква, содержащаяся в клетке
        public bool IsEmpty { get; set; } // Флаг, указывающий пустая клетка или нет
        public int QuestionNumber { get; set; } // Номер вопроса
        // Защищенный конструктор базового класса. Инициализирует клетку в пустое состояние по умолчанию
        protected BaseCrosswordCell()
        {
            IsEmpty = true;
            QuestionNumber = 0;
        }

        public abstract void ClearCell(); // Очистка клетки
        public virtual bool IsQuestionCell() => QuestionNumber > 0; // Проверка, является ли клетка с вопросом (Начало слова)
    }

    public class CrosswordCell : BaseCrosswordCell
    {
        public CrosswordCell() : base() { }
        // Очищает клетку, сбрасывая все ее свойства к значениям по умолчанию
        public override void ClearCell()
        {
            Letter = '\0';
            IsEmpty = true;
            QuestionNumber = 0;
        }

        public override string ToString() // Переопределение метода ToString() для удобного отображения содержимого клетки
        {
            return IsEmpty ? "" : Letter.ToString();
        }
    }
}
