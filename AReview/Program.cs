using System.Net;

namespace AReview;

internal class Program
{
    static List<int> numbers = [];

    static void Worker()
    {
        for (int i = 0; i < 1000; i++)
        {
            int newNumber = Random.Shared.Next();
            //Make sure only one thread modifies the list at the same time.
            lock (numbers)
            {
                numbers.Add(newNumber);
            }
        }
    }

        static void Main(string[] args)
        {
            //Create 8 threads
            var threads = Enumerable
                .Range(0, 8)
                .Select(i => new Thread(Worker))
                .ToArray();

            //Start them
            foreach (var thread in threads) thread.Start();

            //Wait for them.
            foreach (var thread in threads) thread.Join();
        }
        
}