int input = int.Parse(Console.ReadLine());
int sum = 0;
for (int i = 1; i <= input; i++)
{
    char letter = char.Parse(Console.ReadLine());
    if (letter == 'a')
    {
        sum += 1;
    }
    if (letter == 'e')
    {
        sum += 2;
    }
    if (letter == 'i')
    {
        sum += 3;
    }
    if (letter == 'o')
    {
        sum += 4;
    }
    if (letter == 'u')
    {
        sum += 5;
    }
}
Console.WriteLine(sum);