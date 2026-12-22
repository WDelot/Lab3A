using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_Collections
{
    // Виконав: Дубров Денис, студент групи ІПЗ-41/1
    // Варіант: 7
    // Перший клас: Виставка (поля: Назва, Прізвище художника), колекція: List<Day>
    // Другий клас: День (поля: Кількість відвідувачів, Коментар)
    // Основне завдання:
    //   1) Сумарна кількість відвідувачів
    //   2) День з найменшою кількістю відвідувачів
    //   3) Список коментарів з певним словом

    public class ExhibitionDay
    {
        private int _visitors;
        private string _comment;

        public int Visitors
        {
            get => _visitors;
            set => _visitors = value >= 0 ? value : throw new ArgumentException("Кількість відвідувачів не може бути від'ємною.");
        }

        public string Comment
        {
            get => _comment;
            set => _comment = value ?? string.Empty;
        }

        public ExhibitionDay(int visitors, string comment)
        {
            Visitors = visitors;
            Comment = comment;
        }

        public void ShowData()
        {
            Console.WriteLine($"Відвідувачів: {Visitors,4} | Коментар: {Comment}");
        }
    }

    public class Exhibition
    {
        private string _name;
        private string _artistLastName;
        private List<ExhibitionDay> _days = new List<ExhibitionDay>();

        public string Name
        {
            get => _name;
            set => _name = value ?? string.Empty;
        }

        public string ArtistLastName
        {
            get => _artistLastName;
            set => _artistLastName = value ?? string.Empty;
        }

        public IReadOnlyList<ExhibitionDay> Days => _days.AsReadOnly();

        public Exhibition(string name, string artistLastName)
        {
            Name = name;
            ArtistLastName = artistLastName;
        }

        public void AddDay(ExhibitionDay day)
        {
            _days.Add(day);
        }

        public ExhibitionDay GetDay(int index)
        {
            return _days[index];
        }

        public void ShowAllData()
        {
            Console.WriteLine($"Виставка: «{Name}» | Художник: {ArtistLastName}");
            Console.WriteLine(new string('-', 60));
            foreach (var day in _days)
            {
                day.ShowData();
            }
        }

        // 1. Сумарна кількість відвідувачів
        public int GetTotalVisitors()
        {
            return _days.Sum(d => d.Visitors);
        }

        // 2. День з найменшою кількістю відвідувачів
        public ExhibitionDay? GetDayWithMinVisitors()
        {
            if (_days.Count == 0) return null;
            return _days.OrderBy(d => d.Visitors).First();
        }

        // 3. Список коментарів з певним словом
        public List<string> GetCommentsContainingWord(string word)
        {
            return _days
                .Where(d => d.Comment.Contains(word, StringComparison.OrdinalIgnoreCase))
                .Select(d => d.Comment)
                .ToList();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №3 (Варіант 7) — Дубров Денис, група ІПЗ-41/1");
            Console.WriteLine("Класи «Виставка» та «День», колекція List<T>\n");

            Exhibition exhibition = new Exhibition("Барви Карпат", "Коваленко");
            exhibition.AddDay(new ExhibitionDay(120, "Урочисте відкриття виставки, багато гостей"));
            exhibition.AddDay(new ExhibitionDay(85, "Дощовий день, спокійна атмосфера"));
            exhibition.AddDay(new ExhibitionDay(210, "Вихідний день, аншлаг і екскурсії"));
            exhibition.AddDay(new ExhibitionDay(64, "Тихий день, відвідувачі хвалили пейзажі"));
            exhibition.AddDay(new ExhibitionDay(155, "Майстер-клас від художника, цікавий день"));

            exhibition.ShowAllData();
            Console.WriteLine();

            Console.WriteLine($"Сумарна кількість відвідувачів: {exhibition.GetTotalVisitors()}");

            var minDay = exhibition.GetDayWithMinVisitors();
            if (minDay != null)
            {
                Console.WriteLine("\nДень з найменшою кількістю відвідувачів:");
                minDay.ShowData();
            }

            string searchWord = "день";
            Console.WriteLine($"\nКоментарі зі словом «{searchWord}»:");
            foreach (var c in exhibition.GetCommentsContainingWord(searchWord))
            {
                Console.WriteLine($"  - {c}");
            }
        }
    }
}
