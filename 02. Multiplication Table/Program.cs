int input = int.Parse(Console.ReadLine());

int result = 0;

for (int i = 1; i <= 10; i++)
{
    result = input * i;
    Console.WriteLine($"{input} x {i} = {result}");
    result = 0;
}