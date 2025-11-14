public class Person
{
    public string Name
    {
        get => field; // 'field' se refiere al campo de respaldo implícito
        set => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Name cannot be empty")
            : value.Trim()[0].ToString().ToUpper() + value.Trim().Substring(1);
    }

    public int Age
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value)) 
            : value;
    }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
