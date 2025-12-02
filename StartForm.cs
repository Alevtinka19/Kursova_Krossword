using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursova
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent(); // инициализируем коммпоненты формы
        }

        private void startButton_Click(object sender, EventArgs e)  // обработчик события нажатия на кнопку "Начать игру"
        {
            string difficulty = difficultyComboBox.SelectedItem?.ToString() ?? "Легкий";
            MainForm gameForm = new MainForm(difficulty);
            gameForm.Show();
            this.Hide();

            gameForm.FormClosed += (s, args) => this.Show();
        }

        private void rulesButton_Click(object sender, EventArgs e)  // обработчик события нажатия на кнопку "Правила игры"
        {
            string rules = @"ПРАВИЛА ИГРЫ 'СКАНВОРД':

            1. Выберите вопрос из списка или используйте кнопки 'Вперед'/'Назад'
            2. Введите ответ в текстовое поле
            3. Нажмите 'Проверить' или Enter для проверки
            4. За правильный ответ слово откроется в сетке
            5. Используйте 'Подсказку' если затрудняетесь с ответом
            6. 'Решить всё' - открывает все слова
            7. 'Новая игра' - начинает заново

            Цель: разгадать все слова кроссворда!";

            MessageBox.Show(rules, "Правила игры", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void exitButton_Click(object sender, EventArgs e)  // обработчик события нажатия кнопки "Выход"
        {
            Application.Exit();
        }
    }
}
