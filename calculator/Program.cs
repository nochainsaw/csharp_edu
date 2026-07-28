int ReadInt(string prompt)
{
    int result;
    Console.WriteLine(prompt);
    while(!int.TryParse(Console.ReadLine(), out result)) Console.WriteLine("Вы ввели не число, введите пожалуйста число.");
    return result;
}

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

int x = ReadInt("-------- Калькулятор 3000 приветствует вас. Введите своё первое число: ");
int y = ReadInt("-------- Великолепно. Я ожидаю от вас второе число:");
Console.WriteLine("А теперь выберите желаемую операцию, пожалуйста: +, -, *, /, % ");


string result;

try{
char op = Convert.ToChar(Console.ReadLine());
result = op switch
{
    '+' => $"{x} + {y} = {Sum(x, y)}",
    '-' => $"{x} - {y} = {Sub(x, y)}",
    '*' => $"{x} * {y} = {Multiply(x, y)}",
    '/' when y == 0 => "Такие вопросы идут мимо кассы. Перезапускай.",
    '/' => $"{x} / {y} = {Division(x, y)}",
    '%' when y == 0 =>"Такие вопросы идут мимо кассы. Перезапускай.",
    '%' => $"{x} % {y} = {Remains(x, y)}",
    _ => "Выражайся яснее, бред какой-то написал."
    
};
var entry = new CalculationEntry(x, y, op, result);
Console.WriteLine($"Record записанных переменных: {entry}");
}
catch (System.FormatException)
{
    result = "Ну, плохая идея была, знаешь ли. Это не символ никакой.";
}

Console.WriteLine(result);
record CalculationEntry(int X, int Y, char Operation, string Result);