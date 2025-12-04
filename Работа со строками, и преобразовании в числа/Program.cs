using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введи число: ");
        string userInput = Console.ReadLine();
        var result = CanConvertToNumbers(userInput);

        Console.WriteLine($"Можно преобразовать в int: {result.parseInt}");
        Console.WriteLine($"Можно преобразовать в double: {result.parseDouble}");

        Console.WriteLine("Введи число, которое хочешь перевести: ");
        string number = Console.ReadLine();

        Console.WriteLine("Из какой системы вводим: ");
        int transSystem = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Введи систему счисления для перевода: ");
        int trans = Convert.ToInt32(Console.ReadLine());

        ConvertBase(number, transSystem, trans);
    }

    public static (bool parseInt, bool parseDouble) CanConvertToNumbers(string input)
    {
        bool parseInt = int.TryParse(input, out _);
 
        bool parseDouble = double.TryParse(input, out _);

        return (parseInt, parseDouble);
    }

    public static string ConvertBase(string number, int fromBase, int toBase)
    {
        long decimalValue = 0;
        foreach (char digit in number)
        {
            int value = char.IsDigit(digit) ? digit - '0' : digit - 'A' + 10;
            decimalValue = decimalValue * fromBase + value;
        }

        if (decimalValue == 0) return "0";

        StringBuilder result = new StringBuilder();
        while (decimalValue > 0)
        {
            int remainder = (int)(decimalValue % toBase);
            char digit = (remainder < 10) ? (char)('0' + remainder) : (char)('A' + remainder - 10);
            result.Insert(0, digit);
            decimalValue /= toBase;
            Console.WriteLine(result.ToString());
        }

        return result.ToString();
    }
}
