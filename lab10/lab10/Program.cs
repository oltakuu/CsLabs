using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

public class Player
{
    public string Login { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public bool IsOnline { get; set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public override string ToString()
    {
        return $"{Login} | Lvl: {Level} | HP: {Health} | Online: {IsOnline}";
    }
}

public class GameServer
{
    public List<Player> PlayersList = new List<Player>();
    public Dictionary<string, Player> PlayersDict = new Dictionary<string, Player>();

    public void AddPlayer(Player player)
    {
        if (PlayersDict.ContainsKey(player.Login))
        {
            Console.WriteLine("Игрок с таким логином уже существует!");
            return;
        }
        PlayersList.Add(player);
        PlayersDict.Add(player.Login, player);
        Console.WriteLine("Игрок добавлен.");
    }

    public void RemovePlayer(string login)
    {
        if (!PlayersDict.ContainsKey(login))
        {
            Console.WriteLine("Игрок не найден!");
            return;
        }
        Player player = PlayersDict[login];
        PlayersList.Remove(player);
        PlayersDict.Remove(login);
        Console.WriteLine("Игрок удален.");
    }

    public void ShowAll()
    {
        if (PlayersList.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }
        foreach (var p in PlayersList)
        {
            Console.WriteLine(p);
        }
    }

    public Player FindByLogin(string login)
    {
        if (PlayersDict.ContainsKey(login))
        {
            return PlayersDict[login];
        }
        return null;
    }

    public void CompareSearchSpeed(string login)
    {
        int iterations = 10000;

        Stopwatch swList = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            foreach (var p in PlayersList)
            {
                if (p.Login == login) break;
            }
        }
        swList.Stop();

        Stopwatch swDict = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            PlayersDict.TryGetValue(login, out _);
        }
        swDict.Stop();

        Console.WriteLine($"\nСравнение скорости ({iterations} итераций):");
        Console.WriteLine($"Поиск в списке: {swList.Elapsed.TotalMilliseconds} мс");
        Console.WriteLine($"Поиск в словаре: {swDict.Elapsed.TotalMilliseconds} мс");
    }

    public static GameServer Load(string path)
    {
        var server = new GameServer();
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не найден, создан пустой сервер.");
            return server;
        }

        string[] lines = File.ReadAllLines(path);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            if (parts.Length < 4) continue;

            var player = new Player(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), bool.Parse(parts[3]));
            server.PlayersList.Add(player);
            if (!server.PlayersDict.ContainsKey(player.Login))
                server.PlayersDict.Add(player.Login, player);
        }
        Console.WriteLine($"Загружено игроков: {server.PlayersList.Count}");
        return server;
    }
}

class Program
{
    static void Main()
    {
        GameServer server = GameServer.Load("players.csv");

        while (true)
        {
            Console.WriteLine("\n1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию");
            Console.WriteLine("7 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");
            string choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    Console.Write("Логин: "); string login = Console.ReadLine();
                    Console.Write("Уровень: "); int lvl = int.Parse(Console.ReadLine());
                    Console.Write("Здоровье: "); int hp = int.Parse(Console.ReadLine());
                    Console.Write("Онлайн (true/false): ");
                    bool online;
                    while (!bool.TryParse(Console.ReadLine(), out online))
                    {
                        Console.WriteLine("Ошибка! Введите true или false:");
                    }
                    server.AddPlayer(new Player(login, lvl, hp, online));
                }
                else if (choice == "2")
                {
                    Console.Write("Логин: "); string login = Console.ReadLine();
                    server.RemovePlayer(login);
                }
                else if (choice == "3")
                {
                    server.ShowAll();
                }
                else if (choice == "4")
                {
                    Console.Write("Логин: "); string login = Console.ReadLine();
                    var p = server.FindByLogin(login);
                    if (p != null) Console.WriteLine(p);
                    else Console.WriteLine("Не найден.");
                }
                else if (choice == "5")
                {
                    Console.Write("Логин: "); string login = Console.ReadLine();
                    var p = server.FindByLogin(login);
                    if (p == null) { Console.WriteLine("Не найден."); continue; }

                    Console.Write("Новый уровень (Enter - пропустить): ");
                    string lvlStr = Console.ReadLine();
                    if (lvlStr != "") p.Level = int.Parse(lvlStr);

                    Console.Write("Новое здоровье (Enter - пропустить): ");
                    string hpStr = Console.ReadLine();
                    if (hpStr != "") p.Health = int.Parse(hpStr);
                }
                else if (choice == "6")
                {
                    Console.Write("Логин: "); string login = Console.ReadLine();
                    var p = server.FindByLogin(login);
                    if (p != null) Console.WriteLine(p);
                    else Console.WriteLine("Не найден.");
                }
                else if (choice == "7")
                {
                    Console.Write("Логин для теста: "); string login = Console.ReadLine();
                    server.CompareSearchSpeed(login);
                }
                else if (choice == "0") break;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}