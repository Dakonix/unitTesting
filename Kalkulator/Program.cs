using System.Linq.Expressions;

public class Calculator
{
    public int setX()
    {
        Console.Write("Podaj x: ");
        return Convert.ToInt32(Console.ReadLine());
    }
    public int setY()
    {
        Console.Write("Podaj y: ");
        return Convert.ToInt32(Console.ReadLine());
    }
    public int Add(int x, int y)
    {
        return x + y;
    }
    public int Subtract(int x, int y)
    {
        return x - y;
    }
    public int Multiply(int x, int y)
    {
        return x * y;
    }
    public int Divide(int x, int y)
    {
        if (y == 0) throw new DivideByZeroException();
        else return x / y;
    }
    public int Factor(int x)
    {
        if (x < 0) throw new SilniaException("Bledna Wartosc Dla Silnii");
        else
        {
            int result = 1;
            for (int i = x; i > 1; i--)
            {
                result *= i;
            }
            return result;
        }
    }
}
public class SilniaException : Exception
{
    public SilniaException(string message) : base(message) { }
}
class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        int x, y;
        Calculator calculator = new Calculator();
        while (running)
        {
            Console.WriteLine("0-zakoncz\n1-dodawanie\n2-odejmowanie\n3-mnozenie\n4-dzielenie\n5-silnia");
            int val = Convert.ToInt32(Console.ReadLine());
            switch (val)
            {
                case 0:
                    {
                        running = false;
                        break;
                    }
                case 1:
                    {
                        x = calculator.setX();
                        y = calculator.setY();
                        Console.WriteLine(calculator.Add(x, y));
                        break;
                    }
                case 2:
                    {
                        x = calculator.setX();
                        y = calculator.setY();
                        Console.WriteLine(calculator.Subtract(x, y));
                        break;
                    }
                case 3:
                    {
                        x = calculator.setX();
                        y = calculator.setY();
                        Console.WriteLine(calculator.Multiply(x, y));
                        break;
                    }
                case 4:
                    {
                        x = calculator.setX();
                        y = calculator.setY();
                        Console.WriteLine(calculator.Divide(x, y));
                        break;
                    }
                case 5:
                    {
                        x = calculator.setX();
                        Console.WriteLine(calculator.Factor(x));
                        break;
                    }
            }
        }
    }
}