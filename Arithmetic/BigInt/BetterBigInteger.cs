using System.Collections.Concurrent;
using System.Reflection.Metadata;
using Arithmetic.BigInt.Interfaces;
using Arithmetic.BigInt.MultiplyStrategy;

namespace Arithmetic.BigInt;

public sealed class BetterBigInteger : IBigInteger
{
    private const int UINT_LENGTH = 32;
    private const uint RIGHT_MASK = 0xFFFFFFFF;
    
    private int _signBit;
    
    private uint _smallValue; // Если число маленькое, храним его прямо в этом поле, а _data == null.
    private uint[]? _data;
    
    public bool IsNegative => _signBit == 1;
    
    /// От массива цифр (little endian)
    public BetterBigInteger(uint[] digits, bool isNegative = false)
    {
        _signBit = isNegative ? 1 : 0;
        if (digits.Length == 0)
        {
            _smallValue = 0;
            _data = null;
            return;
        }
        int i = digits.Length - 1;
        for (; i > 0 && digits[i] == 0; --i);
        if (i == 0)
        {
            _smallValue = digits[0];
            _data = null;
            return;
        }
        _data = new uint[i + 1];
        for (; i >= 0; --i)
        {
            _data[i] = digits[i];
        }
    }
    
    public BetterBigInteger(IEnumerable<uint> digits, bool isNegative = false)
        : this(digits.ToArray(), isNegative)
    {
    }
    
    public BetterBigInteger(string value, int radix)
        : this([0])
    {
        if (value.Length == 0)
        {
            return;
        }
        if (radix < 2 || radix > 36)
        {
            throw new ArgumentException("Radix should be in [2, 36]");
        }
        int len = (int)Math.Ceiling(value.Length * Math.Log(radix, 2) / UINT_LENGTH) + 10;
        _data = new uint[len];
        for (int i = 0; i < value.Length; ++i)
        {
            if (!char.IsLetterOrDigit(value[i]))
            {
                if (i == 0)
                {
                    continue;
                }
                throw new ArgumentException("Invalid value string");
            }
            int val = ('0' <= value[i] && value[i] <= '9') ? (value[i] - '0') : (char.ToUpper(value[i]) - 'A' + 10);
            if (val >= radix)
            {
                throw new ArgumentException("Invalid digit in value for got radix");
            }
            ulong carry = (ulong)val;
            for (int j = 0; j < len; ++j)
            {
                ulong prod = _data[j] * (ulong)radix + carry;
                carry = prod >> UINT_LENGTH;
                prod &= RIGHT_MASK;
                _data[j] = (uint)prod;
            }
        }
        _signBit = (value[0] == '-') ? 1 : 0;
        if (len == 1)
        {
            _smallValue = _data[0];
            _data = null;
        }
    }
        
    public ReadOnlySpan<uint> GetDigits()
    {
        return _data ?? [_smallValue];
    }
    
    public int CompareTo(IBigInteger? other)
    {
        bool IsRigorousNegative(ReadOnlySpan<uint> digits, bool is_neg)
        {
            bool all_zeroes = true;
            foreach (uint digit in digits)
            {
                all_zeroes &= digit == 0;
            }
            return is_neg && !all_zeroes;
        }

        if (other == null) { return 1; }
        var this_digits = GetDigits();
        bool this_neg = IsRigorousNegative(this_digits, IsNegative);
        var other_digits = other.GetDigits();
        bool other_neg = IsRigorousNegative(other_digits, other.IsNegative);
        int both_neg = (this_neg && other_neg) ? -1 : 1;

        int SimpleCompare(uint a, uint b)
        {
            if (a < b) { return -1 * both_neg; }
            if (a > b) { return 1 * both_neg; }
            return 0;
        }

        if (this_neg != other_neg)
        {
            return (this_neg && !other_neg) ? -1 : 1;
        }
        int i = this_digits.Length - 1;
        int j = other_digits.Length - 1;
        for (; this_digits[i] == 0 && i > 0; --i);
        for (; other_digits[j] == 0 && j > 0; --j) {};
        {
            int res = SimpleCompare((uint)i, (uint)j);
            if (res != 0) { return res; }
        }
        for (; i >= 0; --i, --j)
        {
            int res = SimpleCompare(this_digits[i], other_digits[i]);
            if (res != 0) { return res; }
        }
        return 0;
    }

    public bool Equals(IBigInteger? other)
    {
        if (other == null) { return false; }
        var this_digits = GetDigits();
        var other_digits = other.GetDigits();
        int i = this_digits.Length - 1;
        int j = other_digits.Length - 1;
        while (this_digits[i] == 0 && i > 0) { --i; }
        while (other_digits[j] == 0 && j > 0) { --j; }
        if (i == 0 && j == 0 && this_digits[i] == 0 && other_digits[i] == 0)
        {
            return true;
        }
        bool this_neg = IsNegative;
        bool other_neg = other.IsNegative;
        if (i != j)
        {
            return false;
        }
        for (; i >= 0 && this_digits[i] == other_digits[i]; --i);
        if (i == -1)
        {
            return this_neg == other_neg;
        }
        return false;
    }

    public override bool Equals(object? obj) => obj is IBigInteger other && Equals(other);

    public override int GetHashCode()
    {
        var digits = GetDigits();            
        int i = digits.Length - 1;
        for (; digits[i] == 0 && i > 0; --i);
        if (i == 0 && digits[i] == 0)
        {
            return 0;
        }
        int hash = IsNegative ? 1 : 0;
        for (int j = 0; j <= i; ++j)
        {
            hash = (hash * 577) ^ (int)digits[i];
        }
        return hash;
    }
    
    
    public static BetterBigInteger operator +(BetterBigInteger a, BetterBigInteger b)
    {
        if (a.IsNegative && !b.IsNegative)
        {
            return b - (-a);
        }
        if (!a.IsNegative && b.IsNegative)
        {
            return a - (-b);
        }
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();
        int length = Math.Max(a_digits.Length, b_digits.Length) + 1;
        uint[] _data = new uint[length];
        ulong carry = 0;
        for (int i = 0; i < length - 1; ++i)
        {
            uint a_digit = i < a_digits.Length ? a_digits[i] : 0;
            uint b_digit = i < b_digits.Length ? b_digits[i] : 0;
            ulong summ = (ulong)a_digit + b_digit + carry;
            carry = summ >> UINT_LENGTH;
            summ &= RIGHT_MASK;
            _data[i] = (uint)summ;
        }
        _data[length - 1] = (uint)carry;
        return new BetterBigInteger(_data, a.IsNegative);
    }

    public static BetterBigInteger operator -(BetterBigInteger a, BetterBigInteger b)
    {
        if (a.IsNegative && !b.IsNegative)
        {
            return -(-a + b);
        }
        if (!a.IsNegative && b.IsNegative)
        {
            return a + (-b);
        }
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();
        int length = Math.Max(a_digits.Length, b_digits.Length);
        uint[] _data = new uint[length];
        long borrow = 0;
        for (int i = 0; i < length; ++i)
        {
            long a_digit = i < a_digits.Length ? a_digits[i] : 0;
            long b_digit = i < b_digits.Length ? b_digits[i] : 0;
            long diff = a_digit - b_digit - borrow;
            if (diff < 0)
            {
                diff += 1L << UINT_LENGTH;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }
            _data[i] = (uint)diff;
        }
        if (borrow == 1)
        {
            uint carry = 1;
            for (int i = 0; i < length; ++i)
            {
                long summ = (long)(uint.MaxValue - _data[i]) + carry;
                carry = (uint)(summ >> UINT_LENGTH);
                summ &= RIGHT_MASK;
                _data[i] = (uint)summ;
            }
            return new BetterBigInteger(_data, !a.IsNegative);
        }
        return new BetterBigInteger(_data, a.IsNegative);
    }
    
    public static BetterBigInteger operator -(BetterBigInteger a)
    {
        return new BetterBigInteger(a.GetDigits().ToArray(), !a.IsNegative);
    }

    private static (BetterBigInteger, BetterBigInteger) divmod(BetterBigInteger a, BetterBigInteger b)
    {
        int compare_numbers(uint[] a, int a_start, int a_end, uint[] b, int b_start, int b_end)
        {
            int i = a_end;
            while (i > a_start && a[i] == 0) { --i; }
            int j = b_end;
            while (j > b_start && b[j] == 0) { --j; }
            if (i - a_start > j - b_start) return 1;
            if (i - a_start < j - b_start) return -1;
            while ((i > a_start) && (a[i] == b[j])) { --i; --j; }
            if (a[i] > b[j]) return 1;
            if (a[i] < b[j]) return -1;
            return 0;
        }

        var zero = new BetterBigInteger([0]);
        if (b == zero)
        {
            throw new DivideByZeroException("Division by zero in BetterBigInteger");
        }

        var a_digits = a.GetDigits().ToArray();
        var b_digits = b.GetDigits().ToArray();

        int a_len = a_digits.Length;
        while (a_digits[a_len - 1] == 0) { --a_len; }
        int b_len = b_digits.Length;
        while (b_digits[b_len - 1] == 0) { --b_len; }

        if (a_len < b_len)
        {
            return (zero, a);
        }

        int cmp = 0;
        for (int i = 1; i <= b_len; ++i)
        {
            uint a_digit = a_digits[a_len - i];
            uint b_digit = b_digits[b_len - i];
            if (a_digit > b_digit)
            {
                cmp = 1;
                break;
            }
            if (a_digit < b_digit)
            {
                cmp = -1;
                break;
            }
        }

        if (a_len == b_len)
        {
            if (cmp == 0)
            {
                return (new BetterBigInteger([1], a.IsNegative != b.IsNegative), zero);
            }
            if (cmp == -1)
            {
                return (zero, a);
            }
        }

        int c_len = a_len - b_len + (cmp >= 0 ? 1 : 0);
        uint[] c_digits = new uint[c_len];

        int a_end = a_len - 1;
        while (a_end > 0 && a_digits[a_end] == 0)
        {
            --a_end;
        }

        int a_start = a_end - b_len + 1;
        if (a_start > 0 && compare_numbers(a_digits, a_start, a_end, b_digits, 0, b_len - 1) == -1)
        {
            --a_start;
        }

        int c_ind = 0;
        while (a_start != 0 || compare_numbers(a_digits, a_start, a_end, b_digits, 0, b_len - 1) != -1)
        {
            ulong q_prob;
            uint first = a_digits[a_end];
            uint divisor = b_digits[b_len - 1];
            if (a_end - a_start + 1 > b_len)
            {
                uint second = a_digits[a_end - 1];
                q_prob = (((ulong)first << UINT_LENGTH) + second) / divisor;
            }
            else
            {
                q_prob = (ulong)first / divisor;                
            }
            if (q_prob >= 0x100000000)
            {
                q_prob = RIGHT_MASK;
            }
            int p_len = b_digits.Length + 1;
            uint[] prod_digits = new uint[p_len];
            int p_end;
            while (true)
            {
                ulong carry = 0;
                bool too_big = false;
                for (int j = 0; j < b_len; ++j)
                {
                    ulong prod = q_prob * b_digits[j] + carry;
                    carry = prod >> UINT_LENGTH;
                    prod &= RIGHT_MASK;
                    prod_digits[j] = (uint)prod;
                }
                prod_digits[b_len] = (uint)carry;
                p_end = p_len - 1;
                while (p_end > 0 && prod_digits[p_end] == 0) { --p_end; }
                if (compare_numbers(a_digits, a_start, a_end, prod_digits, 0, p_end) == -1)
                {
                    too_big = true;
                }
                if (!too_big)
                {
                    break;
                }
                q_prob -= 1;
                Array.Clear(prod_digits, 0, prod_digits.Length);
            }
            int borrow = 0;
            for (int j = a_start; j <= a_end; ++j)
            {
                long a_digit = a_digits[j];
                long p_digit = prod_digits[j - a_start];
                long diff = a_digit - p_digit - borrow;
                if (diff < 0)
                {
                    diff += 0x100000000;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }
                a_digits[j] = (uint)diff;
            }
            c_digits[c_ind] = (uint)q_prob;
            ++c_ind;
            if (a_start > 0) { --a_start; }
            if ((a_end > 0) && (a_digits[a_end] == 0)) { --a_end; }
        }
        for (int i = 0, j = c_ind - 1; i < j; ++i, --j)
        {
            uint tmp = c_digits[i];
            c_digits[i] = c_digits[j];
            c_digits[j] = tmp;
        }
        var quotient = new BetterBigInteger(c_digits, a.IsNegative != b.IsNegative);
        var remainder = new BetterBigInteger(a_digits, a.IsNegative);
        return (quotient, remainder);
    }

    public static BetterBigInteger operator /(BetterBigInteger a, BetterBigInteger b)
    {
        var (div, mod) = divmod(a, b);
        return div;
    }

    public static BetterBigInteger operator %(BetterBigInteger a, BetterBigInteger b)
    {
        var (div, mod) = divmod(a, b);
        return mod;
    }
    
    public static BetterBigInteger operator *(BetterBigInteger a, BetterBigInteger b)
    {
        var maxLength = Math.Max(a.GetDigits().Length, b.GetDigits().Length);
        if (maxLength < 100)
        {
            return new SimpleMultiplier().Multiply(a, b);
        }
        if (maxLength < 1000)
        {
            return new KaratsubaMultiplier().Multiply(a, b);
        }
        return new FftMultiplier().Multiply(a, b);
    }
    
    public static BetterBigInteger operator ~(BetterBigInteger a)
    {
        return -(a + new BetterBigInteger([1]));
    }

    private uint[] ToTwosComplement(int length)
    {
        var digits = GetDigits();
        if (length <= digits.Length)
        {
            throw new ArgumentException("For twos complement result length should be greater then initial length");
        }
        uint[] res = new uint[length];
        for (int i = 0; i < length; ++i)
        {
            res[i] = i < digits.Length ? digits[i] : 0;
        }
        if (IsNegative)
        {
            for (int i = 0; i < length; ++i)
            {
                res[i] = ~res[i];
            }
            for (int i = 0; i < length; ++i)
            {
                ++res[i];
                if (res[i] != 0)
                {
                    break;
                }
            }
        }
        return res;
    }

    private static BetterBigInteger FromTwosComplement(uint[] twos)
    {
        bool isNegative = (twos[^1] & (1 << (UINT_LENGTH - 1))) != 0;
        if (isNegative)
        {
            for (int i = 0; i < twos.Length; ++i)
            {
                twos[i] = ~twos[i];
            }
            for (int i = 0; i < twos.Length; ++i)
            {
                ++twos[i];
                if (twos[i] != 0)
                {
                    break;
                }
            }
        }
        return new BetterBigInteger(twos, isNegative);
    }

    public static BetterBigInteger operator &(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();

        int length = Math.Max(a_digits.Length, b_digits.Length) + 1;
        uint[] a_twos = a.ToTwosComplement(length);
        uint[] b_twos = b.ToTwosComplement(length);
        
        for (int i = 0; i < length; i++)
        {
            a_twos[i] &= b_twos[i];
        }

        return FromTwosComplement(a_twos);
    }

    public static BetterBigInteger operator |(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();

        int length = Math.Max(a_digits.Length, b_digits.Length) + 1;
        uint[] a_twos = a.ToTwosComplement(length);
        uint[] b_twos = b.ToTwosComplement(length);
        
        for (int i = 0; i < length; i++)
        {
            a_twos[i] |= b_twos[i];
        }

        return FromTwosComplement(a_twos);
    }

    public static BetterBigInteger operator ^(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();

        int length = Math.Max(a_digits.Length, b_digits.Length) + 1;
        uint[] a_twos = a.ToTwosComplement(length);
        uint[] b_twos = b.ToTwosComplement(length);
        
        for (int i = 0; i < length; i++)
        {
            a_twos[i] ^= b_twos[i];
        }

        return FromTwosComplement(a_twos);
    }

    public static BetterBigInteger operator <<(BetterBigInteger a, int shift)
    {
        if (shift == 0) return a;
        if (shift < 0) return a >> -shift;

        var a_digits = a.GetDigits().ToArray();
        int digit_shift = shift / UINT_LENGTH;
        int bit_shift = shift % UINT_LENGTH;
        int new_bit_length = UINT_LENGTH * (a_digits.Length + digit_shift) + bit_shift;
        int new_length = (new_bit_length + 31) / UINT_LENGTH;
        uint[] result = new uint[new_length];
        Array.Copy(a_digits, result, a_digits.Length);
        if (digit_shift > 0)
        {
            for (int i = result.Length - 1; i >= digit_shift; --i)
            {
                result[i] = result[i - digit_shift];
            }
            for (int i = digit_shift - 1; i >= 0; --i)
            {
                result[i] = 0;
            }
        }
        if (bit_shift > 0)
        {
            for (int i = result.Length - 1; i > 0; --i)
            {
                result[i] = (result[i] << bit_shift) | (result[i - 1] >> (UINT_LENGTH - bit_shift));
            }
            result[0] <<= bit_shift;
        }
        return new BetterBigInteger(result, a.IsNegative);
    }

    public static BetterBigInteger operator >>(BetterBigInteger a, int shift)
    {
        if (shift == 0) return a;
        if (shift < 0) return a << -shift;

        var a_digits = a.GetDigits();
        uint[] a_twos = a.ToTwosComplement(a_digits.Length + 1);
        int digit_shift = shift / UINT_LENGTH;
        int bit_shift = shift % UINT_LENGTH;
        if (digit_shift > 0)
        {
            for (int i = 0; i < a_twos.Length - digit_shift; ++i)
            {
                a_twos[i] = a_twos[i + digit_shift];
            }
            uint signFill = a.IsNegative ? uint.MaxValue : 0;
            for (int i = a_twos.Length - digit_shift; i < a_twos.Length; ++i)
            {
                a_twos[i] = signFill;
            }
        }
        if (bit_shift > 0)
        {
            for (int i = 0; i < a_twos.Length - digit_shift - 1; ++i)
            {
                a_twos[i] = (a_twos[i] >> bit_shift) | (a_twos[i + 1] << (UINT_LENGTH - bit_shift));
            }
            a_twos[a_twos.Length - digit_shift - 1] = (uint)((int)a_twos[a_twos.Length - 1] >> bit_shift);
        }
        return FromTwosComplement(a_twos);
    }
    
    public static bool operator ==(BetterBigInteger a, BetterBigInteger b) => Equals(a, b);
    public static bool operator !=(BetterBigInteger a, BetterBigInteger b) => !Equals(a, b);
    public static bool operator <(BetterBigInteger a, BetterBigInteger b) => a.CompareTo(b) < 0;
    public static bool operator >(BetterBigInteger a, BetterBigInteger b) => a.CompareTo(b) > 0;
    public static bool operator <=(BetterBigInteger a, BetterBigInteger b) => a.CompareTo(b) <= 0;
    public static bool operator >=(BetterBigInteger a, BetterBigInteger b) => a.CompareTo(b) >= 0;
    
    public override string ToString() => ToString(10);

    public string ToString(int radix)
    {
        if (radix < 2 || radix > 36)
        {
            throw new ArgumentException("Radix must be from 2 to 36");
        }
        if (this == new BetterBigInteger([0]))
        {
            return "0";
        }
        uint[] digits = GetDigits().ToArray();
        int n = digits.Length;
        while (n > 1 && digits[n - 1] == 0) { --n; }
        List<char> result = new List<char>();
        while (!(n == 1 && digits[0] == 0))
        {
            ulong remainder = 0;
            for (int i = n - 1; i >= 0; --i)
            {
                ulong current = (remainder << UINT_LENGTH) | digits[i];
                ulong q = current / (ulong)radix;
                digits[i] = (uint)q;
                remainder = current % (ulong)radix;
            }
            char digit = remainder < 10 ? (char)('0' + remainder) : (char)('A' + (remainder - 10));
            result.Add(digit);
            while (n > 1 && digits[n - 1] == 0) {
                --n;
            }
        }
        if (IsNegative)
        {
            result.Add('-');
        }
        result.Reverse();
        return new string(result.ToArray());
    }
    
    public void TestPrint()
    {
        var digits = GetDigits();
        if (IsNegative)
        {
            Console.Write("-");
        }
        for (int i = 0; i < digits.Length; ++i)
        {
            Console.Write($"{digits[i]}|");
        }
    }
}