
int input = int.Parse(Console.ReadLine());
int original = input;
int digit = 0;

while (input != 0)
{
    digit = input % 10;
    if (original % digit != 0)
    {
        Console.WriteLine($"{original} is not special");
        return;
    }
    input /= 10;

}
Console.WriteLine($"{original} is special");