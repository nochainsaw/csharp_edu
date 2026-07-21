using System.Security.Cryptography.X509Certificates;

int Sum(int x, int y)
{
    int result = x + y;
    return result;
}

int Sub(int x, int y)
{
    int result = x - y;
    return result;
}

int Multiply(int x, int y)
{
    int result = x * y;
    return result;
}

int Division(int x, int y)
{
    int result = x / y;
    return result;
}

int Remains(int x, int y)
{
    int result = x % y;
    return result;
}

Console.WriteLine("-------- Калькулятор 3000 приветствует вас. Введите своё первое число: ");
int x = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("-------- Великолепно. Я ожидаю от вас второе число:");
int y = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("А теперь выберите желаемую операцию, пожалуйста: +, -, *, /, % ");

char op = Convert.ToChar(Console.ReadLine());
switch (op)
{
    case '+':
        Console.WriteLine($"{x} + {y} = {Sum(x, y)}");
        break;
    case '-':
        Console.WriteLine($"{x} - {y} = {Sub(x, y)}");
        break;
    case '*':
        Console.WriteLine($"{x} * {y} = {Multiply(x, y)}");
        break;
    case '/':
        if(y == 0)
        {
            Console.WriteLine("Такие вопросы идут мимо кассы. Перезапускай.");
        }
        else
        {
            Console.WriteLine($"{x} / {y} = {Division(x, y)}");
        }
        break;
    case '%':
        if(y == 0)
        {
            Console.WriteLine("Такие вопросы идут мимо кассы. Перезапускай.");
        }
        else
        {
            Console.WriteLine($"{x} % {y} = {Remains(x, y)}");
        }
        break;

}