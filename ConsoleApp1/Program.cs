
class Program
{
    static void Main(string[] args)
    {
        // Task 1
        // Create first Student object
        Student student1 = new Student();
        student1.Name = "Tom";
        student1.Age = 20;
        student1.Gender = "Computer Science";

        // Create second Student object
        Student student2 = new Student();
        student2.Name = "jerry";
        student2.Age = 22;
        student2.Gender = "Mathematics";

        // Display details of first student
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine($"Name: {student1.Name}");
        Console.WriteLine($"Age: {student1.Age}");
        Console.WriteLine($"Department: {student1.Gender}");
        Console.WriteLine($"School: {Student.School}");
        Console.WriteLine();

        // Display details of second student
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine($"Name: {student2.Name}");
        Console.WriteLine($"Age: {student2.Age}");
        Console.WriteLine($"Department: {student2.Gender}");
        Console.WriteLine($"School: {Student.School}");

        // Task 2
        // Create object
        Calculator calc = new Calculator();

        // Call PrintWelcome()
        calc.PrintWelcome();

        // Call Add()
        int sum = calc.Add(10, 20);

        // Call Multiply() with two parameters
        int product1 = calc.Multiply(5, 3);

        // Call Multiply() using default parameter (num2 = 1)
        int product2 = calc.Multiply(7);

        // Print results
        Console.WriteLine($"Addition Result: {sum}");
        Console.WriteLine($"Multiplication Result (5 * 3): {product1}");
        Console.WriteLine($"Multiplication Result using default (7 * 1): {product2}");

        // Task 3
        // Create object of ParameterDemo
        ParameterDemo demo = new ParameterDemo();

        // Calling Increase(ref int)
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine($"Value after Increase: {value}");

        // Calling GetFullName(out string)
        demo.GetFullName(out string fullName);
        Console.WriteLine($"Full Name: {fullName}");

        // Calling SumAll(params int[])
        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine($"Sum of all numbers: {total}");

        // Task 4
        // Object using default constructor
        Player p1 = new Player();

        Console.WriteLine("Player 1 Details:");
        Console.WriteLine($"Name: {p1.playerName}");
        Console.WriteLine($"Level: {p1.level}");
        Console.WriteLine($"Health: {p1.health}");
        Console.WriteLine();

        // Object using parameterized constructor
        Player p2 = new Player("Mario", 5, 100);

        Console.WriteLine("Player 2 Details:");
        Console.WriteLine($"Name: {p2.playerName}");
        Console.WriteLine($"Level: {p2.level}");
        Console.WriteLine($"Health: {p2.health}");

        // Task 5
        // ENUM

        Console.Write("Enter a day: ");
        string day = Console.ReadLine()!.Trim().ToLower();

        DayType type;

        // Friday or Saturday → Weekend (as per your requirement)
        if (day == "friday" || day == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        }

        Console.WriteLine($"It is: {type}");


        // RECORD

        // Create first book object
        Book book1 = new Book("The Trail", "Franz Kafka", 3.99);

        // Create second book object using 'with' expression
        Book book2 = book1 with
        {
            Title = "The Metamorphosis",
            Price = 9.99
        };

        // Print first book
        Console.WriteLine($"Book 1: {book1}");

        // Deconstruct second book
        var (title, author, price) = book2;

        Console.WriteLine("\nBook 2:");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");

        // Task 6
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        // TryParse converts string → int safely
        bool marksOk = int.TryParse(marksInput, out int marks);
        bool totalOk = int.TryParse(totalInput, out int totalMarks);

        // BREAKPOINT 1
        double percentage = marks / totalMarks * 100;

        // BREAKPOINT 2
        Console.WriteLine($"Percentage: {percentage}");

        // Why is the output incorrect?
        // Because marks and totalMarks are integers, so the expression
        // marks / totalMarks performs integer division, which removes the decimal part and results in 0 for many cases.

        // How can we correct the program?
        // Convert one of the values to double before division.
        
    }
}