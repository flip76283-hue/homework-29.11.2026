
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Fraction
{
    public int Numerator { get; set; }
    public int Denominator { get; set; }

    public Fraction() { }

    public Fraction(int numerator, int denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
    }

    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }
}

class Article
{
    public string Title { get; set; }
    public int Characters { get; set; }
    public string Announcement { get; set; }

    public Article() { }

    public Article(string title, int characters, string announcement)
    {
        Title = title;
        Characters = characters;
        Announcement = announcement;
    }
}

class Journal
{
    public string Name { get; set; }
    public string Publisher { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int Pages { get; set; }
    public List<Article> Articles { get; set; } = new List<Article>();

    public Journal() { }

    public Journal(string name, string publisher, DateTime releaseDate, int pages)
    {
        Name = name;
        Publisher = publisher;
        ReleaseDate = releaseDate;
        Pages = pages;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"\nJournal name: {Name}");
        Console.WriteLine($"Publisher: {Publisher}");
        Console.WriteLine($"Release date: {ReleaseDate:dd.MM.yyyy}");
        Console.WriteLine($"Number of pages: {Pages}");

        Console.WriteLine("Articles:");

        if (Articles.Count == 0)
        {
            Console.WriteLine("No articles.");
        }

        foreach (var article in Articles)
        {
            Console.WriteLine($"\nArticle title: {article.Title}");
            Console.WriteLine($"Number of characters: {article.Characters}");
            Console.WriteLine($"Announcement: {article.Announcement}");
        }
    }
}

class Program
{
    static JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Work with an array of fractions");
            Console.WriteLine("2. Work with a journal");
            Console.WriteLine("3. Journal with a list of articles");
            Console.WriteLine("4. Array of journals");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Task1();
                    break;

                case "2":
                    Task2();
                    break;

                case "3":
                    Task3();
                    break;

                case "4":
                    Task4();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static void Task1()
    {
        Console.WriteLine("\n========== TASK 1 ==========");

        List<Fraction> fractions = new List<Fraction>();

        Console.Write("Enter the number of fractions: ");

        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nFraction #{i + 1}");

            Console.Write("Numerator: ");

            if (!int.TryParse(Console.ReadLine(), out int numerator))
            {
                Console.WriteLine("Invalid numerator!");
                return;
            }

            Console.Write("Denominator: ");

            if (!int.TryParse(Console.ReadLine(), out int denominator) || denominator == 0)
            {
                Console.WriteLine("Denominator cannot be zero!");
                return;
            }

            fractions.Add(new Fraction(numerator, denominator));
        }

        string json = JsonSerializer.Serialize(fractions, options);

        Console.WriteLine("\nSerialized array:");
        Console.WriteLine(json);

        File.WriteAllText("fractions.json", json);

        Console.WriteLine("\nFractions saved to fractions.json");

        string loadedJson = File.ReadAllText("fractions.json");

        List<Fraction> loadedFractions =
            JsonSerializer.Deserialize<List<Fraction>>(loadedJson);

        Console.WriteLine("\nLoaded fractions:");

        foreach (var fraction in loadedFractions)
        {
            Console.WriteLine(fraction);
        }

        Console.WriteLine("\nDeserialization completed!");
    }

    static Journal ReadJournal(bool withArticles)
    {
        Console.Write("\nJournal name: ");
        string name = Console.ReadLine();

        Console.Write("Publisher: ");
        string publisher = Console.ReadLine();

        Console.Write("Release date (dd.MM.yyyy): ");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            throw new Exception("Invalid date!");
        }

        Console.Write("Number of pages: ");

        if (!int.TryParse(Console.ReadLine(), out int pages) || pages <= 0)
        {
            throw new Exception("Invalid number of pages!");
        }

        Journal journal = new Journal(name, publisher, date, pages);

        if (withArticles)
        {
            Console.Write("\nEnter the number of articles: ");

            if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
            {
                throw new Exception("Invalid number of articles!");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nArticle #{i + 1}");

                Console.Write("Article title: ");
                string title = Console.ReadLine();

                Console.Write("Number of characters: ");

                if (!int.TryParse(Console.ReadLine(), out int characters) || characters < 0)
                {
                    throw new Exception("Invalid number of characters!");
                }

                Console.Write("Article announcement: ");
                string announcement = Console.ReadLine();

                journal.Articles.Add(
                    new Article(title, characters, announcement)
                );
            }
        }

        return journal;
    }

    static void Task2()
    {
        Console.WriteLine("\n========== TASK 2 ==========");

        try
        {
            Journal journal = ReadJournal(false);

            string json = JsonSerializer.Serialize(journal, options);

            Console.WriteLine("\nSerialized journal:");
            Console.WriteLine(json);

            File.WriteAllText("journal.json", json);

            Console.WriteLine("\nJournal saved to journal.json");

            string loadedJson = File.ReadAllText("journal.json");

            Journal loadedJournal =
                JsonSerializer.Deserialize<Journal>(loadedJson);

            Console.WriteLine("\nLoaded journal information:");

            loadedJournal.ShowInfo();

            Console.WriteLine("\nDeserialization completed!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void Task3()
    {
        Console.WriteLine("\n========== TASK 3 ==========");

        try
        {
            Journal journal = ReadJournal(true);

            string json = JsonSerializer.Serialize(journal, options);

            Console.WriteLine("\nSerialized journal:");
            Console.WriteLine(json);

            File.WriteAllText("journal_articles.json", json);

            Console.WriteLine("\nJournal saved to journal_articles.json");

            string loadedJson = File.ReadAllText("journal_articles.json");

            Journal loadedJournal =
                JsonSerializer.Deserialize<Journal>(loadedJson);

            Console.WriteLine("\nLoaded journal:");

            loadedJournal.ShowInfo();

            Console.WriteLine("\nDeserialization completed!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void Task4()
    {
        Console.WriteLine("\n========== TASK 4 ==========");

        try
        {
            List<Journal> journals = new List<Journal>();

            Console.Write("Enter the number of journals: ");

            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid number!");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n========== JOURNAL #{i + 1} ==========");

                Journal journal = ReadJournal(true);

                journals.Add(journal);
            }

            string json = JsonSerializer.Serialize(journals, options);

            Console.WriteLine("\nSerialized array of journals:");
            Console.WriteLine(json);

            File.WriteAllText("journals.json", json);

            Console.WriteLine("\nJournals saved to journals.json");

            string loadedJson = File.ReadAllText("journals.json");

            List<Journal> loadedJournals =
                JsonSerializer.Deserialize<List<Journal>>(loadedJson);

            Console.WriteLine("\n========== LOADED JOURNALS ==========");

            foreach (var journal in loadedJournals)
            {
                journal.ShowInfo();
                Console.WriteLine("--------------------------------");
            }

            Console.WriteLine("\nDeserialization completed!");
            Console.WriteLine($"Number of loaded journals: {loadedJournals.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
