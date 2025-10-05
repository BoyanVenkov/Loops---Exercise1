int input = int.Parse(Console.ReadLine());
int number = 0;
int lastNum = input;

while (number != input)
{
    number = int.Parse(Console.ReadLine());


    if (number == input)
    {
        Console.WriteLine(lastNum * 1.2);
        return;
    }
    lastNum = number;

}