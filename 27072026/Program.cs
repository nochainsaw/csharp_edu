// Часть 1. Рекорды.

/*
Records представляют собой новый ссылочный тип, добавленный в язык C#9. Их ключевая особенность в том, что они могут представлять 
неизменяемый(immutable) тип, который по умолчанию обладает рядом дополнительных возможностей по сравнению с классами и структурами.
Зачем нужны неизменяемые типы? Такие типы более безопасны в тех ситуациях, когда нам надо гарантировать, что данные объекта не будут изменяться.
В .NET в принципе уже есть неизменяемые типы, например String.

Также стоит отметить что начиная с C#10 добавлена поддержка структур record, соответственно мы можем создавать record-классы и
record-структуры.

Для определния records используется ключевое слово record. Если определяется класс record, то ключевое слово class можно не использовать.
*/

// public record Person
// {
//     public string Name{get; set;}
//     public Person(string name) => Name = name;
// }

// При определении же структуры record при объявлении типа надо использовать ключевое слово struct:

// public record struct Person
// {
//     public string Name {get; set;}
//     public Person(string name) => Name = name;
// }


/*
Хотя типы record и предназначены для создания неизменяемых типов, однако одно только применение ключевого слова record не гарантирует
неизменяемость объектов record. Они являются неизменными только при определённых условиях. Например, можем написать так:
*/

// var person = new Person("Tom");
// person.Name = "Bob";
// Console.WriteLine(person.Name); // Выведет Bob - данные изменились, пусть мы и создали record.


// public record Person
// {
//     public string Name {get; set;}
//     public Person(string name) => Name = name;
// }

// При выполнении кода выше не возникнет никакой ошибки, мы спокойно можем менять значения свойств объекта Person. Чтобы сделать его действительно
// неизменяемым, для свойств вместо обычных сеттеров надо использовать модификатор init.

// var person = new Person("Tom");
// person.Name = "Bob"; // ошибка - свойство нельзя изменить. Даже синтаксически выделяется красным.

// public record Person
// {
//     public string Name{get; init;}
//     public Person(string name) => Name = name;
// }

/*
Во многом records похожи на обычные классы и структуры, например, они могут быть абстрактными, их также можно наследовать либо запрещать
наследование с помощью оператора sealed. Тем не менее, есть и ряд отличий. Рассмотрим некоторые основные отличия records от стандартных
классов и структур.
*/

// Сравнение на равенство.

/*
При определении самого record, компилятор генерирует метод Equals() для сравнения с другим объектом. При этом сравнение двух records
производится на основе их значений. Например, рассмотрим следующее значение:
*/

// var person1 = new Person("Tom");
// var person2 = new Person("Tom");
// Console.WriteLine(person1.Equals(person2)); // вернёт True

// var user1 = new User("Tom");
// var user2 = new User("Tom");
// Console.WriteLine(user1.Equals(user2)); // вернёт False

// public record Person
// {
//     public string Name{get; init;}
//     public Person(string name) => Name = name;
// }

// public class User
// {
//     public string Name{get;init;}
//     public User(string name) => Name = name;
// }

/*В данном случае при сравнении двух объектов record Person мы увидим, что они равны, т.к. их значения(значения свойств Name) равны.
Однако в случае с объектами класса User, которые имеют те же одинаковые значения, мы увидим, что они не равны. Это происходит потому, что
сравнение records происходит ПО ЗНАЧЕНИЮ.

Кроме того, для records уже по умолчанию реализованы операторы == и !=, которые также могут сравнить две record по значению.
*/

// var person1 = new Person("Tom");
// var person2 = new Person("Tom");
// Console.WriteLine(person1==person2); // вернёт True

// var user1 = new User("Tom");
// var user2 = new User("Tom");
// Console.WriteLine(user1==user2); // вернёт False



// public record Person
// {
//     public string Name{get; init;}
//     public Person(string name) => Name = name;
// }

// public class User
// {
//     public string Name{get;init;}
//     public User(string name) => Name = name;
// }


// Оператор with

/*
В отличие от классов, records поддерживают инициализацию с помощью оператора with. Он позволяет создать одну record на основе другой
record:
*/

// var tom = new Person("Tom", 37);
// var sam = tom with {Name = "Sam"};
// Console.WriteLine($"{sam.Name} - {sam.Age}");

// public record Person
// {
//     public string Name{get;init;}
//     public int Age{get;init;}
//     public Person(string name, int age)
//     {
//         Name = name; Age = age;
//     }
// }

/*
После record, значения которых мы хотим скопировать, указывается оператор with, после которого в фигурных скобках указываются значения
для тех свойств, которые мы хотим изменить. Так, в данном случае переменная sam получает для свойства Age значение из tom, а свойство Name
изменяется.

Эта возможность может быть особенно актуальна, если в record, которую мы хотим копировать, множество свойств, из которых мы хотим поменять
одно-два.

Если надо скопировать значения всех свойств, можно оставить фигурные скобки пустыми.
*/

// Позиционные records

/*
Records могут принимать данные для свойств через конструктор, и в этом случае мы можем сократить их определение. Например, пусть у нас есть
следующая record Person:
*/

// public record Person
// {
//     public string Name{get;init;}
//     public int Age{get; init;}
//     public Person(string name, int age)
//     {
//         Name = name; Age = age;
//     }
//     public void Deconstruct(out string name, out int age) => (name, age) = (Name, Age);
// }

// Кроме конструктора здесь реализован деконструктор, который позволяет разложить объект Person на кортеж значений. И мы могли бы
// применить его, например, следующим образом:

// var person = new Person("Tom", 37);
// Console.WriteLine(person.Name);

// var (personName, personAge) = person;

// Console.WriteLine(personName);
// Console.WriteLine(personAge);

// public record Person
// {
//     public string Name{get;init;}
//     public int Age{get; init;}
//     public Person(string name, int age)
//     {
//         Name = name; Age = age;
//     }
//     public void Deconstruct(out string name, out int age) => (name, age) = (Name, Age);
// }

// а выше определённую record Person можно сократить до позиционной record:

// public record Person(string Name, int Age);

/* Это всё определение типа. То есть, мы говорим, что для типа Person будет создаваться конструктор, который принимает два параметра
и присваивает их значения соответственно свойствам Name и Age, и что также автоматически будет создаваться деконструктор. Её использование
аналогично.

При необходимости можно также совмещать стандартное определение свойств и определение свойств через конструктор:
*/

// var person = new Person("Tom", 37) {Company = "Google"};
// Console.WriteLine(person.Company);
// person.Company = "Mircosoft";
// Console.WriteLine(person.Company);
// public record Person(string Name, int Age)
// {
//     public string Company{get; set;} = "";
// }

// Позиционные структуры для чтения

/*
Следует отметить различие между позиционными классами и структурами record. Свойства класса record, которые устанавливаются через параметры
конструктора, по умолчанию будут иметь модификатор init. То есть, после установки их значений через конструктор, мы не сможем их изменить.
*/
// var bob = new Person("Bob", 37);
// bob.Age = 25; // ошибка - изменить значение нельзя.
// public record Person(string Name, int Age);

// Относится это только к тем свойствам, которые устанавливаются через конструктор.

// Однако для позиционных структур record свойства будут иметь стандартные сеттеры, которые позволят изменять значения свойств:

// var person1 = new Person("Bob", 37);
// person1.Name = "Tomas";
// Console.WriteLine(person1.Name); // имя меняется, ошибки нет.
// public record struct Person(string Name, int Age);


/*Чтобы для подобных свойств структур record использовался модификатор init вместо обычных сеттеров, такую структуру надо определить
с ключевым словом readonly:*/

// var person = new Person("Tom", 38);

// person.Age = 32; // ошибка - ридонли не изменишь.

// public readonly record struct Person(string Name, int Age);


/*Наибольшим преимуществом типов record также является то, что для них по умолчанию реализован метод ToString(), который выводит состояние
объекта в отформатированном виде:*/

// var person = new Person("Tom", 37);
// Console.WriteLine(person); // Person { Name = Tom, Age = 37 }

// public record Person(string Name, int Age);

// Наследование

/*
Как и обычные классы, record-классы могут наследоватьсяЖ
*/
var tom = new Person("Tom", 32);
var bob = new Employee("Bob", 38, "Microsoft");

Console.WriteLine(tom);
Console.WriteLine(bob);

public record Person(string Name, int Age);
public record Employee(string Name, int Age, string Company) : Person(Name, Age);