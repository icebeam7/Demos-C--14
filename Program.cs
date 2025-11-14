do
{
    Console.WriteLine("What demo do you want to run?");
    Console.WriteLine("1: Nameof with Generics");
    Console.WriteLine("2: Null-conditional Operator");
    Console.WriteLine("3: Extension Members");
    Console.WriteLine("4: Field Keyword");
    Console.WriteLine("5: Lambdas with Typeless Modifiers in Parameters");
    Console.WriteLine("Any other key to exit.");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("Running Demo 01: ");
            Demo01_NameofGeneric();
            break;
        case "2":
            Console.WriteLine("Running Demo 02: Null-conditional Operator");
            Demo02_NullConditional();
            break;
        case "3":
            Console.WriteLine("Running Demo 03: Extension Members");
            Demo03_ExtensionMembers();
            break;
        case "4":
            Console.WriteLine("Running Demo 04: Field Keyword");
            Demo04_FieldKeyword();
            break;
        case "5":
            Console.WriteLine("Running Demo 05: Lambdas with Typeless Modifiers in Parameters");
            Demo05_LambdasWithTypelessModifiersInParameters();
            break;
        default:
            Console.WriteLine("Exiting...");
            return;
    }

    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
    Console.Clear();
} while (true);

void Demo01_NameofGeneric()
{
    GenericLogger.LogTypeName<Dictionary<string, int>>();
    GenericLogger.LogGenericType(typeof(List<int>));         
}

void Demo02_NullConditional()
{
    var updates = new Updates();

    User? user1 = new User { Data = new SessionData() };
    updates.UpdateAccess(user1);
    Console.WriteLine($"User1 Last Access: {user1.Data?.LastAccess}");

    User? user2 = null;
    updates.UpdateAccess(user2);
    Console.WriteLine($"User2 Last Access: {user2?.Data?.LastAccess}");

    List<int>? numbers1 = new List<int> { 1, 2, 3 };
    int last1 = updates.GetSquareAssignAndReturnLast(numbers1, 4);
    Console.WriteLine($"Numbers1 Last Element after assignment: {last1}");

    List<int>? numbers2 = null;
    int last2 = updates.GetSquareAssignAndReturnLast(numbers2, 4);
    Console.WriteLine($"Numbers2 Last Element after assignment: {last2}");
}

void Demo03_ExtensionMembers()
{
    var m = new Matrix2x2(1, 2, 3, 4);
    double det = m.Determinant;          // Propiedad de extensión
    var trans = m.Transpose();           // Método de extensión
    var sum = m + Matrix2x2.Identity;   // Operador de extensión

    Console.WriteLine($"Matrix: [{m.M11}, {m.M12}; {m.M21}, {m.M22}]");
    Console.WriteLine($"Determinant: {det}");
    Console.WriteLine($"Transposed: [{trans.M11}, {trans.M12}; {trans.M21}, {trans.M22}]");
    Console.WriteLine($"Sum with Identity: [{sum.M11}, {sum.M12}; {sum.M21}, {sum.M22}]");  
}

void Demo04_FieldKeyword()
{
    var p1 = new Person("luis", 42);
    Console.WriteLine($"{p1.Name} is {p1.Age} years old.");

    try
    {
        var p2 = new Person("", 25); // Exception, empty name
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message); // Output: Name cannot be empty
    }

    try
    {
        var p3 = new Person("Mary", -5); // Exception, negative age
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message); // Output: Specified argument was out of the range of valid values.
    }    
}

void Demo05_LambdasWithTypelessModifiersInParameters()
{
    var buffer = new Buffer();
    Span<byte> data = stackalloc byte[] { 1, 2, 3, 0, 4, 5 };
    bool result = buffer.process(ref data, out int processed);

    Console.WriteLine($"Processed: {processed} bytes, Result: {result}");
}