// ЧАСТЬ 1. Поиск блока catch при обработке исключений.

/*
Если код, который вызывает исключение, не размещён в блоке try или помещен в конструкцию try..catch, которая не содержит соответствующего
блока catch для обработки возникшего исключения, система производит поиск соответствующего обработчика исключения в стеке вызовов.

Например, рассмотрим следующую программу:
*/

// try
// {
//     TestClass.Method1();
// }
// catch(DivideByZeroException ex)
// {
//     Console.WriteLine($"Catch в Main: {ex.Message}");
// }
// finally
// {
//     Console.WriteLine("Блок finally в Main");
// }
// Console.WriteLine("Конец метода Main");



// class TestClass
// {
//     public static void Method1()
//     {
//         try
//         {
//             Method2();
//         }
//         catch(IndexOutOfRangeException ex)
//         {
//             Console.WriteLine($"Catch в Method1: {ex.Message}");
//         }
//         finally
//         {
//             Console.WriteLine("Блок finally в Method1");
//         }
//         Console.WriteLine("Конец метода Method1");
//     }
//     static void Method2()
//     {
//         try
//         {
//             int x = 8;
//             int y = x / 0;
//         }
//         finally
//         {
//             Console.WriteLine("Блок finally в Method2");
//         }
//         Console.WriteLine("Конец метода Method2");
//     }
// }

/*
Стек вызовов здесь выглядит так:

метод Main вызывает метод Method1, который, в свою очередь, вызывает Method2. И в методе Method2 генерируется DivideByZeroException.

Method2
Method1 ---------------- это примерный вид стека вызовов
Main


Что же происходит?

1. На самом верху стека, в Method2 генерируется исключение DivideByZeroException
2. Код, который вызывал исключение, помещен в try..catch, но блока который обрабатывает DivideByZeroException нет.
3. Система опускается вниз, в метод Method1, и здесь вызов Method2 помещён в конструкцию try..catch, однако здесь также не существует
блока, обрабатывающего DivideByZeroException.
4. Система опускается в метод Main, где вызов Method1 помещён в try..catch, и находит нужный блок catch.
5. Система нашла нужный блок catch, но обработка исключения пока что не выполняется. Система поднимается обратно в самый верх к 
методу, где было вызвано исключение, и выполняет finally в Method2.
6. Система возвращается в Method1 и выполняет блок finally там.
7. Затем система переходит в Main, выполняет там catch и finally
8. И наконец выполняется код, который идёт после конструкции try..catch внутри Main.

Код который идёт после конструкций try..catch в методах Method1 и Method2 не выполняется, потому что обработчик исключения найден именно
в методе Main.
*/

// Часть 2. Pattern matching. Паттерн типов.

/*
Фактически pattern matching выполняет сопоставление некоторого значения с некоторым шаблоном. И если сопоставление прошло успешно, то
выполняются определенные действия. Язык C# позволяет выполнять различные типы сопоставлений.

Паттерн типов, или type pattern позволяет проверить некоторое значение на соответствие некоторому типу:

значение is тип переменная_типа

Например, у нас есть следующие классы:
*/
/*
Класс Employee представляет работника, а класс Manager - менеджера. Оба класса реализуют метод Work. Кроме того, класс Manager определяет
свойство IsOnVacation.

С помощью паттерна типов проверим, представляет ли объект Employee класс Manager
*/

// Employee tom = new Manager();
// UseEmployee(tom); // должно вывести Manager works

// void UseEmployee(Employee emp)
// {
//     if(emp is Manager manager && manager.IsOnVacation == false)
//     {
//         manager.Work()
//     }
//     else
//     {
//         Console.WriteLine("Преобразование недопустимо.");
//     }
// }

/*
Здесь в методе UseEmployee значение emp сопоставляется с типом Manager. То есть в данном случае в качестве шаблона выступает тип Manager.
Если сопоставление прошло успешно(то есть значение emp представляет тип Manager), в переменной manager оказывается объект emp. И далее
мы можем вызвать у него методы и свойства.

Также мы можем использовать constant pattern - сопоставление с некоторой константой.

*/

using System.ComponentModel;

var message = "hello";

if(message is "hello")
{
    Console.WriteLine("hello");
}

// Подобным образом можно проверить значение на null:

// Employee? bob = new Employee();
// Employee? tom = null;

// UseEmployee(bob);
// UseEmployee(tom);

// void UseEmployee(Employee? emp)
// {
//     if(emp is not null) emp.Work();
// }

// Кроме конструкции if сопоставление паттернов может применяться в конструкции switch.

// Employee bob = new Employee();
// Employee tom = new Manager();
// UseEmployee(tom); // Manager works.
// UseEmployee(bob); // Object is not manager

// void UseEmployee(Employee? emp)
// {
//     switch(emp)
//     {
//         case Manager manager:
//             manager.Work();
//             break;
//         case null:
//             Console.WriteLine("Object is null");
//             break;
//         default:
//             Console.WriteLine("Object is not manager.");
//             break;
//     }
// }

// С помощью выражения when можно вводить дополнительные условия в конструкцию case:
// Employee bob = new Manager() {IsOnVacation = true};
// Employee tom = new Manager() { IsOnVacation = false};
// UseEmployee(tom);
// UseEmployee(bob);

// void UseEmployee(Employee? emp)
// {
//     switch(emp)
//     {
//         case Manager manager when !manager.IsOnVacation:
//             manager.Work();
//             break;
//         case null:
//             Console.WriteLine("Employee is null");
//             break;
//         default:
//             Console.WriteLine("Employee doesn't work");
//             break;
//     }
// }


// class Employee
// {
//     public virtual void Work() => Console.WriteLine("Employee works");
// }

// class Manager : Employee
// {
//     public virtual void Work() => Console.WriteLine("Manager works");
//     public bool IsOnVacation {get;set;}
// }


// Часть 2. Паттерн свойств.

/* Паттерн свойств позволяет нам сравнивать со значением определённых свойств некоторого объекта. Например, пусть у нас есть следующий
класс(Person)*/

// Например, в зависимости от языка пользователя выведем ему определённое сообщение, применив паттерн свойств:

// Person tom = new Person{ Language = "english", Status = "User", Name = "Tom"};
// Person pierre = new Person{ Language = "french", Status = "User", Name = "Pierre"};

// SayHello(tom);
// SayHello(pierre);

// void SayHello(Person person)
// {
//     if(person is Person{Language: "french"}) Console.WriteLine("Bonjoooooour (. ❛ ᴗ ❛.)");
//     else Console.WriteLine("Halloooooo! :3");
// }


/*
Здесь метод SayHello в качестве параметра принимает объект Person и сопоставляет его с  некоторым паттерном. В качестве паттерна
выступает выражение Person{Language:"french"}. То есть параметр person должен представлять собой объект Person, у которого значение свойства 
Language равно "french".

При этом можно задействовать набор свойств. Например, добавить проверку по свойству Status:
*/

// Person tom = new Person{Language = "english", Status = "User", Name="Tom"};
// Person pierre = new Person{Language = "french", Status = "User", Name = "Pierre"};
// Person admin = new Person{Language="german", Status = "Admin", Name = "Admin"};

// SayHello(admin);
// SayHello(pierre);
// SayHello(tom);

// void SayHello(Person person)
// {
//     if(person is Person{Language:"english", Status: "Admin"}) Console.WriteLine("admiiiiiiiiiiiiiiiiiiiiin hallooooooooooooo!! (⓿_⓿)");
//     else if(person is Person{Language:"french"}) Console.WriteLine("Bonjoooooour (. ❛ ᴗ ❛.)");
//     else Console.WriteLine("Halloooooo! :3");
// }

// Теперь выражение if проверяет, соответствует ли параметр person объекту Person, у которого свойства Language и Status имеют определённые
// значения.


// Подобным образом паттерн свойств применим в конструкции switch:

// string GetMessage(Person? p) => p switch
// {
//     {Language:"english"} => "Halloooooo! :3",
//     {Status:"Admin", Language:"german"} => "admiiiiiiiiiiiiiiiiiiiiin hallooooooooooooo!! (⓿_⓿)",
//     {Language:"french",} => "Bonjoooooour (. ❛ ᴗ ❛.)",
//     {} => "undefined",
//     null => "null"
// }; // для switch сохраняется правило - кейсы должны идти от более специфичных к более общим.
// Console.WriteLine(GetMessage(tom));
// Console.WriteLine(GetMessage(pierre));
// Console.WriteLine(GetMessage(admin));

/*
Кроме того, мы можем определять в паттернах свойств переменные, передавать этим переменным значения объекта и использовать при возвращении 
значения.
*/

// string GetMessage(Person? p) => p switch
// {
//     {Language:"german", Status:"Admin"} => "Heillllll, mein adminnnnno!",
//     { Language:"french", Name: var name} => $"Bonjoooooour, {name} (. ❛ ᴗ ❛.)",
//     {Language:var lang} => $"Unknown language: {lang}",
//     null => "null"
// };


// Person pierre = new Person {Language = "french", Status = "user", Name = "Pierre"};
// Person tomas = new Person{Language = "german", Status= "Admin", Name = "Tomas"};
// Person pablo = new Person{Language = "spanish", Status = "user", Name = "Pablo"};
// Person? bob = null;

// Console.WriteLine(GetMessage(pierre));
// Console.WriteLine(GetMessage(tomas));
// Console.WriteLine(GetMessage(pablo));
// Console.WriteLine(GetMessage(bob));

// class Person
// {
//     public string Name {get;set;} = "";
//     public string Status {get; set;} = "";
//     public string Language {get; set;} = "";

// }

/* 
Стоит отметить, что начиная с версии C#10 было упрощено сопоставление со свойствами вложенных объектов. Допустим, у нас есть следующие
классы Employee и Company (str 334 etc.)
Класс Company определяет свойство Title, которое хранит название компании. Класс Employee определяет сотрудника компании и в свойстве
Company хранит компанию.Применим паттерн свойств на основе свойств вложенного объекта Company.
*/

// var microsoft = new Company("Microsoft");
// var google = new Company("Google");
// var tom = new Employee("Tom", microsoft);
// var bob = new Employee("Bob", google);

// PrintCompany(tom);
// PrintCompany(bob);

// void PrintCompany(Employee employee)
// {
//     if (employee is Employee{Company: {Title:"Microsoft"}}) Console.WriteLine($"{employee.Name} works in Microsoft");
//     else Console.WriteLine($"{employee.Name} works someware");
// }

/*
В методе PrintCompany объект employee сопоставляется с паттерном Employee{Company:{Title:"Microsoft"}}. То есть сотрудник должен
представлять объект Employee, у которого название компании равно Microsoft

Однако, мы можем сократить паттерн следующим образом
*/

// void PrintCompany(Employee employee)
// {
//     if (employee is Employee{Company.Title:"Microsoft"}) Console.WriteLine($"{employee.Name} works in Microsoft");
//     else Console.WriteLine($"{employee.Name} works someware");
// }

// class Employee
// {
//     public string Name{get;}
//     public Company Company{get;set;}
//     public Employee(string name, Company company)
//     {
//         Name = name;
//         Company = company;
//     }
// }

// class Company
// {
//     public string Title{get;}
//     public Company(string title) => Title = title;
// }

// Часть 3. Паттерн кортежей

/*
Паттерны кортежей позволяют сравнивать значения кортежей. Например, передадим в конструкцию switch кортеж с названием языка и времени дня
и в зависимости от переданных данных возвратим определённое сообщение:
*/

// string GetWelcome(string lang, string daytime) => (lang, daytime) switch
// {
//     ("english", "morning") => "Gooduuuu Morninguuuuuuuuu ◑﹏◐",
//     ("english", "evening") => "Gooooooduu Eveninguuuuuu (●'◡'●)",
//     ("german", "morning") => "Gutten Morgen!!",
//     ("german", "evening") => "Gutten Abend.",
//     _ => "Приффффффф :#"
// };

/*
Здесь в метод передаются два значения, из которых создаётся кортеж(можно и сразу передать в метод кортеж).
Далее в конструкции switch с помощью круглых скобок определяются значения, которым должны соответствовать элементы кортежа. Например,
выражение("english","morning") => "Gooduuuu Morninguuuuu ◑﹏◐" будет выполняться если одновременно lang = "english" и daytime = "morning"
*/

// message = GetWelcome("english", "morning");
// Console.WriteLine(message);

// message = GetWelcome("french", "evening");
// Console.WriteLine(message);

/*
Нам не обязательно сравнивать все значения кортежа, мы можем использовать только некоторые элементы кортежа. В случае, если мы не хотим
использовать элемент кортежа, мы ставим на его месте прочерк:*/

// string GetWelcome(string lang, string daytime, string status) => (lang, daytime, status) switch
// {
//     ("english", "morning", _) => "Gooduuuu Morninguuuuuuuuu ◑﹏◐",
//     ("english", "evening", _) => "Gooooooduu Eveninguuuuuu (●'◡'●)",
//     ("german", "morning", _) => "Gutten Morgen!!",
//     ("german", "evening", _) => "Gutten Abend.",
//     (_, _, "admin") => "Админ, хаюшкеееееее :# (★‿★)",
//     _ => "Приффффффф :#"
// };

/*
Теперь кортеж состоит из трёх элементов. Но первые четыре выражения вообще не используют последний элемент кортежа, допустим, он не важен,
поэтому вместо него ставится прочерк.
А в предпоследнем примере наоборот не важный первые два элемента.

Но, в любом случае, мы должны указать конкретные значения или прочерки для всех элементов кортежа.
*/

// message = GetWelcome("english", "evening", "user");
// Console.WriteLine(message);

// message = GetWelcome("russian", "night", "admin");
// Console.WriteLine(message);\


// Часть 4. Позиционный паттерн.

// Позиционный паттерн применяется к типу, у коготорого определён метод деконструктора. Например, определим класс MessageDetails(str 412)


// Теперь используем позиционный паттерн, и в зависимости от значений объекта MessageDetails возвратим определённое сообщение:


// string GetWelcome(MessageDetails details) => details switch
// {
//     (_, _, "admin") => "Админ, хаюшкеееееее :# (★‿★)",
//     ("english", "morning", _) => "Gooduuuu Morninguuuuuuuuu ◑﹏◐",
//     ("english", "evening", _) => "Gooooooduu Eveninguuuuuu (●'◡'●)",
//     ("german", "morning", _) => "Gutten Morgen!!",
//     ("german", "evening", _) => "Gutten Abend.",
//     _ => "Приффффффф :#"
// };

/*
Фактически этот паттерн похож нап ример с кортежами выше, только теперь вместо кортежа в switch передаётся объект MessageDetails. Через
метод деконструктора мы можем получить набор выходных параметров в виде кортежа и опять же по позиции сравнивать их с некоторыми
значениями в конструкции switch.
*/

// MessageDetails details1 = new MessageDetails{Language = "english", DateTime = "morning", Status = "user"};
// message = GetWelcome(details1);
// Console.WriteLine(message);

// MessageDetails details2 = new MessageDetails{Language = "german", DateTime = "evening", Status = "admin"};
// message = GetWelcome(details2);
// Console.WriteLine(message);

// MessageDetails details3 = new MessageDetails{Language = "german", DateTime = "evening", Status = "user"};
// message = GetWelcome(details3);
// Console.WriteLine(message);

// Также мы можем взять значения объекта MessageDetails и использовать их при создании результата метода:

// string GetWelcome(MessageDetails details) => details switch
// {
//     (_, _, "admin") => "Админ, хаюшкеееееее :# (★‿★)",
//     ("english", "morning", _) => "Gooduuuu Morninguuuuuuuuu ◑﹏◐",
//     ("english", "evening", _) => "Gooooooduu Eveninguuuuuu (●'◡'●)",
//     ("german", "morning", _) => "Gutten Morgen!!",
//     ("german", "evening", _) => "Gutten Abend.",
//     (var lang, var datetime, var status) => $"language {lang} is not found, datetime {datetime} is unknown, status {status} is undefined",
//     _ => "Приффффффф :#"
// };
/* Здесь в предпоследней строке switch мы получаем по позиции значения из MessageDetails в переменные lang, datetime и status, и используем
их для создания сообщения:*/

// MessageDetails details1 = new MessageDetails
// {
//     Language = "chinese",
//     DateTime = "night",
//     Status = "moderator"
// };

// message = GetWelcome(details1);
// Console.WriteLine(message);

// MessageDetails details2 = new MessageDetails
// {
//     Language = "english",
//     DateTime = "evening",
//     Status = "user"
// };
// message = GetWelcome(details2);
// Console.WriteLine(message);

// MessageDetails details3 = new MessageDetails
// {
//     Language = "english",
//     DateTime = "night",
//     Status = "user"
// };
// message = GetWelcome(details3);
// Console.WriteLine(message);

// class MessageDetails
// {
//     public string Language {get;set;} = "";
//     public string DateTime {get; set;} = "";
//     public string Status {get;set;} = "";

//     public void Deconstruct(out string lang, out string datetime, out string status)
//     {
//         lang = Language;
//         datetime = DateTime;
//         status = Status;
//     }
// }

// Часть 5. Реляционный и логические паттерны.

// В C# 9.0 в язык были добавлены дополнительные паттерны - реляционный и логический.

/*
Реляционный паттерн позволяет сравнивать передаваемое в конструкцию значение с некоторыми значениями с помощью операций сравнения.
Например, проценты по вкладу в банке зависят от суммы этого самого вклада. И вот так мы рассчитаем сумму процентов с использованием
реляционного паттерна:  
*/

decimal Calculate(decimal sum)
{
    return sum switch
    {
        <= 0 => 0,
        < 50000 => sum * 0.05m,
        < 100000 => sum * 0.1m,
        _ => sum * 0.2m
    };
}

Console.WriteLine(Calculate(-200));
Console.WriteLine(Calculate(0));
Console.WriteLine(Calculate(10000));
Console.WriteLine(Calculate(60000));
Console.WriteLine(Calculate(200000));


/*Логический же паттерн позволяет использовать логические операторы and и or для объединения операций сравнения. Например, передадим
в метод возраст и возвратим соответствующее сообщение:*/

string CheckAge(int age)
{
    return age switch
    {
        <1 or >110 => "Недействительный возраст. Я не верю.",
        >=1 and <18 => "Маловат ты ещё, подрасти бы.",
        _ => "Доступ разрешён."
    };
}

Console.WriteLine(CheckAge(200));
Console.WriteLine(CheckAge(0));
Console.WriteLine(CheckAge(17));
Console.WriteLine(CheckAge(18));

// Ещё один логический оепратор - not, используется для отрицания. Возвращает true, если его аргумент равен false.


// Часть 6. Паттерны списков.

/*Начиная с версии C#11 стал доступен паттерн списков. Он позволяет сопоставлять выражения со списками и массивами.*/

// Полное совпадение со списком/массивом:

Console.WriteLine(GetNumber(new[]{1,2,3,4,5}));
Console.WriteLine(GetNumber(new[]{1,2}));
Console.WriteLine(GetNumber(new int[] {}));
Console.WriteLine(GetNumber(new[]{1,2, 5}));

int GetNumber(int[] values) => values switch
{
    [1,2,3,4,5] => 1,
    [1,2,3] => 2,
    [1,2] => 3,
    [] => 4,
    _ => 5
};

// Аналогично вместо массивов можно применять списки:

List<int> numbers = new List<int>{1,2,3};

Console.WriteLine(GetNumber1(numbers));

int GetNumber1(List<int> values) => values switch
{
    [1,2,3,4,5] => 1,
    [1,2,3] => 2,
    [1,2] => 3,
    [] => 4,
    _ => 5
};

// В конструкции if точно также можно использовать паттерны списков:

int[]values = {1,2,3,4,5};
if(values is [1, 2, 3, 4, 5]) Console.WriteLine("[1, 2, 3, 4, 5]");

// Подстановка _

/*
С помощью паттерна _ можно обозначить одиночный элемент, который имеет любое значение. Например, паттерн [2, _, 5] соответствует любому
массиву из трёх элементов, в котором между 2 и 5 располагается произвольное значение. А массив [_, _] соответствует любому массиву из 
двух произвольных элементов.*/

Console.WriteLine(GetNumber2(new[] {2,3,5}));
Console.WriteLine(GetNumber2(new[] {2,4,6}));
Console.WriteLine(GetNumber2(new[] {1,2,5}));
Console.WriteLine(GetNumber2(new[] {9,2,1}));
Console.WriteLine(GetNumber2(new int[] {}));


int GetNumber2(int[] values) => values switch
{
    [2, _, 5] => 1,
    [2, _, _] => 2,
    [_, _, 5] => 3,
    [_, _, _] => 4,
    _ => 5
};

// slice-паттерн


/*
Для передачи произвольного количества элементов массива/списка используется slice-паттерн .. . Например, паттерн [1,2, .., 5] соответствует
массиву, который начинается на 1, затем идёт 2, а последний элемент массива - 5. При этом между 2 и 5 может располагаться произвольное количество
произвольных целых чисел. То есть паттерн [1,2, .. 5] будет соответствовать таким массивам, как:
*/
int[] arr1 = {1,2,3,4,5};
int[] arr2 = {1,2,5};
int[] arr3 = {1,2, 66, 77, 88, 5};

/*
С помощью паттерна .. можно задавать произвольное количество элементов как в начале, так и в конце массива/списка. Например, паттерн
[2, ..] представляет массив, который начинается на 2. А паттерн [.., 5] представляет массив, который заканчивается элементом 5.
Паттерн [..] представляет массив, который содержит произвольное количество элементов. Например:
*/

Console.WriteLine(GetNumber3(new[] {2,5}));
Console.WriteLine(GetNumber3(new[] {2, 3, 4, 5}));
Console.WriteLine(GetNumber3(new[] {2, 5, 5, 5, 5}));

Console.WriteLine(GetNumber3(new[] {2}));
Console.WriteLine(GetNumber3(new[] {2,3, 4}));

Console.WriteLine(GetNumber3(new[] {3,4 ,5}));
Console.WriteLine(GetNumber3(new[] {5}));

Console.WriteLine(GetNumber3(new int[] {}));
Console.WriteLine(GetNumber3(new[] {1}));
Console.WriteLine(GetNumber3(new[] {1, 2, 3}));



int GetNumber3(int[] values) => values switch
{
    [2, .., 5] => 1, // первый элемент 2, последний - 5
    [2, ..] => 2, // первый элемент - 2
    [.., 5] => 3, // последний элемент - 5
    [..] => 4 // произвольное кол-во элементов
};

// slice-паттерн можно сочетать с символом подстановки _, например:

int GetNumber4(int[] values) => values switch
{
    [_, .., _] => 1,
    [..] => 2
};

Console.WriteLine(GetNumber4(new[] {3,4 ,5}));
/* 
В данном случае паттерн [_, .., _] предполагает массив, который состоит как минимум из двух произвольных элементов, и между первым и
последним элементом может находиться произвольное количество других элементов.
*/

// Получение элементов в переменные.

// Отдельные значения массива/списка можно получить в переменные, например:

int[] numbers1 = {2,3,5};
if(numbers is [var first, var second, .., var last]) Console.WriteLine($"first: {first}, second: {second}, last: {last}");

// В этом случае первый элемент получается в first, второй в second, последний - в last.

// Создадим пример с разными массивами:

Console.WriteLine(GetData(new[] {1,2,3}));

Console.WriteLine(GetData(new[] {1,2,3, 3, 25, 123454123, 12}));

Console.WriteLine(GetData(new[] {2, 4, 6, 8}));

Console.WriteLine(GetData(new[] {1, 2}));


string GetData(int[] values) => values switch
{
    [var first, var second, .., var last] =>  $"first: {first}, second: {second}, last: {last}",
    [..] => "Array has less than 3 elements."
};

/* При этом значения, которые проектируются на паттерн .., также можно получить в переменную. Например, в паттерне
[2, .. var middle, 5] элементы, которые проектируются на .. передаются в переменную middle
*/

Console.WriteLine(GetSlice(new[] {2,3,4,5}));
Console.WriteLine(GetSlice(new[] {2,4, 6, 8}));
Console.WriteLine(GetSlice(new[] {1, 2, 3, 5}));
Console.WriteLine(GetSlice(new[] {1, 2, 3, 4}));
Console.WriteLine(GetSlice(new int[] {}));

string GetSlice(int[] values) => values switch
{
    [2, .. var middle, 5] => $"Middle: {string.Join(", ", middle)}",
    [2, .. var end] => $"End: {string.Join(", ", end)}",
    [.. var start, 5]=> $"Start: {string.Join(", ", start)}",
    [.. var all] => $"All: {string.Join(", ", all)}"
};

// Свойства коллекций

/*Стоит отметить, что поскольку списки и массивы - обычные классы C#, которые имеют свойства, то для них мы также можем применять
паттерн свойств. Объединение паттерна свойств и паттерна списков позволяет упростить решение некоторых задач. Например, задача:
если массив имеет три элемента, разложить его на три переменных:
*/

int[] ex_arr = { 2, 3, 5};

if(ex_arr is {Length: 3} and [var pervoe, var vtoroe, var third]) Console.WriteLine($"First is {pervoe}, second is {vtoroe} and third is {third}");