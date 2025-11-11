//1. это набор не завсмых от процессора от инструкции, в которой не компилируются прогграмы написаны на языке .NET
//    MSIL является промежуточным звеном между исходным кодом и машинным кодом.
//2. desimal b1 = 3.14 m 
//3.Тернарный оператор используется для сокращенной записи условного выражения. Он возвращает одно из двух значений в зависимости от условия.
//csharp int x = 10;
//string result = (x > 5) ? "Больше 5" :
//4.  break -полностью прерывает выполнение цикла
//    continue - прерывает текущую итерацию цикла и переходит к следующей
//5.Метод с ключевым словом void не возвращает никакого значения.
//6.  int[,] matrix = new int[3, 4]; матрица  или с инициализацией int[,] matrix2 = {(1, 2, 3}, {4, 5, 6}};
//7.Инкапсуляция - это принцип ООП, который объединяет данные и методы для работы с ними в одном классе, скрывая внутреннюю реализацию. В С# реализуется с помощью модификаторов доступа (private, protected, public) и свойств.
//8.Статический конструктор
//инициализирует статические поля
//класса. Выполняется один раз:
//Перед созданием первого экземпляра класса
//Перед первым обращением к статическим членам класса
//9. sealed используется для запрета наследования от класса или переопределения метода. Не всегда допустимо - может ограничивать расширяемость кода.
//10. sealed используется для запрета наследования от класса или переопределения метода. Не всегда допустимо - может ограничивать расширяемость кода.


//Практическая часть
//11. 
using System.Net.NetworkInformation;

public static class FactorialCalculator
{
    public static long Factorial(int n)
    {
        if (n < 0) throw new ArgumentException("Число должно быть неотрицательным");

        long result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }

    public static bool IsFactorial(long number)
    {
        if (number <= 0) return false;
        if (number == 1) return true;

        long temp = 1;
        for (int i = 1; i <= 20; i++)
        {
            temp *= i;
            if (temp == number) return true;
            if (temp > number) break;
        }
        return false;
    }

    public static void PrintFactorials(int from, int to)
    {
        for (int i = from; i <= to; i++)
        {
            try
            {
                Console.WriteLine($"{i}! = {Factorial(i)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{i}! - ошибка: {ex.Message}");
            }
        }
    }
}

//12.
using System;

public class Program
{
    // Универсальный метод для обмена значений двух переменных
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static void Main()
    {
        Console.WriteLine("=== Обмен значений целых чисел ===");
        int x = 5, y = 10;
        Console.WriteLine($"До обмена: x = {x}, y = {y}");
        Swap(ref x, ref y);
        Console.WriteLine($"После обмена: x = {x}, y = {y}");

        Console.WriteLine("\n=== Обмен значений строк ===");
        string s1 = "Hello", s2 = "World";
        Console.WriteLine($"До обмена: s1 = {s1}, s2 = {s2}");
        Swap(ref s1, ref s2);
        Console.WriteLine($"После обмена: s1 = {s1}, s2 = {s2}");

        Console.WriteLine("\n=== Обмен значений дробных чисел ===");
        double d1 = 3.14, d2 = 2.71;
        Console.WriteLine($"До обмена: d1 = {d1}, d2 = {d2}");
        Swap(ref d1, ref d2);
        Console.WriteLine($"После обмена: d1 = {d1}, d2 = {d2}");

        Console.WriteLine("\n=== Обмен значений символов ===");
        char c1 = 'A', c2 = 'Z';
        Console.WriteLine($"До обмена: c1 = {c1}, c2 = {c2}");
        Swap(ref c1, ref c2);
        Console.WriteLine($"После обмена: c1 = {c1}, c2 = {c2}");

        Console.WriteLine("\n=== Обмен значений булевых переменных ===");
        bool b1 = true, b2 = false;
        Console.WriteLine($"До обмена: b1 = {b1}, b2 = {b2}");
        Swap(ref b1, ref b2);
        Console.WriteLine($"После обмена: b1 = {b1}, b2 = {b2}");
    }
}
