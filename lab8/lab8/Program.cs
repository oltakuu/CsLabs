using System;
using System.IO;

public struct Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public struct Cell
{
    public char Symbol { get; set; }
}

public struct Player
{
    public Position Position { get; set; }
}

public class Map
{
    public int Width { get; set; }
    public int Height { get; set; }
    public Cell[,] Cells { get; set; }
    public Player Player { get; set; }

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        Cells = new Cell[height, width];
        Player = new Player { Position = new Position { X = -1, Y = -1 } };
    }

    public Map Clone()
    {
        Map clone = new Map(Width, Height);
        clone.Cells = (Cell[,])this.Cells.Clone();
        clone.Player = this.Player;
        return clone;
    }

    public void Draw()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(Cells[y, x].Symbol);
                }
            }
            Console.WriteLine();
        }
    }
}

internal class Program
{
    static void Main()
    {
        Map map = null;
        Map snapshot = null;

        if (File.Exists("map.txt"))
        {
            string[] lines = File.ReadAllLines("map.txt");
            string[] size = lines[0].Split('|');
            int w = int.Parse(size[0]);
            int h = int.Parse(size[1]);

            map = new Map(w, h);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    char c = lines[y + 1][x];
                    map.Cells[y, x] = new Cell { Symbol = c };
                    if (c == 'P')
                    {
                        map.Player = new Player { Position = new Position { X = x, Y = y } };
                        map.Cells[y, x] = new Cell { Symbol = '.' };
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("Файл map.txt не найден. Создана пустая карта 10x10.");
            map = new Map(10, 10);
            for (int y = 0; y < 10; y++)
                for (int x = 0; x < 10; x++)
                    map.Cells[y, x] = new Cell { Symbol = '.' };
        }

        while (true)
        {
            Console.WriteLine("\n1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                map.Draw();
            }
            else if (choice == "2")
            {
                Console.Write("X: "); int x = int.Parse(Console.ReadLine());
                Console.Write("Y: "); int y = int.Parse(Console.ReadLine());
                Console.WriteLine("1-Земля(.) 2-Стена(#) 3-Вода(~) 4-Лава(^)");
                string t = Console.ReadLine();
                char s = '.';
                if (t == "2") s = '#';
                else if (t == "3") s = '~';
                else if (t == "4") s = '^';

                map.Cells[y, x] = new Cell { Symbol = s };
                Console.WriteLine("Клетка изменена.");
            }
            else if (choice == "3")
            {
                Console.Write("X: "); int x = int.Parse(Console.ReadLine());
                Console.Write("Y: "); int y = int.Parse(Console.ReadLine());
                map.Player = new Player { Position = new Position { X = x, Y = y } };
                Console.WriteLine("Игрок перемещен.");
            }
            else if (choice == "4")
            {
                snapshot = map.Clone();
                Console.WriteLine("Снимок создан.");
            }
            else if (choice == "5")
            {
                if (snapshot != null)
                {
                    map = snapshot.Clone();
                    Console.WriteLine("Снимок восстановлен.");
                }
                else
                {
                    Console.WriteLine("Снимок не создан!");
                }
            }
            else if (choice == "0")
            {
                break;
            }
        }
    }
}