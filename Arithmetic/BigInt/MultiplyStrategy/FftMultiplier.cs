using Arithmetic.BigInt.Interfaces;
using System;
using System.Numerics;
using System.Linq;

namespace Arithmetic.BigInt.MultiplyStrategy;

internal class FftMultiplier : IMultiplier
{
    private const int UINT_LENGTH = 32;
    private const int UINT_HALF_LENGTH = UINT_LENGTH / 2;
    private const uint RIGHT_HALF_MASK = 0xFFFF;
    private const uint LEFT_HALF_MASK = RIGHT_HALF_MASK << UINT_HALF_LENGTH;
    private static uint get_half(ReadOnlySpan<uint> number, int index)
    {
        int i = index / 2;
        if (i >= number.Length)
        {
            return 0;
        }
        uint digit = number[i];
        if (index % 2 == 0)
        {
            digit &= RIGHT_HALF_MASK;
        }
        else
        {
            digit >>= UINT_HALF_LENGTH;
        }
        return digit;
    }

    public BetterBigInteger Multiply(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();
        int a_half_len = a_digits.Length * 2;
        int b_half_len = b_digits.Length * 2;
        int n = 1;
        int result_half_len = a_half_len + b_half_len;
        while (n < result_half_len) { n <<= 1; }
        Complex[] fa = new Complex[n];
        Complex[] fb = new Complex[n];
        for (int i = 0; i < a_half_len; ++i)
        {
            fa[i] = new Complex(get_half(a_digits, i), 0);
        }
        for (int i = 0; i < b_half_len; ++i)
        {
            fb[i] = new Complex(get_half(b_digits, i), 0);
        }
        FFT(fa, false);
        FFT(fb, false);
        for (int i = 0; i < n; ++i)
        {
            fa[i] *= fb[i];
        }
        FFT(fa, true);
        uint[] result = new uint[(result_half_len + 1) / 2];
        ulong carry = 0;
        for (int i = 0; i < result_half_len; i += 2)
        {
            ulong d1 = (ulong)Math.Round(fa[i].Real);
            ulong d2 = i + 1 < result_half_len ? (ulong)Math.Round(fa[i + 1].Real) : 0;
            ulong digit = d1 + (d2 << UINT_HALF_LENGTH) + carry;
            result[i / 2] = (uint)digit;
            carry = (digit >> UINT_LENGTH) + ((d2 >> UINT_HALF_LENGTH) & ((ulong)RIGHT_HALF_MASK << UINT_LENGTH));
        }
        bool is_neg = ((a.IsNegative ? 1 : 0) + (b.IsNegative ? 1 : 0)) % 2 == 1;
        return new BetterBigInteger(result, is_neg);
    }
    private static void FFT(Complex[] a, bool inverse)
    {
        int n = a.Length;
        int reverse = 0;
        for (int i = 1; i < n; ++i)
        {
            int carry = n >> 1;
            while ((reverse & carry) != 0)
            {
                reverse ^= carry;
                carry >>= 1;
            }
            reverse ^= carry;
            if (i < reverse)
            {
                var temp = a[i];
                a[i] = a[reverse];
                a[reverse] = temp;
            }
        }
        
        for (int len = 2; len <= n; len <<= 1)
        {
            double angle = 2 * Math.PI / len * (inverse ? -1 : 1);
            Complex wlen = new Complex(Math.Cos(angle), Math.Sin(angle));
            
            for (int i = 0; i < n; i += len)
            {
                Complex w = 1;
                for (int j = 0; j < len / 2; ++j)
                {
                    Complex u = a[i + j];
                    Complex v = a[i + j + len / 2] * w;
                    
                    a[i + j] = u + v;
                    a[i + j + len / 2] = u - v;
                    
                    w *= wlen;
                }
            }
        }
        if (inverse)
        {
            for (int i = 0; i < n; ++i)
            {
                a[i] /= n;
            }
        }
    }
}