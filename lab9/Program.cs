using System;

public class NumericalMethods
{
    // Наша функція f(x) = 0
    // f(x) = sqrt(x + 1) - sqrt(x) - 0.5
    public static double F(double x)
    {
        return Math.Sqrt(x + 1) - Math.Sqrt(x) - 0.5;
    }

    // Ітераційна функція x = phi(x)
    // phi(x) = (sqrt(x + 1) - 0.5)^2
    public static double Phi(double x)
    {
        return Math.Pow(Math.Sqrt(x + 1) - 0.5, 2);
    }

    // Похідна ітераційної функції phi'(x)
    // phi'(x) = 1 - 0.5 / sqrt(x + 1)
    public static double PhiPrime(double x)
    {
        return 1 - (0.5 / Math.Sqrt(x + 1));
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Частина 1: Метод бісекції ---");
        double rootFromBisection = BisectionMethod(0.2, 1.0, 0.01);

        Console.WriteLine($"\nКорінь, знайдений методом бісекції: {rootFromBisection:F5}");

        Console.WriteLine("\n--- Частина 2: Метод простої ітерації ---");
        // Округлимо результат бісекції до 2-х знаків, як ми робили в Excel
        double initialGuess = Math.Round(rootFromBisection, 2);
        Console.WriteLine($"Використовуємо початкове наближення x0 = {initialGuess}");

        IterationMethod(initialGuess, 0.0001);
    }

    /// <summary>
    /// Частина 1: Метод бісекції (ділення навпіл)
    /// </summary>
    public static double BisectionMethod(double a, double b, double epsilon)
    {
        Console.WriteLine("n |     a     |     b     |    x_n    |   f(x_n)  |");
        Console.WriteLine("--|-----------|-----------|-----------|-----------|");

        int n = 0;
        double fA = F(a);

        while ((b - a) > epsilon)
        {
            double xn = (a + b) / 2;
            double fXn = F(xn);

            Console.WriteLine($"{n,-2} | {a,9:F5} | {b,9:F5} | {xn,9:F5} | {fXn,9:F5} |");

            if (fXn == 0)
            {
                return xn; // Знайшли точний корінь
            }
            else if (fA * fXn < 0) // Корінь у лівій половині
            {
                b = xn;
            }
            else // Корінь у правій половині
            {
                a = xn;
                fA = fXn;
            }
            n++;
        }

        // Повертаємо середину останнього відрізка
        double finalRoot = (a + b) / 2;
        Console.WriteLine($"{n,-2} | {a,9:F5} | {b,9:F5} | {finalRoot,9:F5} | {F(finalRoot),9:F5} |");
        return finalRoot;
    }

    /// <summary>
    /// Частина 2: Метод простої ітерації
    /// </summary>
    public static void IterationMethod(double x0, double epsilon)
    {
        // 1. Обґрунтування збіжності
        double q = Math.Abs(PhiPrime(x0));
        Console.WriteLine($"\n1. Обґрунтування збіжності:");
        Console.WriteLine($"|phi'(x0)| = |phi'({x0})| = {q:F5}");

        if (q >= 1)
        {
            Console.WriteLine("Метод не збігається (q >= 1).");
            return;
        }
        Console.WriteLine($"Оскільки q < 1, метод збігається.");

        // 2. Оцінка кількості ітерацій (апостеріорна)
        // N >= ln(epsilon * (1-q) / |x1 - x0|) / ln(q)
        double x1 = Phi(x0);
        double errorEstimateN = Math.Log(epsilon * (1 - q) / Math.Abs(x1 - x0)) / Math.Log(q);
        Console.WriteLine($"\n2. Теоретична оцінка кількості ітерацій:");
        Console.WriteLine($"x1 = phi(x0) = {x1:F5}");
        Console.WriteLine($"N >= {errorEstimateN:F2} (приблизно {Math.Ceiling(errorEstimateN)} ітерацій)");


        // 3. Виконання ітерацій
        Console.WriteLine("\n3. Виконання ітерацій:");
        Console.WriteLine("n |     x_n     |   x_n+1   | |x_n+1 - x_n|");
        Console.WriteLine("--|-------------|-----------|--------------|");

        int n = 0;
        double x_prev = x0;
        double x_next;
        double error;

        do
        {
            x_next = Phi(x_prev);
            error = Math.Abs(x_next - x_prev);

            Console.WriteLine($"{n,-2} | {x_prev,11:F7} | {x_next,9:F7} | {error,12:E2} |");

            x_prev = x_next;
            n++;

            // Захист від нескінченного циклу, якщо щось пішло не так
            if (n > 1000)
            {
                Console.WriteLine("Перевищено максимальну кількість ітерацій.");
                break;
            }

        } while (error > epsilon);

        Console.WriteLine($"\nКорінь, знайдений методом ітерацій: {x_next:F7}");
    }
}