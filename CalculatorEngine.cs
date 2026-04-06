// CalculatorEngine.cs – Pure calculation logic (no UI dependencies)
// This class is intentionally stateless so it can be tested independently.

namespace Calculator
{
    /// <summary>
    /// Performs arithmetic operations. Completely decoupled from the UI layer.
    /// </summary>
    internal static class CalculatorEngine
    {
        /// <summary>
        /// Calculates the result of applying <paramref name="op"/> to two operands.
        /// </summary>
        /// <param name="a">Left operand (first number entered).</param>
        /// <param name="b">Right operand (second number entered).</param>
        /// <param name="op">Operator string: "+", "-", "*", or "/".</param>
        /// <returns>The arithmetic result as a double.</returns>
        /// <exception cref="DivideByZeroException">Thrown when dividing by zero.</exception>
        /// <exception cref="ArgumentException">Thrown for an unsupported operator.</exception>
        public static double Calculate(double a, double b, string op)
        {
            return op switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => b == 0
                        ? throw new DivideByZeroException("Cannot divide by zero.")
                        : a / b,
                _ => throw new ArgumentException($"Unsupported operator: {op}")
            };
        }
    }
}
