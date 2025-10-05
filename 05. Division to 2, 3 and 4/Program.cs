int n = int.Parse(Console.ReadLine());

double div2 = 0;
double div3 = 0;
double div4 = 0;

for (int i = 1; i <= n; i++)
{ 
    double number = double.Parse(Console.ReadLine());

    if (number % 2 == 0 )
    {
        div2++;
    }
    if (number % 3 == 0)
    {
        div3++;
    }
    if (number % 4 == 0)
    {
        div4++;
    }
}
double div2Percent = div2 * 100 / n;
double div3Percent = div3 * 100 / n;
double div4Percent = div4 * 100 / n;

Console.WriteLine($"{div2Percent:f2}%");
Console.WriteLine($"{div3Percent:f2}%");
Console.WriteLine($"{div4Percent:f2}%");