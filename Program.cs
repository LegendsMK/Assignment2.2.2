//Write a simple Maths class (Don't use the keyword Math) 

public class Arithmetics

//Write overloaded methods with logic to perform addition and multiplication of different data types.
{
    // A. Add (int num1, int num2) - returns the sum of two integers
    public static int Add(int num1, int num2)
    {
        return num1 + num2;
    }
    // B. Add (decimal num1, decimal num2, decimal num3) - returns the sum of three decimal numbers
    public static decimal Add(decimal num1, decimal num2, decimal num3)
    {
        return num1 + num2 + num3;
    }
    // C. Multiply (float num1, float num2) - returns the product of two float numbers
    public static float Multiply(float num1, float num2)
    {
        return num1 * num2;
    }
    // D. Multiply (float num1, float num2, float num3) - returns the product of three float numbers
    public static float Multiply(float num1, float num2, float num3)
    {
        return num1 * num2 * num3;
    }
}

//Give choice to user to call different methods:

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose an operation:");
        Console.WriteLine("1. Add two integers");
        Console.WriteLine("2. Add three decimal numbers");
        Console.WriteLine("3. Multiply two float numbers");
        Console.WriteLine("4. Multiply three float numbers");
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 1:
                Console.WriteLine("Enter first integer:");
                int int1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter second integer:");
                int int2 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Result: {Arithmetics.Add(int1, int2)}");
                break;
            case 2:
                Console.WriteLine("Enter first decimal number:");
                decimal dec1 = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("Enter second decimal number:");
                decimal dec2 = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("Enter third decimal number:");
                decimal dec3 = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine($"Result: {Arithmetics.Add(dec1, dec2, dec3)}");
                break;
            case 3:
                Console.WriteLine("Enter first float number:");
                float float1 = Convert.ToSingle(Console.ReadLine());
                Console.WriteLine("Enter second float number:");
                float float2 = Convert.ToSingle(Console.ReadLine());
                Console.WriteLine($"Result: {Arithmetics.Multiply(float1, float2)}");
                break;
            case 4:
                Console.WriteLine("Enter first float number:");
                float f1 = Convert.ToSingle(Console.ReadLine());
                Console.WriteLine("Enter second float number:");
                float f2 = Convert.ToSingle(Console.ReadLine());
                Console.WriteLine("Enter third float number:");
                float f3 = Convert.ToSingle(Console.ReadLine());
                Console.WriteLine($"Result: {Arithmetics.Multiply(f1, f2, f3)}");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}
