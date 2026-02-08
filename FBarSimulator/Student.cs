using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FBarSimulator;

internal class Student
{
    public string Name { get; private set; }
    private Bar Bar { get; set; }

    public Student(string name, Bar bar)
    {
        Bar = bar;
        Name = name;
    }

    private static void RandomDelay()
    {
        Thread.Sleep(Random.Shared.Next(500, 2000));
    }

    private static bool ThrowDice()
    {
        return Random.Shared.Next(0, 2) == 0;
    }

    private void WalkAroundTheTown()
    {
        Console.WriteLine($"{Name} is walking around the town.");
        RandomDelay();
    }

    private bool GoToTheBar()
    {
        if (Bar.ClosingSignal.IsSet)
        {
            Console.WriteLine($"{Name} wanted to enter, but the bar is closed.");
            return false;
        }

        Console.WriteLine($"{Name} is trying to enter the bar.");
        Bar.Enter(this);
        Console.WriteLine($"{Name} enters the bar!");
        return true;
    }



    private void Dance()
    {
        Console.WriteLine($"{Name} is dancing.");
        RandomDelay();
    }

    private void Drink()
    {
        var drink = Bar.PickRandomDrink();
        Bar.OrderDrink(drink);

        Console.WriteLine($"{Name} ordered {drink}.");
        RandomDelay();
    }


    private void GoHome()
    {
        Bar.Leave(this);
        Console.WriteLine($"{Name} is turning in.");
    }

    public void PaintTheTownRed()
    {
        //Walk first or go straight to the bar?
        if (ThrowDice())
        {
            WalkAroundTheTown();
        }
        if (!GoToTheBar())
        {
            Console.WriteLine($"{Name} goes home instead.");
            return;
        }


        //Now that we're in the bar, let's party!
        while (true)
        {
            if (ThrowDice()) { Dance(); continue; }
            if (ThrowDice()) { Drink(); continue; }
            if (ThrowDice() || Bar.ClosingSignal.Wait(0) is true) { GoHome(); break; }
        }
    }
}
