namespace Base;

class Person
{
    string name;
    public Person(string name) => this.name = name;
    public void Print() => Console.WriteLine($"Name: {name}");
}

// Директива namespace Base в начале файла указывает на то, что содержимое файла будет представлять собой пространство имён Base.