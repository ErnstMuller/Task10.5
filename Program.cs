using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Удаление цифры k из числа n");
        Console.Write("Введите натуральное число n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите цифру k для удаления (0-9): ");
        int k = int.Parse(Console.ReadLine());

        if (k < 0 || k > 9)
        {
            Console.WriteLine("Цифра должна быть от 0 до 9");
            return;
        }

        if (n == 0 && k == 0)
        {
            Console.WriteLine("Результат: 0");
            return;
        }

        int result = 0;
        int multiplier = 1;
        int temp = Math.Abs(n);
        bool isNegative = n < 0;

        while (temp > 0)
        {
            int digit = temp % 10;
            temp /= 10;

            if (digit != k)
            {
                result += digit * multiplier;
                multiplier *= 10;
            }
        }

        if (isNegative)
            result = -result;

        Console.WriteLine($"Результат после удаления цифры {k}: {result}");
    }
}