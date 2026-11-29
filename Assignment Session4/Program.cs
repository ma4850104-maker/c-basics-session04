using System;

class Program
{
    static void Main()
    {
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        int[,] books = { { 3, 5 }, { 1, 4 } };
        Console.WriteLine(books[1, 0]);

        PrintWelcomeMessage();
        
        PrintBookTitle("Clean Code");
        
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);

        double[] price = { 25.5, 40.0 };
        ApplyDiscount(price);
        Console.WriteLine(price[0]);

        int pages2 = 400;
        AddBonusPagesByRef(ref pages2);
        Console.WriteLine(pages2);
        double[] price2 = { 25.5, 40.0 };
        ReplaceArray(ref price2);
        Console.WriteLine(price2.Length);

        double p;
        bool result = TryGetPrice("Clean Code", out p);

        if (result)
        {
            Console.WriteLine(p);
        }

        // Q10
        PrintBookInfo("Clean Code");
        PrintBookInfo("Refactoring", 464);

    
        PrintBookInfo(pages: 464, title: "Clean Code");

        PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
    }

    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages = pages + 50;
    }

    static void ApplyDiscount(double[] prices)
    {
        prices[0] = prices[0] - 5;
    }

    static void AddBonusPagesByRef(ref int pages)
    {
        pages = pages + 50;
    }

    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        else
        {
            price = 0;
            return false;
        }
    }

    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Book: " + title + ", Pages: " + pages);
    }

    static void PrintAllTitles(params string[] titles)
    {
        foreach (string title in titles)
        {
            Console.WriteLine(title);
        }
    }
}