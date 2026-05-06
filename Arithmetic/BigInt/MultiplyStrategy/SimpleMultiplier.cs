using System.Reflection.Metadata.Ecma335;
using Arithmetic.BigInt.Interfaces;

namespace Arithmetic.BigInt.MultiplyStrategy;

internal class SimpleMultiplier : IMultiplier
{
    private const int UINT_LENGTH = 32;
    private const ulong RIGHT_MASK = uint.MaxValue;

    public BetterBigInteger Multiply(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();
        int a_len = a_digits.Length;
        int b_len = b_digits.Length;
        int c_len = a_len + b_len;
        uint[] c_digits = new uint[c_len];
        for (int i = 0; i < b_len; ++i)
        {
            ulong scalar = b_digits[i];
            ulong prod_carry = 0;
            ulong summ_carry = 0;
            ulong summ;
            for (int j = 0; j < a_len; ++j)
            {
                ulong digit = a_digits[j];
                ulong prod = digit * scalar + prod_carry;
                prod_carry = prod >> UINT_LENGTH;
                prod &= RIGHT_MASK;
                summ = prod + c_digits[i + j] + summ_carry;
                summ_carry = summ >> UINT_LENGTH;
                summ &= RIGHT_MASK;
                c_digits[i + j] = (uint)summ;
            }
            summ = prod_carry + c_digits[i + a_len] + summ_carry;
            summ &= RIGHT_MASK;
            c_digits[i + a_len] = (uint)summ;
        }
        return new BetterBigInteger(c_digits, a.IsNegative != b.IsNegative);
    }
}