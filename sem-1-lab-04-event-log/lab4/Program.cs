using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        LogEntry[] log = ParseLog(lines);

        Console.WriteLine(CountByLevel(log, "Error"));
        Console.WriteLine(GetServerStatus(log));

        LogEntry[] errors = FilterByLevel(log, "Error");
        for (int i = 0; i < errors.Length; i++)
        {
            Console.WriteLine(errors[i].Timestamp + " [" + errors[i].Level + "][" +
                              errors[i].Category + "] " + errors[i].Message);
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "")
            {
                continue;
            }
            result.Add(ParseLine(lines[i]));
        }

        return result.ToArray();
    }

    private static LogEntry ParseLine(string line)
    {
        LogEntry entry = new LogEntry();

        entry.Timestamp = DateTime.ParseExact(
            line.Substring(0, 23), "yyyy-MM-dd HH:mm:ss.fff",
            CultureInfo.InvariantCulture);

        int firstOpen = line.IndexOf('[');
        int firstClose = line.IndexOf(']', firstOpen);
        int secondOpen = line.IndexOf('[', firstClose);
        int secondClose = line.IndexOf(']', secondOpen);

        entry.Level = line.Substring(firstOpen + 1, firstClose - firstOpen - 1);
        entry.Category = line.Substring(secondOpen + 1, secondClose - secondOpen - 1);
        entry.Message = line.Substring(secondClose + 2);

        return entry;
    }

    private static LogEntry[] Filter(LogEntry[] entries, Func<LogEntry, bool> condition)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (condition(entries[i]))
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        return Filter(entries, e => e.Timestamp.Date == date.Date);
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        return Filter(entries, e => e.Level == level);
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        return Filter(entries, e => e.Category == category);
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        return Filter(entries, e => e.Message.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        return FilterByLevel(entries, level).Length;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        LogEntry[] fatal = FilterByLevel(entries, "Fatal");
        if (FilterByCategory(fatal, "Server").Length > 0)
        {
            return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        }

        if (CountByLevel(entries, "Error") > 0)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }
}
