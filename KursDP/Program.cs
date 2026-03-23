using System;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;

class Program
{
    static string connStr = @"Data Source=C:\Users\user\source\repos\KursEF\KursEF\boardgames.db";

    static void Main()
    {
        using var conn = new SqliteConnection(connStr);
        conn.Open();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Аналітика настільних ігор ===");
            Console.WriteLine("1. Всі сесії");
            Console.WriteLine("2. ТОП-3 ігри");
            Console.WriteLine("3. Рейтинг учасників");
            Console.WriteLine("4. Загальна статистика");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowSessions(conn); break;
                case "2": TopGames(conn); break;
                case "3": MemberRating(conn); break;
                case "4": GeneralStats(conn); break;
                case "0": return;
                default: Console.WriteLine("Невірний вибір"); break;
            }

            Console.WriteLine("\nНатисніть клавішу...");
            Console.ReadKey();
        }
    }

    static void ShowSessions(SqliteConnection conn)
    {
        Console.WriteLine("\n=== Сесії ===");

        var sessions = conn.Query(@"
        SELECT s.Id, g.Title, s.Date, s.DurationMinutes
        FROM Sessions s
        JOIN Games g ON g.Id = s.GameId");

        foreach (var s in sessions)
        {
            var members = conn.Query<string>(@"
                SELECT m.FullName
                FROM Members m
                JOIN MembersSessions ms ON m.Id = ms.MemberId
                WHERE ms.SessionId = @Id", new { s.Id });

            Console.WriteLine($"{s.Title} | {s.Date} | {s.DurationMinutes} хв");
            Console.WriteLine("Учасники: " + string.Join(", ", members));
            Console.WriteLine();
        }
    }

    static void TopGames(SqliteConnection conn)
    {
        Console.WriteLine("\n=== ТОП 3 ІГРИ ===");

        var games = conn.Query(@"
        SELECT g.Title, SUM(s.DurationMinutes)/60.0 as Hours
        FROM Sessions s
        JOIN Games g ON g.Id = s.GameId
        GROUP BY g.Title
        ORDER BY Hours DESC
        LIMIT 3");

        foreach (var g in games)
            Console.WriteLine($"{g.Title} - {Math.Round((double)g.Hours, 2)} год");
    }

    static void MemberRating(SqliteConnection conn)
    {
        Console.WriteLine("\n=== Рейтинг учасників ===");

        var members = conn.Query(@"
        SELECT m.FullName, SUM(s.DurationMinutes) as Minutes
        FROM Members m
        JOIN MembersSessions ms ON m.Id = ms.MemberId
        JOIN Sessions s ON s.Id = ms.SessionId
        GROUP BY m.FullName
        ORDER BY Minutes DESC");

        foreach (var m in members)
            Console.WriteLine($"{m.FullName} - {m.Minutes} хв");
    }

    static void GeneralStats(SqliteConnection conn)
    {
        Console.WriteLine("\n=== Загальна статистика ===");

        var stats = conn.QuerySingle(@"
        SELECT COUNT(*) as CountSessions, SUM(DurationMinutes) as TotalMinutes
        FROM Sessions");

        Console.WriteLine($"Сесій: {stats.CountSessions}");
        Console.WriteLine($"Загальний час: {stats.TotalMinutes} хв");
    }
}