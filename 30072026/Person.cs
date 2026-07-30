// class Person // 146 строка Program.cs
// {
//     public string name = "Undefined"; //Имя

//     public void Print()
//     {
//         Console.Write($"Имя: {name}");
//     }
// }

// class Person // 179 строка Program.cs
// {

//     public string name;
//     public int age;
//     public Person()
//     {
//         Console.WriteLine("Создание объекта Person");
//         name = "Tom";
//         age = 37;
//     }
//     public void Print()
//     {
//         Console.WriteLine($"Имя: {name}     Возраст:{age}");
//     }
// }

// class Person // 204 строка Program.cs
// {

//     public string name;
//     public int age;
//     public Person() // 1 конструктор
//     {
//         name = "Undefined";
//         age = 37;
//     }

//     public Person(string n)
//     {
//         name = n; age = 19;
//     } // 2 конструктор

//     public Person(string n, int a)
//     {
//         name = n;
//         age = a;
//     } // 3 конструктор
//     public void Print()
//     {
//         Console.WriteLine($"Имя: {name}     Возраст:{age}");
//     }
// }

// class Person //257 string of Program.cs
// {
//     public string name;
//     public int age;
//     public Person(){name = "Undefined"; age = 18;}
//     public Person(string name){this.name = name; age = 18;}
//     public Person(string name, int age)
//     {
//         this.name = name;
//         this.age = age;
//     }
//     public void Print() => Console.WriteLine($"Имя: {name}      Возраст:{age}");
// }

// class Person //289 string of Program.cs
// {
//     public string name;
//     public int age;
//     public Person() : this("Undefined"){}
//     public Person(string name) : this(name,18){}
//     public Person(string name, int age){this.name = name; this.age=age;}
//     public void Print() => Console.WriteLine($"Имя: {name}      Возраст:{age}");
// }

// class Person // 309 string of Program.cs
// {
//     public string name;
//     public int age;
//     public Person(string name = "Undefined", int age = 18)
//     {
//         this.name = name;
//         this.age = age;
//     }
//     public void Print() => Console.WriteLine($"Имя: {name}      Возраст:{age}");
// }

// public class Person(string name, int age) //339 string of Program.cs
// {
//     public Person(string name) : this(name, 18){}
//     public void Print() => Console.WriteLine($"Name: {name}     age: {age}");
// }

// class Person //string 380
// {
//     public string name;
//     public Company company;
//     public Person()
//     {
//         name = "Undefined";
//         company = new Company();
//     }
//     public void Print() => Console.WriteLine($"Имя: {name}      Компания: {company.title}");
// }

class Person
{
    string name;
    int age;
    public Person(string name, int age){
        this.name = name;
        this.age = age;
    }

    public void Deconstruct(out string personName, out int personAge)
    {
        personName = name;
        personAge = age;
    }
}