using System;
using System.Globalization;
using System.IO;

namespace lab03
{
    public class Program
    {
        static string ToGenitive(string clan)
        {
            return clan.Replace("Железные волки", "Железных волков");
        }

        public static string BuildReport(string[] lines)
        {
            string date = "";
            int warnings = 0;
            int errors = 0;
            bool inside = false;

            string winner = "";
            int winnerScore = 0;
            string consolationClan = "";
            int consolationScore = 0;
            string eventItem = "";

            foreach (string line in lines)
            {
                if (line.Contains("Событие началось:"))
                {
                    inside = true;

                    string time = line.Substring(0, 23);
                    DateTime dt = DateTime.ParseExact(
                        time, "yyyy-MM-dd HH:mm:ss.fff",
                        CultureInfo.InvariantCulture);
                    date = dt.ToString("dd.MM.yyyy");
                    continue;
                }

                if (inside)
                {
                    if (line.Contains("Событие") && line.Contains("закрыто"))
                    {
                        inside = false;
                        continue;
                    }

                    if (line.Contains("[Warning]")) warnings++;
                    if (line.Contains("[Error]")) errors++;

                    if (line.Contains("объявлены победителями события"))
                    {
                        int end = line.IndexOf(" объявлены победителями");
                        string before = line.Substring(0, end);
                        int bracket = before.LastIndexOf(']');
                        winner = before.Substring(bracket + 1).Trim();
                    }

                    if (winnerScore == 0
                        && line.Contains("получили")
                        && line.Contains("очков события")
                        && !line.Contains("утешительную награду"))
                    {
                        const string startText = " получили ";
                        int start = line.IndexOf(startText) + startText.Length;
                        int end = line.IndexOf(" очков", start);
                        winnerScore = int.Parse(
                            line.Substring(start, end - start).Trim());
                    }

                    if (eventItem == "" && line.Contains("получили ивентовый предмет:"))
                    {
                        const string startText = "ивентовый предмет:";
                        int start = line.IndexOf(startText) + startText.Length;
                        eventItem = line.Substring(start).Trim();
                    }

                    if (line.Contains("утешительную награду:"))
                    {
                        const string startText = "утешительную награду:";
                        int start = line.IndexOf(startText) + startText.Length;
                        int end = line.IndexOf(" очков", start);
                        consolationScore = int.Parse(
                            line.Substring(start, end - start).Trim());

                        int gotIdx = line.IndexOf(" получили", StringComparison.Ordinal);
                        int bracket = line.LastIndexOf(']', gotIdx);
                        consolationClan = line.Substring(bracket + 1, gotIdx - bracket - 1).Trim();
                    }
                }
            }

            return "# Итоги события: Восстание Ледяного Пламени\n\n" +
                   "Дата: " + date + "\n" +
                   "Победитель: " + winner + "\n" +
                   "Очки победителя: " + winnerScore + "\n" +
                   "Ивентовый предмет: " + eventItem + "\n" +
                   "Утешительная награда " + ToGenitive(consolationClan) + ": " + consolationScore + " очков\n" +
                   "Предупреждений во время события: " + warnings + "\n" +
                   "Ошибок во время события: " + errors;
        }

        static void Main()
        {
            string[] lines = File.ReadAllLines("event_server.log");
            Console.WriteLine(BuildReport(lines));
        }
    }
}