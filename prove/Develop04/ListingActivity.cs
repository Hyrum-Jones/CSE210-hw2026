using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private readonly List<string> _prompts = new()
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    public ListingActivity()
        : base(
            name: "Listing Activity",
            description: "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    public override void DoActivity()
    {
        Console.WriteLine();

        var rand = new Random();
        string prompt = _prompts[rand.Next(_prompts.Count)];

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($" --- {prompt} ---\n");
        Console.Write("You may begin in: ");
        Countdown(5);
        Console.WriteLine();

        Console.WriteLine("Start listing! Press Enter after each item.");
        Console.Write("> ");

        var currentItem = new StringBuilder();
        int itemCount = 0;
        var timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(10);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (timer.Elapsed.TotalSeconds >= Duration)
            {
                break;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                if (!string.IsNullOrWhiteSpace(currentItem.ToString()))
                {
                    itemCount++;
                }

                currentItem.Clear();
                Console.WriteLine();
                Console.Write("> ");
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (currentItem.Length > 0)
                {
                    currentItem.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentItem.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {itemCount} item(s).");
    }
}