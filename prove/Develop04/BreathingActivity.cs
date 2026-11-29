using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            name: "Breathing Activity",
            description: "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void DoActivity()
    {
        Console.WriteLine();
        var timer = Stopwatch.StartNew();
        bool breatheIn = true;

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            Console.Write(breatheIn ? "Breathe in... " : "Breathe out... ");

            double phaseSeconds = breatheIn ? 4 : 6;
            double remainingSeconds = Duration - timer.Elapsed.TotalSeconds;
            Countdown(Math.Min(phaseSeconds, remainingSeconds));

            Console.WriteLine();
            Console.WriteLine();

            breatheIn = !breatheIn;
        }
    }
}