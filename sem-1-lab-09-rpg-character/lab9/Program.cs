using System;
using System.IO;

public class Character
{
    public string Name { get; }
    public string Class { get; }
    public int MaxHealth { get; }

    private int _health;
    private int _level;
    private int _experience;
    private int _gold;
    private int _strength;
    private int _defense;

    public int Health
    {
        get { return _health; }
        private set
        {
            if (value < 0) throw new ArgumentException("Здоровье не может быть отрицательным!");
            if (value > MaxHealth) throw new ArgumentException("Здоровье не может быть больше максимального!");
            _health = value;
        }
    }

    public int Level
    {
        get { return _level; }
        private set
        {
            if (value < _level) throw new ArgumentException("Уровень не может уменьшаться!");
            _level = value;
        }
    }

    public int Experience
    {
        get { return _experience; }
        private set
        {
            if (value < 0) throw new ArgumentException("Опыт не может быть отрицательным!");
            _experience = value;
        }
    }

    public int Gold
    {
        get { return _gold; }
        private set
        {
            if (value < 0) throw new ArgumentException("Золото не может быть отрицательным!");
            _gold = value;
        }
    }

    public int Strength { get { return _strength; } }
    public int Defense { get { return _defense; } }

    public Character(string name, string characterClass, int maxHealth, int level, int exp, int gold, int str, int def)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым!");

        Name = name;
        Class = characterClass;
        MaxHealth = maxHealth;
        _health = maxHealth;
        _level = level;
        _experience = exp;
        _gold = gold;
        _strength = str;
        _defense = def;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0) throw new ArgumentException("Урон не может быть отрицательным!");
        Health -= damage;
        if (Health == 0) Console.WriteLine($"{Name} погиб!");
    }

    public void Heal(int amount)
    {
        if (amount < 0) throw new ArgumentException("Лечение не может быть отрицательным!");
        Health += amount;
    }

    public void AddExperience(int amount)
    {
        if (amount < 0) throw new ArgumentException("Опыт не может быть отрицательным!");
        Experience += amount;
        while (Experience >= Level * 100)
        {
            Experience -= Level * 100;
            Level++;
            Console.WriteLine($"{Name} достиг {Level} уровня!");
        }
    }

    public void AddGold(int amount)
    {
        if (amount < 0) throw new ArgumentException("Золото не может быть отрицательным!");
        Gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0) throw new ArgumentException("Сумма не может быть отрицательной!");
        if (amount > Gold) throw new InvalidOperationException("Недостаточно золота!");
        Gold -= amount;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"\n--- ИНФОРМАЦИЯ ---");
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Класс: {Class}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Опыт: {Experience}");
        Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
        Console.WriteLine($"Золото: {Gold}");
        Console.WriteLine($"Сила: {Strength}");
        Console.WriteLine($"Защита: {Defense}");
    }
}

internal class Program
{
    static void Main()
    {
        Character player = null;

        if (File.Exists("character.txt"))
        {
            string line = File.ReadAllText("character.txt").Trim();
            string[] parts = line.Split('|');

            try
            {
                player = new Character(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    int.Parse(parts[3]),
                    int.Parse(parts[4]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]),
                    int.Parse(parts[7])
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при загрузке персонажа: " + ex.Message);
                return;
            }
        }
        else
        {
            Console.WriteLine("Файл character.txt не найден. Создан стандартный персонаж.");
            player = new Character("Hero", "Warrior", 100, 1, 0, 50, 10, 5);
        }

        while (true)
        {
            Console.WriteLine("\n1 - Показать информацию о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");
            string choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    player.PrintInfo();
                }
                else if (choice == "2")
                {
                    Console.Write("Введите количество полученного урона: ");
                    int dmg = int.Parse(Console.ReadLine());
                    player.TakeDamage(dmg);
                }
                else if (choice == "3")
                {
                    Console.Write("Введите количество восстановленного здоровья: ");
                    int heal = int.Parse(Console.ReadLine());
                    player.Heal(heal);
                }
                else if (choice == "4")
                {
                    Console.Write("Введите количество полученного опыта: ");
                    int exp = int.Parse(Console.ReadLine());
                    player.AddExperience(exp);
                }
                else if (choice == "5")
                {
                    Console.Write("Введите количество полученного золота: ");
                    int gold = int.Parse(Console.ReadLine());
                    player.AddGold(gold);
                }
                else if (choice == "6")
                {
                    Console.Write("Введите сумму для траты: ");
                    int gold = int.Parse(Console.ReadLine());
                    player.SpendGold(gold);
                }
                else if (choice == "7")
                {
                    Console.WriteLine("Уровень повышается через получение опыта.");
                }
                else if (choice == "0")
                {
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}