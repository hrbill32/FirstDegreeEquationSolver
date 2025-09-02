using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDegreeEquationSolver
{
    public sealed class FirstDegreeEquationOneSolution : FirstDegreeEquationSolution
    {
        private readonly Fraction _solution;

        //finished, tested
        public Fraction Solution
        {
            get
            {
                return _solution;
            }
            private init
            {
                _solution = value;
            }
        }

        //finished, tested
        public FirstDegreeEquationOneSolution(Fraction solution)
        {
            Solution = solution;
        }

        //finished, tested
        public override string ToString()
        {
            return $"Solution: {Solution}";
        }
    }
}
