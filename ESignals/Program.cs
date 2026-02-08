namespace ESignals;

internal class Program
{
    //This works in C# and x86, but may not work elsewhere.
    //static bool ShouldCancel = false;

    //Instructs the compiler to NOT optimize usages of this variable (like caching its reads)
    static volatile bool ShouldCancel = false;

    //Best.  Use a dedicated instrument.
    static ManualResetEventSlim CancelEvent = new ManualResetEventSlim();

    static void WorkerWithCancellation()
    {
        Console.WriteLine("Thread started.");
        for (int i = 0; i < 100; i++)
        {
            //if (ShouldCancel)
            if (CancelEvent.Wait(0) is true)
            {
                Console.WriteLine("Thread is canceled.");
                return;
            }
            Thread.Sleep(100); //Simulate some work.
        }
        Console.WriteLine("Thread ran to completion.");
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Starting some work.  Press 'c' to cancel it.");

        Thread thread = new Thread(WorkerWithCancellation);
        thread.Start();

        CancelEvent.Reset(); //Sets the flag to not-signaled.

        while (thread.Join(0) is false)
        {
            if (Console.KeyAvailable && Console.ReadKey().KeyChar == 'c')
            {
                //ShouldCancel = true;
                CancelEvent.Set(); 
                Console.WriteLine("Thread signaled to cancel. Now waiting for it.");
                thread.Join();
                break;
            }
        }

        Console.WriteLine("Press ENTER to quit.");
        Console.ReadLine();
    }
}
