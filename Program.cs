Console.Write("Enter a positive number N: ");
int N = int.Parse(Console.ReadLine());

if (N <= 0)
{
    Console.WriteLine("Please enter a positive number only.");
    return;
}

for (int i = 1; i <= N; i++)
{
    for (int j = 1; j <= N; j++)
    {
        Console.WriteLine($"{i} x {j} = {i * j}");
    }
    Console.WriteLine();
}