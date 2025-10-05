int number = int.Parse(Console.ReadLine());

int number2 = number;

int power = int.Parse(Console.ReadLine());

for (int i = 1; i < power; i++)
{
    number *= number2;
}
Console.WriteLine(number);