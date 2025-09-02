using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FirstDegreeEquationSolver
{
    public readonly struct Fraction: IEquatable<Fraction>,IComparable<Fraction>
    {
        private readonly BigInteger _numerator;
        private readonly BigInteger _denominator;

        //finished, tested
        public BigInteger Numerator
        {
            get
            {
                return _numerator;
            }
            private init
            {
                _numerator = value;
            }
        }

        //finished, tested
        public BigInteger Denominator
        {
            get
            {
                return _denominator;
            }
            private init
            {
                if (value == 0) throw new ArgumentException();
                _denominator = value;
            }
        }

        //finished, tested
        public Fraction()
        {
            Numerator = 0;
            Denominator = 1;
        }

        //finished, tested
        public Fraction(BigInteger numerator, BigInteger denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public static void Test()
        {

        }

        //finished, tested
        public static Fraction FromFloatingPoint(object floatingPoint)
        {
            if (!(floatingPoint is decimal || floatingPoint is double || floatingPoint is float || floatingPoint is Half)) throw new ArgumentException();
            string str = floatingPoint.ToString();
            string decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            int decimalSeparatorIndex = str.IndexOf(decimalSeparator[0]);
            if (decimalSeparatorIndex == -1)
            {
                BigInteger big = (BigInteger)floatingPoint;
                return new Fraction(big, 1);
            }
            else
            {
                int afterSeparator = Utilities.IntegersBetween(decimalSeparatorIndex + 1, str.Length - 1);
                BigInteger denominator = (BigInteger)Math.Pow(10, afterSeparator);
                string numeratorStr = str.Replace(decimalSeparator, "");
                BigInteger numerator = BigInteger.Parse(numeratorStr);
                Fraction result = new Fraction(numerator, denominator);
                return result.Simplify();
            }
        }

        //finished, tested
        public static Fraction FromHalf(Half h)
        {
            return FromFloatingPoint(h);
        }

        //finished, tested
        public static Fraction FromFloat(float f)
        {
            return FromFloatingPoint(f);
        }

        //finished, tested
        public static Fraction FromDouble(double d)
        {
            return FromFloatingPoint(d);
        }

        //finished, tested
        public static Fraction FromDecimal(decimal d)
        {
            return FromFloatingPoint(d);
        }

        //finished, tested
        public bool Equals(Fraction other)
        {
            return Numerator * other.Denominator == Denominator * other.Numerator;
        }

        //finished, tested
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is Fraction other)
            {
                return Equals(other);
            }
            else
            {
                return false;
            }
        }

        //finished, tested
        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        //finished, tested
        public int CompareTo(Fraction other)
        {
            BigInteger value = (Numerator * other.Denominator - Denominator * other.Numerator) * Denominator * other.Denominator;
            if (value < 0)
            {
                return -1;
            }
            else if (value == 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        //finished, tested
        public Fraction Simplify()
        {
            Fraction simplifySigns = SimplifySigns();
            if (simplifySigns.Denominator == 1) return simplifySigns;
            BigInteger gcd = BigInteger.GreatestCommonDivisor(simplifySigns.Numerator, simplifySigns.Denominator);
            BigInteger newNumerator = simplifySigns.Numerator / gcd;
            BigInteger newDenominator = simplifySigns.Denominator / gcd;
            return new Fraction(newNumerator, newDenominator);
        }

        //finished, tested
        public override string ToString()
        {
            if (Numerator == 0) return "0";
            if (Denominator == 1) return Numerator.ToString();
            string strNumerator = Numerator.ToString();
            if (Numerator<0)
            {
                strNumerator = Utilities.EncloseStringWithParentheses(strNumerator);
            }
            string strDenominator = Denominator.ToString();
            if (Denominator<0)
            {
                strDenominator= Utilities.EncloseStringWithParentheses(strDenominator);
            }
            return $"{strNumerator}/{strDenominator}";
        }

        //finished, tested
        private Fraction SimplifySigns()
        {
            if (Numerator == 0)
            {
                return new Fraction(0, BigInteger.Abs(Denominator));
            }
            if (Numerator > 0 && Denominator > 0)
            {
                return this;
            }
            else if (Numerator < 0 && Denominator < 0)
            {
                return new Fraction(-Numerator, -Denominator);
            }
            else if (Numerator > 0 && Denominator < 0)
            {
                return new Fraction(-Numerator, -Denominator);
            }
            else
            {
                return this;
            }
        }

        //finished, tested
        public static Fraction operator +(Fraction fraction)
        {
            return fraction;
        }

        //finished, tested
        public static Fraction operator -(Fraction fraction)
        {
            return new Fraction(-fraction.Numerator, fraction.Denominator);
        }

        //finished, tested
        public static Fraction operator +(Fraction left, Fraction right)
        {
            Fraction leftSimplified = left.Simplify();
            Fraction rightSimplified = right.Simplify();
            Fraction result = new Fraction(0, 1);
            if (leftSimplified.Denominator == rightSimplified.Denominator)
            {
                result = new Fraction(leftSimplified.Numerator + rightSimplified.Numerator, leftSimplified.Denominator);
                return result.Simplify();
            }
            BigInteger n1 = leftSimplified.Numerator;
            BigInteger d1 = leftSimplified.Denominator;
            BigInteger n2 = rightSimplified.Numerator;
            BigInteger d2 = rightSimplified.Denominator;
            BigInteger newNumerator = n1 * d2 + n2 * d1;
            BigInteger newDenominator = d1 * d2;
            result = new Fraction(newNumerator, newDenominator);
            return result.Simplify();
        }

        //finished, tested
        public static Fraction operator -(Fraction left, Fraction right)
        {
            return left + (-right);
        }

        //finished, tested
        public static Fraction operator *(Fraction left, Fraction right)
        {
            Fraction leftSimplified = left.Simplify();
            Fraction rightSimplified = right.Simplify();
            Fraction result = new Fraction(leftSimplified.Numerator * rightSimplified.Numerator, leftSimplified.Denominator * rightSimplified.Denominator);
            return result.Simplify();
        }

        //finished, tested
        public static Fraction operator /(Fraction left, Fraction right)
        {
            if (right.Numerator == 0) throw new ArgumentException();
            Fraction leftSimplified = left.Simplify();
            Fraction rightSimplified = right.Simplify();
            BigInteger newNumerator = left.Numerator * right.Denominator;
            BigInteger newDenominator = left.Denominator * right.Numerator;
            Fraction result = new Fraction(newNumerator, newDenominator);
            return result.Simplify();
        }

        //finished, tested
        public static implicit operator Fraction(int i)
        {
            return new Fraction(i, 1);
        }

        //finished, tested
        public static implicit operator Fraction(uint i)
        {
            return new Fraction(i, 1);
        }

        //finished, tested
        public static implicit operator Fraction(long l)
        {
            return new Fraction(l, 1);
        }

        //finished, tested
        public static implicit operator Fraction(ulong ul)
        {
            return new Fraction(ul, 1);
        }

        //finished, tested
        public static implicit operator Fraction(Int128 i)
        {
            return new Fraction(i, 1);
        }

        //finished, tested
        public static implicit operator Fraction(UInt128 ui)
        {
            return new Fraction(ui, 1);
        }

        //finished, tested
        public static implicit operator Fraction(BigInteger i)
        {
            return new Fraction(i, 1);
        }

        //finished, tested
        public static explicit operator byte(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (byte)division;
        }

        //finished, tested
        public static explicit operator sbyte(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (sbyte)division;
        }

        //finished, tested
        public static explicit operator short(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (short)division;
        }

        //finished, tested
        public static explicit operator ushort(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (ushort)division;
        }

        //finished, tested
        public static explicit operator int(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (int)division;
        }

        //finished, tested
        public static explicit operator uint(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (uint)division;
        }

        //finished, tested
        public static explicit operator long(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (long)division;
        }

        //finished, tested
        public static explicit operator ulong(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (ulong)division;
        }

        //finished, tested
        public static explicit operator Int128(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (Int128)division;
        }

        //finished, tested
        public static explicit operator UInt128(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return (UInt128)division;
        }

        //finished, tested
        public static explicit operator BigInteger(Fraction fraction)
        {
            BigInteger division = fraction.Numerator / fraction.Denominator;
            return division;
        }

        //finished, tested
        public static explicit operator Half(Fraction fraction)
        {
            Half division = (Half)fraction.Numerator / (Half)fraction.Denominator;
            return division;
        }

        //finished, tested
        public static explicit operator float(Fraction fraction)
        {
            float division = (float)fraction.Numerator / (float)fraction.Denominator;
            return division;
        }

        //finished, tested
        public static explicit operator double(Fraction fraction)
        {
            double division = (double)fraction.Numerator / (double)fraction.Denominator;
            return division;
        }

        //finished, tested
        public static explicit operator decimal(Fraction fraction)
        {
            decimal division = (decimal)fraction.Numerator / (decimal)fraction.Denominator;
            return division;
        }

        //finished, tested
        public static bool operator ==(Fraction left, Fraction right)
        {
            return left.Equals(right);
        }

        //finished, tested
        public static bool operator !=(Fraction left, Fraction right)
        {
            return !(left == right);
        }

        //finished, tested
        public static bool operator <(Fraction left, Fraction right)
        {
            return left.CompareTo(right) < 0;
        }

        //finished, tested
        public static bool operator >(Fraction left, Fraction right)
        {
            return left.CompareTo(right) > 0;
        }

        //finished, tested
        public static bool operator <=(Fraction left, Fraction right)
        {
            return !(left > right);
        }

        //finished, tested
        public static bool operator >=(Fraction left,Fraction right)
        {
            return !(left < right);
        }

    }
}
