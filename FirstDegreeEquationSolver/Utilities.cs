namespace FirstDegreeEquationSolver
{
    public static class Utilities
    {
        //finished, tested
        public static string EncloseStringWithParentheses(string input)
        {
            if (input == null) throw new ArgumentNullException();
            return "(" + input + ")";
        }

        //finished, tested
        public static int IntegersBetween(int first, int second)
        {
            return Math.Abs(first - second) + 1;
        }
    }
}
