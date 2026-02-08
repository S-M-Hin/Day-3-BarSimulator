using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace FBarSimulator;

internal class Bar
{
    List<Student> Visitors { get; set; }
    SemaphoreSlim Semaphore { get; set; }




    public ManualResetEventSlim ClosingSignal { get; private set; }


    // ====== Orders / Menu ======

    private readonly Dictionary<DrinkType, InfoDrink> menu = new()
    {
        [DrinkType.Beer] = new InfoDrink("Beer", 4.20m),
        [DrinkType.Wine] = new InfoDrink("Wine", 5.10m),
        [DrinkType.Whiskey] = new InfoDrink("Whiskey", 7.90m),
        [DrinkType.Vodka] = new InfoDrink("Vodka", 6.30m),
        [DrinkType.Cocktail] = new InfoDrink("Cocktail", 8.60m),
        [DrinkType.Water] = new InfoDrink("Water", 2.00m),
    };

    private readonly Dictionary<DrinkType, int> consumed = new();
    private decimal turnover = 0;
    private readonly object ordersLock = new();



    public Bar()
    {
        Visitors = new List<Student>();
        Semaphore = new SemaphoreSlim(20, 20);
        ClosingSignal = new ManualResetEventSlim(false);
    }

    public void Enter(Student student)
    {
        Semaphore.Wait();
        lock (Visitors)
        {
            Visitors.Add(student);
        }
    }

    public void Leave(Student student) 
    {
        lock (Visitors)
        {
            Visitors.Remove(student);
        }
        Semaphore.Release();
    }

    private void KickEveryoneOut()
    {
        ClosingSignal.Set();
    }

    public void Run()
    {
        DateTime openingTime = DateTime.Now;
        while (DateTime.Now - openingTime < TimeSpan.FromSeconds(30))
        {
            Thread.Sleep(1000); 
        } 
        KickEveryoneOut();
    }

    public DrinkType PickRandomDrink()
    {
        var keys = menu.Keys.ToArray();
        return keys[Random.Shared.Next(keys.Length)];
    }

    public void OrderDrink(DrinkType type)
    {
        lock (ordersLock)
        {
            if (!menu.ContainsKey(type))
                throw new ArgumentException("Drink not in menu.");

            if (!consumed.ContainsKey(type))
                consumed[type] = 0;

            consumed[type]++;
            turnover += menu[type].Price;
        }
    }

    public string GetEndOfNightReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== End of night report ===");
        sb.AppendLine("Consumed drinks:");

        lock (ordersLock)
        {
            foreach (var kvp in menu)
            {
                var type = kvp.Key;
                var info = kvp.Value;

                consumed.TryGetValue(type, out int count);
                sb.AppendLine($"- {info.DisplayName}: {count} pcs (x {info.Price:0.00})");
            }

            sb.AppendLine($"TOTAL TURNOVER: {turnover:0.00}");
        }

        return sb.ToString();
    }


}
