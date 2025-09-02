using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDegreeEquationSolver
{
    public sealed class FirstDegreeEquation
    {
        private readonly Fraction _a;
        private readonly Fraction _b;

        //finished, tested
        public Fraction A
        {
            get
            {
                return _a;
            }
            private init
            {
                _a = value;
            }
        }

        //finished, tested
        public Fraction B
        {
            get
            {
                return _b;
            }
            private init
            {
                _b = value;
            }
        }

        //finished, tested
        public FirstDegreeEquation(Fraction a, Fraction b)
        {
            A = a;
            B = b;
        }

        //finished, tested
        public FirstDegreeEquationSolution Solve()
        {
            if (A != 0)
            {
                Fraction solution = (-B) / A;
                return new FirstDegreeEquationOneSolution(solution);
            }
            else
            {
                if (B == 0)
                {
                    return new FirstDegreeEquationAllSolutions();
                }
                else
                {
                    return new FirstDegreeEquationNoSolutions();
                }
            }
        }
    }
}
