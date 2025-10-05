
string input = "";
double balance = 0;
double totalBalance = 0;

while (input != "End")
{
    input = Console.ReadLine();

    if (input != "End")
    {
        balance += double.Parse(input);
        if (balance >= 0)
        {
            Console.WriteLine($"Increase: {balance:f2}");
        }
        else 
        {
            Console.WriteLine($"Decrease: {(Math.Abs(balance)):f2}");
        }
        totalBalance += balance;
    }
    balance = 0;

}
Console.WriteLine($"Balance: {totalBalance:f2}");