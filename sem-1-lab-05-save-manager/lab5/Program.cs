using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

public class SaveEntry
{
    public string Name { get; set; }
    public string FileName { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; }
    public int Health { get; set; }
    public List<string> Inventory { get; set; }
}

public class Program
{
    static string indexFile = "index.json";
    static string savesDir = "saves";
    static string backupsDir = "backups";

    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine("Нет файла index.json");
            return new List<SaveEntry>();
        }
        try
        {
            string json = File.ReadAllText(indexPath);
            return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
        }
        catch
        {
            Console.WriteLine("Ошибка в index.json");
            return new List<SaveEntry>();
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(path))
        {
            Console.WriteLine("Нет файла " + entry.FileName);
            return null;
        }
        try
        {
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<SaveData>(json);
        }
        catch
        {
            Console.WriteLine("Ошибка в " + entry.FileName);
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("Имя: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("Координаты: " + save.Position.X + ", " + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);
        Console.Write("Инвентарь: ");
        for (int i = 0; i < save.Inventory.Count; i++)
        {
            Console.Write(save.Inventory[i]);
            if (i < save.Inventory.Count - 1) Console.Write(", ");
        }
        Console.WriteLine();
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry e in entries)
        {
            if (e.Name.ToLower() == name.ToLower()) return e;
        }
        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(Path.Combine(savesDirectory, entry.FileName), json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        string json = JsonConvert.SerializeObject(entries, Formatting.Indented);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        Directory.CreateDirectory(backupsDirectory);
        string src = Path.Combine(savesDirectory, entry.FileName);
        string dst = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(src))
        {
            Console.WriteLine("Нет файла сохранения");
            return;
        }
        File.Copy(src, dst, true);
        Console.WriteLine("Копия создана");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string src = Path.Combine(backupsDirectory, entry.FileName);
        string dst = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(src))
        {
            Console.WriteLine("Нет резервной копии");
            return;
        }
        File.Copy(src, dst, true);
        Console.WriteLine("Восстановлено");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            Console.WriteLine("Файл уже удалён");
        }
        entries.Remove(entry);
        SaveIndex(indexPath, entries);
    }

    public static void Main()
    {
        Directory.CreateDirectory(savesDir);
        Directory.CreateDirectory(backupsDir);

        List<SaveEntry> entries = LoadIndex(indexFile);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Список сохранений");
            Console.WriteLine("2. Посмотреть сохранение");
            Console.WriteLine("3. Изменить сохранение");
            Console.WriteLine("4. Создать копию");
            Console.WriteLine("5. Восстановить копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выход");
            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                if (entries.Count == 0) Console.WriteLine("Пусто");
                foreach (SaveEntry e in entries)
                {
                    Console.WriteLine(e.Name + " -> " + e.FileName + " (" + e.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss") + ")");
                }
            }
            else if (choice == "2")
            {
                Console.Write("Имя сохранения: ");
                string name = Console.ReadLine();
                SaveEntry entry = FindByName(entries, name);
                if (entry == null)
                {
                    Console.WriteLine("Не найдено");
                    continue;
                }
                SaveData save = LoadSave(savesDir, entry);
                if (save != null) PrintSave(entry, save);
            }
            else if (choice == "3")
            {
                Console.Write("Имя сохранения: ");
                string name = Console.ReadLine();
                SaveEntry entry = FindByName(entries, name);
                if (entry == null)
                {
                    Console.WriteLine("Не найдено");
                    continue;
                }
                SaveData save = LoadSave(savesDir, entry);
                if (save == null) continue;

                Console.Write("Новая карта (Enter - пропустить): ");
                string map = Console.ReadLine();
                if (map != "") save.Map = map;

                Console.Write("X (Enter - пропустить): ");
                string x = Console.ReadLine();
                if (x != "") save.Position.X = int.Parse(x);

                Console.Write("Y (Enter - пропустить): ");
                string y = Console.ReadLine();
                if (y != "") save.Position.Y = int.Parse(y);

                Console.Write("Здоровье (Enter - пропустить): ");
                string hp = Console.ReadLine();
                if (hp != "") save.Health = int.Parse(hp);

                Console.Write("Добавить предмет (Enter - пропустить): ");
                string item = Console.ReadLine();
                if (item != "") save.Inventory.Add(item);

                SaveGame(savesDir, entry, save);
                entry.UpdatedAt = DateTime.Now;
                SaveIndex(indexFile, entries);
                Console.WriteLine("Сохранено");
            }
            else if (choice == "4")
            {
                Console.Write("Имя сохранения: ");
                string name = Console.ReadLine();
                SaveEntry entry = FindByName(entries, name);
                if (entry == null)
                {
                    Console.WriteLine("Не найдено");
                    continue;
                }
                CreateBackup(savesDir, backupsDir, entry);
            }
            else if (choice == "5")
            {
                Console.Write("Имя сохранения: ");
                string name = Console.ReadLine();
                SaveEntry entry = FindByName(entries, name);
                if (entry == null)
                {
                    Console.WriteLine("Не найдено");
                    continue;
                }
                RestoreBackup(savesDir, backupsDir, entry);
            }
            else if (choice == "6")
            {
                Console.Write("Имя сохранения: ");
                string name = Console.ReadLine();
                SaveEntry entry = FindByName(entries, name);
                if (entry == null)
                {
                    Console.WriteLine("Не найдено");
                    continue;
                }
                DeleteSave(savesDir, indexFile, entries, entry);
                Console.WriteLine("Удалено");
            }
            else if (choice == "7")
            {
                break;
            }
        }
    }
}