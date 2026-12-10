using System;
using System.Collections.Generic;
using System.IO;

public class ItemStack
{
    public string ItemType { get; set; }
    public int Count { get; set; }

    public ItemStack(string itemType, int count)
    {
        if (string.IsNullOrWhiteSpace(itemType))
            throw new ArgumentException("Тип предмета не может быть пустым.");
        if (count < 0)
            throw new ArgumentException("Количество не может быть отрицательным.");
        ItemType = itemType;
        Count = count;
    }

    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (a.ItemType != b.ItemType)
            throw new InvalidOperationException("Нельзя объединить разные предметы!");
        return new ItemStack(a.ItemType, a.Count + b.Count);
    }

    public static ItemStack operator -(ItemStack a, int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Нельзя вычесть отрицательное число.");
        if (a.Count - amount < 0)
            throw new InvalidOperationException("Недостаточно предметов для вычитания.");
        return new ItemStack(a.ItemType, a.Count - amount);
    }

    public static bool operator ==(ItemStack a, ItemStack b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.ItemType == b.ItemType && a.Count == b.Count;
    }

    public static bool operator !=(ItemStack a, ItemStack b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is ItemStack stack && this == stack;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ItemType, Count);
    }

    public override string ToString()
    {
        return $"{ItemType} x{Count}";
    }

    public List<ItemStack> SplitWithOverflow(int maxCount)
    {
        if (maxCount <= 0)
            throw new ArgumentException("Максимум должен быть больше нуля.");
        var result = new List<ItemStack>();
        int remaining = Count;
        while (remaining > 0)
        {
            int take = Math.Min(remaining, maxCount);
            result.Add(new ItemStack(ItemType, take));
            remaining -= take;
        }
        return result;
    }
}

internal class Program
{
    static void Main()
    {
        List<ItemStack> stacks = new List<ItemStack>();

        if (File.Exists("stacks.txt"))
        {
            string[] lines = File.ReadAllLines("stacks.txt");
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length < 2) continue;

                string name = parts[0].Trim();
                int count = int.Parse(parts[1]);
                stacks.Add(new ItemStack(name, count));
            }
            Console.WriteLine($"Загружено стопок: {stacks.Count}");
        }
        else
        {
            Console.WriteLine("Файл stacks.txt не найден. Создана пустая база.");
        }

        while (true)
        {
            Console.WriteLine("\n1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");
            string choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    Console.Write("Тип предмета: "); string type = Console.ReadLine();
                    Console.Write("Количество: "); int count = int.Parse(Console.ReadLine());
                    stacks.Add(new ItemStack(type, count));
                    Console.WriteLine("Стопка добавлена.");
                }
                else if (choice == "2")
                {
                    Console.Write("Индекс первой стопки: "); int i1 = int.Parse(Console.ReadLine());
                    Console.Write("Индекс второй стопки: "); int i2 = int.Parse(Console.ReadLine());
                    if (i1 < 0 || i1 >= stacks.Count || i2 < 0 || i2 >= stacks.Count)
                    {
                        Console.WriteLine("Неверный индекс.");
                        continue;
                    }
                    stacks.Add(stacks[i1] + stacks[i2]);
                    Console.WriteLine("Стопки объединены.");
                }
                else if (choice == "3")
                {
                    Console.Write("Индекс стопки: "); int i = int.Parse(Console.ReadLine());
                    if (i < 0 || i >= stacks.Count)
                    {
                        Console.WriteLine("Неверный индекс.");
                        continue;
                    }
                    Console.Write("На сколько частей разделить: "); int parts = int.Parse(Console.ReadLine());
                    if (parts <= 0)
                    {
                        Console.WriteLine("Частей должно быть больше нуля.");
                        continue;
                    }

                    ItemStack original = stacks[i];
                    int total = original.Count;
                    int baseCount = total / parts;
                    int remainder = total % parts;

                    for (int j = 0; j < parts; j++)
                    {
                        int c = baseCount + (j == 0 ? remainder : 0);
                        if (c > 0)
                            stacks.Add(new ItemStack(original.ItemType, c));
                    }
                    Console.WriteLine("Стопка разделена.");
                }
                else if (choice == "4")
                {
                    Console.Write("Индекс первой стопки: "); int i1 = int.Parse(Console.ReadLine());
                    Console.Write("Индекс второй стопки: "); int i2 = int.Parse(Console.ReadLine());
                    if (i1 < 0 || i1 >= stacks.Count || i2 < 0 || i2 >= stacks.Count)
                    {
                        Console.WriteLine("Неверный индекс.");
                        continue;
                    }
                    if (stacks[i1] == stacks[i2])
                        Console.WriteLine("Стопки равны.");
                    else
                        Console.WriteLine("Стопки не равны.");
                }
                else if (choice == "5")
                {
                    for (int i = 0; i < stacks.Count; i++)
                    {
                        Console.WriteLine($"[{i}] {stacks[i]}");
                    }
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