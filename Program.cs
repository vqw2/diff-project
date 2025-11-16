using System;
using NCalc;

namespace NewtonRaphsonMinimal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter function f(x): ");
            string functionText = Console.ReadLine();   

            Console.Write("Enter initial guess X0: ");
            double x0 = double.Parse(Console.ReadLine());

            NewtonRaphson(functionText, x0);
        }

        // ===== Newton–Raphson Method =====
        static void NewtonRaphson(string functionText, double x0)
        {
            int maxIter = 20;
            double tol = 1e-5;

            double x = x0;

            Console.WriteLine();
            Console.WriteLine("n\t\tx");
            Console.WriteLine("-------------------");

            for (int n = 1; n <= maxIter; n++)
            {
                double fx = F(functionText, x);
                double dfx = D(functionText, x);

                Console.WriteLine($"{n}\t\t{x:F6}");

                if (Math.Abs(dfx) < 1e-12)
                    break;

                double xNew = x - fx / dfx;
                if (Math.Abs(xNew - x) < tol)
                {
                    x = xNew;
                    break;
                }

                x = xNew;
            }

            Console.WriteLine();
            Console.WriteLine($"The approximate root is x = {x:F5}.");
        }

        static double F(string functionText, double x)
        {
            var expr = new Expression(functionText);
            expr.Parameters["x"] = x;
            object result = expr.Evaluate();
            return Convert.ToDouble(result);
        }

        static double D(string functionText, double x)
        {
            double h = 1e-6;
            double fPlus = F(functionText, x + h);
            double fMinus = F(functionText, x - h);
            return (fPlus - fMinus) / (2 * h);
        }
    }
}