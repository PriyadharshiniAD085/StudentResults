//Console.WriteLine("Hello, World!");
//l̥int age = int.Parse("19");
//bool ok = int.TryParse("7x", out int n);
//Console.WriteLine(age);
//Console.WriteLine(ok);

class Program
{
    static void Main()
    {
        Console.WriteLine("STUDENT RESULTS");

        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Mark: ");
        int mark = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n--- Student Details ---");
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Mark: " + mark);

        if (mark >= 50)
        {
            Console.WriteLine("Result: Pass");
        }
        else
        {
            Console.WriteLine("Result: Fail");
        }
    }
}