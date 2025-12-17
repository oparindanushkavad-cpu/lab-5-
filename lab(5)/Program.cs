Console.Write("x = ");
double x = Convert.ToDouble(Console.ReadLine());

Console.Write("y = ");
double y = Convert.ToDouble(Console.ReadLine());

bool result = y >= 0 && y <= 2 - x * x;
Console.WriteLine(result);