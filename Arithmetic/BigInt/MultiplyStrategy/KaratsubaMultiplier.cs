using System.ComponentModel;
using System.Net.Security;
using Arithmetic.BigInt.Interfaces;

namespace Arithmetic.BigInt.MultiplyStrategy;

internal class KaratsubaMultiplier : IMultiplier
{
    private const int UINT_LENGTH = 32;

    public BetterBigInteger Multiply(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();
        int a_len = a_digits.Length;
        int b_len = b_digits.Length;
        int len = Math.Max(a_len, b_len);
        if (len == 1)
        {
            ulong prod = (ulong)a_digits[0] * b_digits[0];
            uint[] c_digits = [(uint)prod, (uint)(prod >> UINT_LENGTH)];
            return new BetterBigInteger(c_digits, a.IsNegative != b.IsNegative);
        }
        // a1*10 + a0; b1*10 + b0; ans = a1b1*100 + (a1b0 + a0b1)*10 + a0b0; (a0 + a1)(b0 + b1) = (a1b0 + a0b1) - a1b1 - a0b0;
        int len_0 = (len + 1) / 2;
        uint[] a0_digits = new uint[len_0];
        for (int i = 0; i < len_0; ++i)
        {
            a0_digits[i] = i < a_len ? a_digits[i] : 0;
        }
        uint[] a1_digits = new uint[len - len_0];
        for (int i = 0; i < a1_digits.Length; ++i)
        {
            a1_digits[i] = len_0 + i < a_len ? a_digits[len_0 + i] : 0;
        }
        uint[] b0_digits = new uint[len_0];
        for (int i = 0; i < len_0; ++i)
        {
            b0_digits[i] = i < b_len ? b_digits[i] : 0;
        }
        uint[] b1_digits = new uint[len - len_0];
        for (int i = 0; i < b1_digits.Length; ++i)
        {
            b1_digits[i] = len_0 + i < b_len ? b_digits[len_0 + i] : 0;
        }
        var a0 = new BetterBigInteger(a0_digits, a.IsNegative);
        var a1 = new BetterBigInteger(a1_digits, a.IsNegative);
        var b0 = new BetterBigInteger(b0_digits, b.IsNegative);
        var b1 = new BetterBigInteger(b1_digits, b.IsNegative);
        var a0b0 = Multiply(a0, b0);
        var a1b1 = Multiply(a1, b1);
        var a1b1_digits = a1b1.GetDigits();
        uint[] a1b1mBase_digits = new uint[2 * len_0 + a1b1_digits.Length];
        for (int i = 0; i < a1b1_digits.Length; ++i)
        {
            a1b1mBase_digits[2 * len_0 + i] = a1b1_digits[i];
        }
        var a1b0Plusa0b1 = Multiply(a0 + a1, b0 + b1) - a0b0 - a1b1;
        var a1b0Plusa0b1_digits = a1b0Plusa0b1.GetDigits();
        uint[] a1b0Plusa0b1mBase_digits = new uint[len_0 + a1b0Plusa0b1_digits.Length];
        for (int i = 0; i < a1b0Plusa0b1_digits.Length; ++i)
        {
            a1b0Plusa0b1mBase_digits[len_0 + i] = a1b0Plusa0b1_digits[i];
        }
        var a1b1mBase = new BetterBigInteger(a1b1mBase_digits, a1b1.IsNegative);
        var a1b0Plusa0b1mBase = new BetterBigInteger(a1b0Plusa0b1mBase_digits, a1b0Plusa0b1.IsNegative);
        return a1b1mBase + a1b0Plusa0b1mBase + a0b0;
    }
}