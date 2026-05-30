using System.Numerics;
using System.Runtime.CompilerServices;
using Arithmetic.BigInt;
using Arithmetic.BigInt.MultiplyStrategy;

void TestSimple()
{
    /*
    0 + 0 = 0
    -0 + 0 = 0
    0 + -0 = 0
    -0 + -0 = 0
    */
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"0 + 0 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"-0 + 0 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"0 + -0 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"-0 + -0 = 0: {ok}");
    }

    /*
    0 - 0 = 0
    -0 - 0 = 0
    0 - -0 = 0
    -0 - -0 = 0
    */
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"0 - 0 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"-0 - 0 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"0 - -0 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"-0 - -0 = 0: {ok}");
    }

    /*
    5 + 0 = 5
    5 + -0 = 5
    -5 + 0 = -5
    -5 + -0 = -5
    */
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"5 + 0 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"5 + -0 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"-5 + 0 = -5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"-5 + -0 = -5: {ok}");
    }

    /*
    5 - 0 = 5
    5 - -0 = 5
    -5 - 0 = -5
    -5 - -0 = -5
    */
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"5 - 0 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"5 - -0 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"-5 - 0 = -5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 0 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"-5 - -0 = -5: {ok}");
    }

    /*
    0 + 5 = 5
    -0 + 5 = 5
    0 + -5 = -5
    -0 + -5 = -5
    */
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"0 + 5 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"-0 + 5 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"0 + -5 = -5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"-0 + -5 = -5: {ok}");
    }

    /*
    0 - 5 = -5
    0 - -5 = 5
    -0 - 5 = -5
    -0 - -5 = 5
    */
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"0 - 5 = -5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"0 - -5 = 5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, true);
        Console.WriteLine($"-0 - 5 = -5: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 0 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5 }, false);
        Console.WriteLine($"-0 - -5 = 5: {ok}");
    }

    /*
    5 + 5 = 10
    5 + -5 = 0
    -5 + 5 = 0
    -5 + -5 = -10
    */
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 10 }, false);
        Console.WriteLine($"5 + 5 = 10: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"5 + -5 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"-5 + 5 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 10 }, true);
        Console.WriteLine($"-5 + -5 = -10: {ok}");
    }

    /*
    5 - 5 = 0
    5 - -5 = 10
    -5 - 5 = -10
    -5 - -5 = 0
    */
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"5 - 5 = 0: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 10 }, false);
        Console.WriteLine($"5 - -5 = 10: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 10 }, true);
        Console.WriteLine($"-5 - 5 = -10: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 5 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 0 }, false);
        Console.WriteLine($"-5 - -5 = 0: {ok}");
    }

    /*
    2 + 5 = 7
    2 + -5 = -3
    -2 + 5 = 3
    -2 + -5 = -7
    */
    {
        var a = new BetterBigInteger(new uint[] { 2 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 7 }, false);
        Console.WriteLine($"2 + 5 = 7: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 2 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 3 }, true);
        Console.WriteLine($"2 + -5 = -3: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 2 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 3 }, false);
        Console.WriteLine($"-2 + 5 = 3: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 2 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 7 }, true);
        Console.WriteLine($"-2 + -5 = -7: {ok}");
    }

    /*
    2 - 5 = -3
    2 - -5 = 7
    -2 - 5 = -7
    -2 - -5 = 3
    */
    {
        var a = new BetterBigInteger(new uint[] { 2 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 3 }, true);
        Console.WriteLine($"2 - 5 = -3: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 2 }, false);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 7 }, false);
        Console.WriteLine($"2 - -5 = 7: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 2 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 7 }, true);
        Console.WriteLine($"-2 - 5 = -7: {ok}");
    }
    {
        var a = new BetterBigInteger(new uint[] { 2 }, true);
        var b = new BetterBigInteger(new uint[] { 5 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 3 }, false);
        Console.WriteLine($"-2 - -5 = 3: {ok}");
    }
}

void TestBig()
{
    /*
    Тесты для чисел из нескольких цифр (несколько uint)
    Примеры с разными комбинациями
    */

    /*
    Большие числа с несколькими uint
    123456789012345 + 987654321098765 = 1111111110111110
    */
    {
        var a = new BetterBigInteger(new uint[] { 123456789, 1234567890 }, false); // упрощенное представление
        var b = new BetterBigInteger(new uint[] { 987654321, 987654321 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 1111111110, 2222222211 }, false);
        Console.WriteLine($"Многобайтовое + многобайтовое = {ok}");
    }

    /*
    Тест на перенос между разрядами
    4294967295 + 4294967295 = 8589934590 (2 uint)
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue }, false);
        var b = new BetterBigInteger(new uint[] { uint.MaxValue }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { uint.MaxValue - 1, 1 }, false);
        Console.WriteLine($"4294967295 + 4294967295 = 8589934590: {ok}");
    }

    /*
    Тест на перенос через несколько разрядов
    (2^64-1) + 1 = 2^64
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue, uint.MaxValue }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0, 0, 1 }, false);
        Console.WriteLine($"(2^64-1) + 1 = 2^64: {ok}");
    }

    /*
    Сложение положительного и отрицательного многобайтовых чисел
    1000000000 + (-500000000) = 500000000
    */
    {
        var a = new BetterBigInteger(new uint[] { 1000000000 }, false);
        var b = new BetterBigInteger(new uint[] { 500000000 }, true);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 500000000 }, false);
        Console.WriteLine($"1000000000 + -500000000 = 500000000: {ok}");
    }

    /*
    Вычитание многобайтовых чисел с заемом
    500000000 - 1000000000 = -500000000
    */
    {
        var a = new BetterBigInteger(new uint[] { 500000000 }, false);
        var b = new BetterBigInteger(new uint[] { 1000000000 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 500000000 }, true);
        Console.WriteLine($"500000000 - 1000000000 = -500000000: {ok}");
    }

    /*
    Вычитание с заемом через несколько разрядов
    (2^64-1) - 1 = 2^64-2
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue, uint.MaxValue }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { uint.MaxValue - 1, uint.MaxValue }, false);
        Console.WriteLine($"(2^64-1) - 1 = 2^64-2: {ok}");
    }

    /*
    Вычитание с заемом от нуля
    0 - 1 = -1
    */
    {
        var a = new BetterBigInteger(new uint[] { 0 }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 1 }, true);
        Console.WriteLine($"0 - 1 = -1: {ok}");
    }

    /*
    Сложение многобайтового числа с отрицательным многобайтовым, где результат положительный
    (2^64-1) + (-2^63) = 2^63-1
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue, uint.MaxValue }, false);
        var b = new BetterBigInteger(new uint[] { 0, 0x80000000 }, true); // 2^63
        var result = a + b;
        // Ожидаемый результат: 2^64-1 - 2^63 = 2^63-1
        bool ok = result == new BetterBigInteger(new uint[] { uint.MaxValue, 0x7FFFFFFF }, false);
        Console.WriteLine($"(2^64-1) + (-2^63) = 2^63-1: {ok}");
    }

    /*
    Вычитание отрицательного многобайтового числа
    100 - (-200) = 300
    */
    {
        var a = new BetterBigInteger(new uint[] { 100 }, false);
        var b = new BetterBigInteger(new uint[] { 200 }, true);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 300 }, false);
        Console.WriteLine($"100 - (-200) = 300: {ok}");
    }

    /*
    Сложение больших чисел с разной длиной массива
    (2^64-1) + 1000 = 2^64 + 999
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue, uint.MaxValue }, false);
        var b = new BetterBigInteger(new uint[] { 1000 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 999, 0, 1 }, false);
        Console.WriteLine($"(2^64-1) + 1000 = 2^64 + 999: {ok}");
    }

    /*
    Сложение двух многобайтовых чисел с разной длиной и переносом
    999999999 + 1 = 1000000000
    */
    {
        var a = new BetterBigInteger(new uint[] { 999999999 }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 1000000000 }, false);
        Console.WriteLine($"999999999 + 1 = 1000000000: {ok}");
    }

    /*
    Сложение с переносом в старший разряд
    4294967295 + 1 = 4294967296
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0, 1 }, false);
        Console.WriteLine($"4294967295 + 1 = 4294967296: {ok}");
    }

    /*
    Вычитание с заемом из старшего разряда
    4294967296 - 1 = 4294967295
    */
    {
        var a = new BetterBigInteger(new uint[] { 0, 1 }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { uint.MaxValue }, false);
        Console.WriteLine($"4294967296 - 1 = 4294967295: {ok}");
    }

    /*
    Сложение двух многобайтовых чисел с несколькими uint
    [1, 2, 3] + [4, 5, 6] = [5, 7, 9]
    */
    {
        var a = new BetterBigInteger(new uint[] { 1, 2, 3 }, false);
        var b = new BetterBigInteger(new uint[] { 4, 5, 6 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 5, 7, 9 }, false);
        Console.WriteLine($"[1,2,3] + [4,5,6] = [5,7,9]: {ok}");
    }

    /*
    Сложение с переносом внутри разрядов
    [uint.MaxValue, 5] + [1, 0] = [0, 6]
    */
    {
        var a = new BetterBigInteger(new uint[] { uint.MaxValue, 5 }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 0, 6 }, false);
        Console.WriteLine($"[MaxUint,5] + 1 = [0,6]: {ok}");
    }

    /*
    Вычитание с заемом внутри разрядов
    [0, 5] - [1, 0] = [uint.MaxValue, 4]
    */
    {
        var a = new BetterBigInteger(new uint[] { 0, 5 }, false);
        var b = new BetterBigInteger(new uint[] { 1 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { uint.MaxValue, 4 }, false);
        Console.WriteLine($"[0,5] - 1 = [MaxUint,4]: {ok}");
    }

    /*
    Отрицательные многобайтовые числа
    -([1,2,3]) + [4,5,6] = [3,3,3]
    */
    {
        var a = new BetterBigInteger(new uint[] { 1, 2, 3 }, true);
        var b = new BetterBigInteger(new uint[] { 4, 5, 6 }, false);
        var result = a + b;
        bool ok = result == new BetterBigInteger(new uint[] { 3, 3, 3 }, false);
        Console.WriteLine($"-([1,2,3]) + [4,5,6] = [3,3,3]: {ok}");
    }

    /*
    Вычитание многобайтовых отрицательных чисел
    -([1,2,3]) - ([4,5,6]) = -([5,7,9])
    */
    {
        var a = new BetterBigInteger(new uint[] { 1, 2, 3 }, true);
        var b = new BetterBigInteger(new uint[] { 4, 5, 6 }, false);
        var result = a - b;
        bool ok = result == new BetterBigInteger(new uint[] { 5, 7, 9 }, true);
        Console.WriteLine($"-([1,2,3]) - [4,5,6] = -([5,7,9]): {ok}");
    }
}

void TestDivide()
{
    var a = new BetterBigInteger("121", 10);
    var b = new BetterBigInteger("11", 10);
    a.TestPrint();
    Console.WriteLine();
    b.TestPrint();
    Console.WriteLine();
    var c = a / b;
    var m = a % b;
    Console.WriteLine(c.ToString());
    Console.WriteLine(m.ToString());
}

void TestToString()
{
    var a = new BigInteger([5, 0, 0, 0, 5]);
    var a2 = new BetterBigInteger([5, 5]);
    Console.WriteLine(a.ToString());
    Console.WriteLine(a2.ToString(10));
    var b = new BigInteger([5, 0, 0, 0, 2]);
    var c = a / b;
    Console.WriteLine(c.ToString());
    var div = new BetterBigInteger([0, 5, 5]) / new BetterBigInteger([5, 2]);
    // var mod = new BetterBigInteger([0, 5, 5]) % new BetterBigInteger([5, 2]);
    // var (div, m) = BetterBigInteger.divmodTest(new BetterBigInteger([0, 5]), new BetterBigInteger([5, 4]));
    div.TestPrint();
    Console.WriteLine();
    Console.WriteLine(div.ToString());
    // mod.TestPrint();
    // var a = new BetterBigInteger([0, 1, 2]);
    // Console.WriteLine(a.ToString(10));
}

uint[] bytes2uint(ReadOnlySpan<byte> bytes)
{
    int uint_len = bytes.Length / 4 + (bytes.Length % 4 != 0 ? 1 : 0);
    uint[] arr = new uint[uint_len];
    for (int i = 0; i < bytes.Length; ++i)
    {
        arr[i / 4] |= (uint)bytes[i] << (8 * (i % 4));
    }
    return arr;
}

byte randByte()
{
    Random random = new Random();
    return (byte)random.Next(256);
}

(BigInteger, BetterBigInteger) randBigInt(bool negative = false)
{
    int n = (int)randByte();
    byte[] bytes = new byte[n];
    for (int i = 0; i < n; ++i)
    {
        bytes[i] = randByte();
    }
    var a = negative ? - new BigInteger(bytes, true) : new BigInteger(bytes, true);
    var b = new BetterBigInteger(bytes2uint(bytes), negative);
    return (a, b);
}

void Test()
{
    var (a, c) = randBigInt();
    var (b, d) = randBigInt();
    // Console.WriteLine($"Norm: {a.ToString()} + {b.ToString()} = {(a + b).ToString()}");
    // Console.WriteLine($"Test: {c.ToString()} + {d.ToString()} = {(c + d).ToString()}");
    // Console.WriteLine($"Norm: {a.ToString()} - {b.ToString()} = {(a - b).ToString()}");
    // Console.WriteLine($"Test: {c.ToString()} - {d.ToString()} = {(c - d).ToString()}");
    var a_div_b = (a / b).ToString();
    var c_div_d = (c / d).ToString();
    Console.WriteLine($"Norm: {a.ToString()} / {b.ToString()} = {a_div_b}");
    Console.WriteLine($"Test: {c.ToString()} / {d.ToString()} = {c_div_d}");
    Console.WriteLine(a_div_b == c_div_d ? "ok" : "fail");
}

void TestConstructFromString()
{
    var a = new BetterBigInteger("123", 10);
    Console.WriteLine(a.ToString());
    var b = new BetterBigInteger("ABC", 36);
    Console.WriteLine(b.ToString());
    var c = new BetterBigInteger("-000123", 10);
    Console.WriteLine(c.ToString());
    var d = new BetterBigInteger("+123000", 10);
    Console.WriteLine(d.ToString());
}

void Debug()
{
    {
        var a = new BetterBigInteger([0, 0, 0, 1]);
        var b = new BetterBigInteger([0, 0, (uint)(0x100000000 / 2)]);
        var c = a / b;
        c.TestPrint();
        Console.WriteLine();
    }
    {
        var a = new BetterBigInteger("2174946248633714024476786406813542302739391337146381360206842453956702205614079631852686431529879074293274472844281941901500017597505088908651353794276959964534153782452356316056438318301786462315740308710019800411963723652424966841167446136670756051223269160299035933281418168251659341731390765465549964839446453222960568783550940666081566086091745326", 10);
        var b = new BetterBigInteger("199", 10);
        a.TestPrint();
        Console.WriteLine();
        b.TestPrint();
        Console.WriteLine();
        var c = a / b;
        Console.WriteLine(c.ToString());
        c.TestPrint();
        Console.WriteLine();
    }
}

bool TestRightShift(int shift, bool negative = false)
{
    var (a, b) = randBigInt(negative);
    var a_rshift = (a >> shift).ToString();
    var b_rshift = (b >> shift).ToString();
    Console.WriteLine($"Norm: {a.ToString()} >> {shift} = {a_rshift}");
    Console.WriteLine($"Test: {b.ToString()} >> {shift} = {b_rshift}");
    bool result = b_rshift == a_rshift;
    Console.WriteLine(result ? "ok" : "fail");
    return result;
}

bool TestLeftShift(int shift, bool negative = false)
{
    var (a, b) = randBigInt(negative);
    var a_lshift = (a << shift).ToString();
    var b_lshift = (b << shift).ToString();
    Console.WriteLine($"Norm: {a.ToString()} << {shift} = {a_lshift}");
    Console.WriteLine($"Test: {b.ToString()} << {shift} = {b_lshift}");
    bool result = b_lshift == a_lshift;
    Console.WriteLine(result ? "ok" : "fail");
    return result;
}

bool TestLeftShiftMany()
{
    bool result = true;
    result &= TestLeftShift(0);
    result &= TestLeftShift(1);
    result &= TestLeftShift(5);
    result &= TestLeftShift(30);
    result &= TestLeftShift(31);
    result &= TestLeftShift(32);
    result &= TestLeftShift(40);
    result &= TestLeftShift(63);
    result &= TestLeftShift(64);
    result &= TestLeftShift(67);

    result &= TestLeftShift(0, true);
    result &= TestLeftShift(1, true);
    result &= TestLeftShift(5, true);
    result &= TestLeftShift(30, true);
    result &= TestLeftShift(31, true);
    result &= TestLeftShift(32, true);
    result &= TestLeftShift(40, true);
    result &= TestLeftShift(63, true);
    result &= TestLeftShift(64, true);
    result &= TestLeftShift(67, true);
    Console.WriteLine(result ? "All left shift tests passed" : "Left shift tests did not pass");
    return result;
}

bool TestRightShiftMany()
{
    bool result = true;
    result &= TestRightShift(0);
    result &= TestRightShift(1);
    result &= TestRightShift(5);
    result &= TestRightShift(30);
    result &= TestRightShift(31);
    result &= TestRightShift(32);
    result &= TestRightShift(40);
    result &= TestRightShift(63);
    result &= TestRightShift(64);
    result &= TestRightShift(67);

    result &= TestRightShift(0, true);
    result &= TestRightShift(1, true);
    result &= TestRightShift(5, true);
    result &= TestRightShift(30, true);
    result &= TestRightShift(31, true);
    result &= TestRightShift(32, true);
    result &= TestRightShift(40, true);
    result &= TestRightShift(63, true);
    result &= TestRightShift(64, true);
    result &= TestRightShift(67, true);
    Console.WriteLine(result ? "All right shift tests passed" : "Right shifts tests did not pass");
    return result;
}

// TestSimple();
// TestBig();
// TestDivide();
// TestToString();
// Test();
// TestConstructFromString();
// Debug();
// TestLeftShiftMany();
// TestRightShiftMany();
// var a = new BetterBigInteger("1234567890", 10);
// var b = new BetterBigInteger("9192837465", 10);
// var c = new FftMultiplier().Multiply(a, b);
