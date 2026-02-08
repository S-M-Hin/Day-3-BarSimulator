namespace FOrchestrationWithSignals;

internal class Program
{
    static ManualResetEventSlim signalOne = new();
    static ManualResetEventSlim signalTwo = new();

    static int Value;

    static void WorkerOne()
    {
        Console.WriteLine("One started, and doing something.");
        Thread.Sleep(2000);
        //Produce a value for Two to use.
        Value = 42;
        //Now tell Two that it can move on.
        signalTwo.Set();

        Console.WriteLine("One is doing some more work.");
        Thread.Sleep(1000);
        Console.WriteLine("One must now wait in turn for Two.");
        signalOne.Wait();
        Console.WriteLine("One: Two is ready, I can proceed.");
        Thread.Sleep(1000);
        Console.WriteLine("One ran to completion.");
    }

    static void WorkerTwo()
    {
        Console.WriteLine("Two started, and doing something.");
        Thread.Sleep(1000);
        Console.WriteLine("Two must now wait for one to provide some input.");
        signalTwo.Wait();
        Console.WriteLine($"Two says: I got {Value}");
        Console.WriteLine("Two is doing some more work.");
        Thread.Sleep(3000);
        Value = Value * 2;
        signalOne.Set();
        Console.WriteLine("Two ran to completion.");
    }


    static void Main(string[] args)
    {
        Thread tOne = new Thread(WorkerOne);
        Thread tTwo = new Thread(WorkerTwo);
        tOne.Start();
        tTwo.Start();
        tOne.Join();
        tTwo.Join();

    }
}
