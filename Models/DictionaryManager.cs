using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Models
{
    public static class DictionaryManager
    {
        // Основной словарь, хранящий слова по уровням сложности
        // Структура: Сложность -> Слово -> Вопрос/определение
        private static Dictionary<string, Dictionary<string, string>> wordDictionary;
        
        // Инициализирует словарь при запуске приложения
        static DictionaryManager()
        {
            LoadDictionaryFromFile();
        }
        //Загрузка словоря
        private static void LoadDictionaryFromFile()
        {
            // Инициализируем структуру словаря с тремя уровнями сложности
            wordDictionary = new Dictionary<string, Dictionary<string, string>>
            {
                { "Легкий", new Dictionary<string, string>() },
                { "Средний", new Dictionary<string, string>() },
                { "Сложный", new Dictionary<string, string>() }
            };

            try
            {
                string filePath = "dictionary.txt";
                if (File.Exists(filePath)) //Проверка существования файла
                {
                    var lines = File.ReadAllLines(filePath);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(':'); // Обрабатываем каждую строку формата: Сложность:Слово=Вопрос
                        if (parts.Length == 2)
                        {
                            var difficulty = parts[0].Trim();
                            var wordData = parts[1].Split('=');
                            if (wordData.Length == 2 && wordDictionary.ContainsKey(difficulty))
                            {
                                var word = wordData[0].Trim();
                                var question = wordData[1].Trim();
                                wordDictionary[difficulty][word] = question;
                            }
                        }
                    }
                }
                else
                {
                    //Если файла нет, используем встроенный словарь
                    LoadDefaultDictionary();
                }
            }
            catch
            {
                //При ошибке загрузки используем встроенный словарь
                LoadDefaultDictionary();
            }
        }

        private static void LoadDefaultDictionary()
        {
            //Резервный встроенный словарь
            wordDictionary = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "Легкий", new Dictionary<string, string>
                    {
                        {"КОТ", "Домашнее животное"}, {"ДОМ", "Место где живут"},
                        {"СОН", "Что видим ночью"}, {"НОС", "Орган обоняния"}
                    }
                },
                {
                    "Средний", new Dictionary<string, string>
                    {
                        {"МОСКВА", "Столица России"}, {"ВОЛГА", "Большая река"},
                        {"ПАРИЖ", "Город во Франции"}, {"ТИГР", "Полосатый хищник"}
                    }
                },
                {
                    "Сложный", new Dictionary<string, string>
                    {
                        {"СОКРАТ", "Древний философ"}, {"ШЕКСПИР", "Английский писатель"},
                        {"ЭЙНШТЕЙН", "Известный физик"}, {"ПИАНИНО", "Клавишный инструмент"}
                    }
                }
            };
        }
        //Возвращает список слов для указанного уровня сложности
        public static List<CrosswordWord> GetWordsForDifficulty(string difficulty, int count)
        {
            // Если передан некорректный уровень сложности, используем "Легкий" по умолчанию
            if (!wordDictionary.ContainsKey(difficulty))
                difficulty = "Легкий";

            var sourceDictionary = wordDictionary[difficulty];
            var random = new Random();
            // Выбираем случайные слова из доступных
            var selectedWords = sourceDictionary 
                .OrderBy(x => random.Next())// Перемешиваем слова
                .Take(count) // Отбираем нужно кол-во
                .Select(x => new CrosswordWord
                {
                    Word = x.Key,
                    Question = x.Value
                })
                .ToList();

            return selectedWords;
        }
        // Возвращает размер сетки кроссворда в зависимости от сложности
        public static int GetGridSizeForDifficulty(string difficulty)
        {
            if (difficulty == "Сложный")
                return 12;
            else if (difficulty == "Средний")
                return 10;
            else
                return 8;
        }
        // Возвращает количество слов для кроссворда в зависимости от сложности
        public static int GetWordCountForDifficulty(string difficulty)
        {
            if (difficulty == "Сложный")
                return 8;
            else if (difficulty == "Средний")
                return 6;
            else
                return 5;
        }

        // Метод для добавления новых слов в runtime
        //public static void AddWord(string difficulty, string word, string question)
        //{
        //    if (!wordDictionary.ContainsKey(difficulty))
        //        wordDictionary[difficulty] = new Dictionary<string, string>();

        //    wordDictionary[difficulty][word] = question;
        //}
    }
    // Класс, представляющий одно слово в кроссворде
    public class CrosswordWord
    {
        public string Word { get; set; } // Слово для отгадывания
        public string Question { get; set; } // Вопрос для слова
        //public bool IsUsed { get; set; } 
    }
}