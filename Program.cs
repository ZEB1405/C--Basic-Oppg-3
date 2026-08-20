namespace C__Oppg_3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the calculator!");
        Console.WriteLine("Enter a list of numbers separated by space:");
        List<double> numbers = new List<double>();
        string input = Console.ReadLine() ?? string.Empty;
        foreach (string value in input.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!double.TryParse(value, out double number))
            {
                Console.WriteLine($"'{value}' is not a valid number.");
                return;
            }

            numbers.Add(number);
        }

        if (numbers.Count < 2)
        {
            Console.WriteLine("Please enter at least two numbers.");
            return;
        }

        Console.WriteLine("Choose an operation: 1 for addition, 2 for subtraction, 3 for multiplication, 4 for division");
        int operation = Convert.ToInt32(Console.ReadLine());

        Calculator calc = new Calculator();
        bool hasTwoNumbers = numbers.Count == 2;

        switch (operation)
        {
            case 1:
                Console.WriteLine($"Result: {(hasTwoNumbers ? calc.Add(numbers[0], numbers[1]) : calc.Add(numbers))}");
                break;
            case 2:
                Console.WriteLine($"Result: {(hasTwoNumbers ? calc.Subtract(numbers[0], numbers[1]) : calc.Subtract(numbers))}");
                break;
            case 3:
                Console.WriteLine($"Result: {(hasTwoNumbers ? calc.Multiply(numbers[0], numbers[1]) : calc.Multiply(numbers))}");
                break;
            case 4:
                Console.WriteLine($"Result: {(hasTwoNumbers ? calc.Divide(numbers[0], numbers[1]) : calc.Divide(numbers))}");
                break;
            default:
                Console.WriteLine("Invalid operation.");
                break;
        }

    }
}


public class Calculator
{
    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Add(List<double> numbers)
    {
        double sum = 0;
        foreach (double number in numbers)
        {
            sum += number;
        }
        return sum;
    }

    public double Subtract(double a, double b)
    {
        return a - b;
    }

    public double Subtract(List<double> numbers)
    {
        double difference = numbers[0];
        for (int i = 1; i < numbers.Count; i++)
        {
            difference -= numbers[i];
        }
        return difference;
    }

    public double Multiply(double a, double b)
    {
        return a * b;
    }

    public double Multiply(List<double> numbers)
    {
        double product = 1;
        foreach (double number in numbers)
        {
            product *= number;
        }
        return product;
    }


    public double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }
        return (double)a / b;
    }

    public double Divide(List<double> numbers)
    {
        double quotient = numbers[0];
        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }

            quotient /= numbers[i];
        }

        return quotient;
    }
}