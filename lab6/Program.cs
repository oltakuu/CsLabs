using System;
using System.Collections.Generic;

public class Program
{
    static List<int> cpuHistory = new List<int>();
    static List<int> ramHistory = new List<int>();
    static List<int> tempHistory = new List<int>();

    private static void Main()
    {
        Console.WriteLine("Мониторинг запущен. Нажмите Enter для выхода.");

        var monitor = new ServerMonitor();

        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        Console.ReadLine();
        monitor.Stop();
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        cpuHistory.Add((int)cpu);
        ramHistory.Add((int)ram);
        tempHistory.Add((int)temperature);

        if (cpuHistory.Count > 20)
        {
            cpuHistory.RemoveAt(0);
            ramHistory.RemoveAt(0);
            tempHistory.RemoveAt(0);
        }

        Console.Clear();
        Console.WriteLine("--- МОНИТОРИНГ СЕРВЕРА ---");
        Console.WriteLine($"CPU: {cpu}%   RAM: {ram}%   Temp: {temperature} C");
        Console.WriteLine();

        Console.WriteLine("CPU:  " + RenderGraph(cpuHistory.ToArray()));
        Console.WriteLine("RAM:  " + RenderGraph(ramHistory.ToArray()));
        Console.WriteLine("TEMP: " + RenderGraph(tempHistory.ToArray()));

        Console.WriteLine("\n(Нажмите Enter для выхода)");
    }

    public static string RenderGraph(int[] values)
    {
        char[] graph = new char[20];

        for (int i = 0; i < 20; i++)
        {
            if (i < values.Length)
            {
                int val = values[i];
                if (val > 75) graph[i] = '#';
                else if (val > 50) graph[i] = '+';
                else if (val > 25) graph[i] = '-';
                else graph[i] = '.';
            }
            else
            {
                graph[i] = ' ';
            }
        }
        return new string(graph);
    }
}