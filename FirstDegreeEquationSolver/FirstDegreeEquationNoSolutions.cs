using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDegreeEquationSolver
{
    public sealed class FirstDegreeEquationNoSolutions : FirstDegreeEquationSolution
    {
        //finished, tested
        public override string ToString()
        {
            return "The equation has no solutions.";
        }
    }
}
