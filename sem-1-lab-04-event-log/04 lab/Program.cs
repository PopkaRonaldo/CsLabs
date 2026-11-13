using System;
using System.Collections.Generic;
using System.IO;

public struct LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        LogEntry[] entries = ParseLog(lines);
        Console.WriteLine($"=== Анализ журнала событий ===");
        Console.WriteLine($"Количество ошибок: {CountByLevel(entries, "Error")}");
        Console.WriteLine(GetServerStatus(entries));
        Console.ReadLine();

    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entries = new LogEntry[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            LogEntry entry = new LogEntry();

            entry.Timestamp = DateTime.Parse(lines[i].Substring(0, 23));

            int firstOpenBracket = lines[i].IndexOf('[');
            int firstCloseBracket = lines[i].IndexOf(']', firstOpenBracket);
            int secondOpenBracket = lines[i].IndexOf('[', firstCloseBracket);
            int secondCloseBracket = lines[i].IndexOf(']', secondOpenBracket);

            entry.Level = lines[i].Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
            entry.Category = lines[i].Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
            entry.Message = lines[i].Substring(secondCloseBracket + 2);

            entries[i] = entry;
        }

        return entries;
    }
    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                result.Add(entries[i]);
            }
        }
        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (string.Equals(entries[i].Level, level, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entries[i]);
            }
        }
        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (string.Equals(entries[i].Category, category, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entries[i]);
            }
        }
        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                result.Add(entries[i]);
            }
        }
        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (string.Equals(entries[i].Level, level, StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool errors = false;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }
            if (entries[i].Level == "Error" || entries[i].Level == "Fatal")
            {
                errors = true;
            }
        }
        if (errors)
        {
            return "Есть ошибки: требуется проверка";
        }
        return "Сервер работает штатно";
    }
}