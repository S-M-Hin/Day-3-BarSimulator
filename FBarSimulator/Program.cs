namespace FBarSimulator;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Bar simulator.");

        Bar bar = new Bar();
        List<Student> students = new List<Student>();

        int numberOfStudents = 50;
        for (int i = 0; i < numberOfStudents; i++)
        {
            Student student = new Student(i.ToString(), bar);
            students.Add(student);
        }

        Thread barThread = new Thread (bar.Run);
        barThread.Start();

        Thread[] studentThreads = students
            .Select(s => new Thread(s.PaintTheTownRed))
            .ToArray();
        
        foreach (Thread studentThread in studentThreads) studentThread.Start();

        foreach (Thread studentThread in studentThreads) studentThread.Join();
        barThread.Join();


        Console.WriteLine();
        Console.WriteLine(bar.GetEndOfNightReport());
        Console.WriteLine("Simulation ended.  Press ENTER to quit.");
        Console.ReadLine();
        
    }
}
