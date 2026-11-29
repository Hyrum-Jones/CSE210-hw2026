using System;
using System.Diagnostics;
using System.Threading;

public abstract class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public int Duration => _duration;
    public string Name => _name;

    public void DoStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        _duration = ReadPositiveInt(
            "How long, in seconds, would you like your session to be? ");

        Console.WriteLine("\nGet ready...");
        SpinnerAnimation(3);
    }

    public void DoEndingMessage()
    {
        Console.WriteLine("\nWell done!");
        SpinnerAnimation(2);

        Console.WriteLine(
            $"\nYou have completed the {_name} for {_duration} seconds.");
        SpinnerAnimation(3);
    }

    public abstract void DoActivity();

    protected void SpinnerAnimation(double durationSeconds)
    {
        if (durationSeconds <= 0)
        {
            return;
        }

        char[] frames = { '|', '/', '-', '\\' };
        var timer = Stopwatch.StartNew();
        int frameIndex = 0;

        while (timer.Elapsed.TotalSeconds < durationSeconds)
        {
            Console.Write(frames[frameIndex]);
            frameIndex = (frameIndex + 1) % frames.Length;

            double remainingMilliseconds =
                durationSeconds * 1000 - timer.Elapsed.TotalMilliseconds;
            int sleepMilliseconds =
                (int)Math.Ceiling(Math.Clamp(remainingMilliseconds, 0, 100));

            Thread.Sleep(sleepMilliseconds);
            Console.Write('\b');
        }

        Console.Write(" \b");
    }

    protected void Countdown(double durationSeconds)
    {
        var timer = Stopwatch.StartNew();
        double remainingSeconds = durationSeconds - timer.Elapsed.TotalSeconds;

        while (remainingSeconds > 0)
        {
            int number = (int)Math.Ceiling(remainingSeconds);
            string display = number.ToString();
            Console.Write(display);

            // Wait until the next number is due or the countdown ends.
            double nextNumberAt = durationSeconds - (number - 1);
            double remainingMilliseconds =
                nextNumberAt * 1000 - timer.Elapsed.TotalMilliseconds;
            int sleepMilliseconds =
                (int)Math.Ceiling(Math.Clamp(remainingMilliseconds, 0, 1000));

            Thread.Sleep(sleepMilliseconds);

            Console.Write(new string('\b', display.Length));
            Console.Write(new string(' ', display.Length));
            Console.Write(new string('\b', display.Length));

            remainingSeconds = durationSeconds - timer.Elapsed.TotalSeconds;
        }
    }

    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a positive whole number.");
        }
    }
}