Console.Write("Enter your Coefficient: ");
double a = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter your Constant: ");
double b = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter your Answer: ");
double c = Convert.ToDouble(Console.ReadLine());

double x = (c - b) / a;
Console.WriteLine("For " + a + "x + " + b + " = " + c + ", x = " + x);

Console.ReadKey();


