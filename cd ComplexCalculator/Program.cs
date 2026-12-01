using System;
using System.Collections.Generic;
using System.Globalization;

namespace ComplexCalculator
{
    // ===== Блок 1. Класс и структура данных (задачи 1-6) =====
    class ComplexNumber
    {
        private const double Epsilon = 1e-9;

        private double real;        // задача 2
        private double imaginary;   // задача 3

        // задача 4
        public ComplexNumber(double real, double imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }

        // задача 5
        public double Real
        {
            get { return real; }
            set { real = value; }
        }

        public double Imaginary
        {
            get { return imaginary; }
            set { imaginary = value; }
        }

        // задача 6
        public void Display()
        {
            Console.WriteLine(this);
        }

        // ===== Блок 2. Арифметика (задачи 7-12) =====
        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            return new ComplexNumber(
                Real * other.Real - Imaginary * other.Imaginary,
                Real * other.Imaginary + Imaginary * other.Real);
        }

        public ComplexNumber Divide(ComplexNumber other)
        {
            double denominator = other.Real * other.Real + other.Imaginary * other.Imaginary;

            // задача 11: проверка деления на комплексный ноль
            if (denominator == 0)
                throw new DivideByZeroException("Деление на комплексный ноль невозможно!");

            return new ComplexNumber(
                (Real * other.Real + Imaginary * other.Imaginary) / denominator,
                (Imaginary * other.Real - Real * other.Imaginary) / denominator);
        }

        // задача 12: противоположное число -z
        public ComplexNumber Negate()
        {
            return new ComplexNumber(-Real, -Imaginary);
        }

        // ===== Блок 3. Дополнительные операции (задачи 13-18) =====
        public double GetModule()
        {
            return Math.Sqrt(Real * Real + Imaginary * Imaginary);
        }

        // задача 14: аргумент в радианах, диапазон (-π; π]
        public double GetArgument()
        {
            if (Real == 0 && Imaginary == 0)
                throw new InvalidOperationException("Аргумент комплексного нуля не определён!");
            return Math.Atan2(Imaginary, Real);
        }

        public ComplexNumber GetConjugate()
        {
            return new ComplexNumber(Real, -Imaginary);
        }

        // задача 16
        public ComplexNumber Square()
        {
            return Multiply(this);
        }

        // задача 17: целая степень (в том числе отрицательная и нулевая)
        public ComplexNumber Power(int n)
        {
            if (n == 0)
            {
                if (Real == 0 && Imaginary == 0)
                    throw new InvalidOperationException("Выражение 0^0 не определено!");
                return new ComplexNumber(1, 0);
            }

            int exponent = Math.Abs(n);
            ComplexNumber result = new ComplexNumber(1, 0);
            ComplexNumber baseValue = this;

            // быстрое возведение в степень
            while (exponent > 0)
            {
                if ((exponent & 1) == 1)
                    result = result.Multiply(baseValue);
                baseValue = baseValue.Multiply(baseValue);
                exponent >>= 1;
            }

            if (n < 0)
                return new ComplexNumber(1, 0).Divide(result);

            return result;
        }

        // задача 18: сравнение с допуском для double
        public bool IsEqual(ComplexNumber other)
        {
            if (ReferenceEquals(other, null)) return false;
            return Math.Abs(Real - other.Real) < Epsilon &&
                   Math.Abs(Imaginary - other.Imaginary) < Epsilon;
        }

        // ===== Блок 4. Перегрузка операторов (задачи 19-24) =====
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return a.Add(b);
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return a.Subtract(b);
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return a.Multiply(b);
        }

        public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)
        {
            return a.Divide(b);
        }

        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            if (ReferenceEquals(a, null)) return ReferenceEquals(b, null);
            return a.IsEqual(b);
        }

        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return !(a == b);
        }

        // Обязательные переопределения при перегрузке == и !=
        public override bool Equals(object obj)
        {
            return obj is ComplexNumber other && IsEqual(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Math.Round(Real, 6), Math.Round(Imaginary, 6));
        }

        public override string ToString()
        {
            double re = Real == 0 ? 0 : Real;           // убираем "-0"
            double im = Imaginary == 0 ? 0 : Imaginary;
            string sign = im >= 0 ? "+" : "-";

            return string.Format(CultureInfo.InvariantCulture,
                "{0:0.####} {1} {2:0.####}i", re, sign, Math.Abs(im));
        }
    }

    class Program
    {
        // задача 29: история операций
        static readonly List<string> history = new List<string>();

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool repeat;
            do
            {
                PrintHeader();
                PrintMenu();

                int choice = ReadInt("Ваш выбор: ", 0, 12);

                if (choice == 0)
                    break;

                if (choice == 12)
                {
                    ShowHistory();
                }
                else
                {
                    try
                    {
                        ExecuteOperation(choice);
                    }
                    catch (DivideByZeroException ex)
                    {
                        PrintError(ex.Message);
                    }
                    catch (InvalidOperationException ex)
                    {
                        PrintError(ex.Message);
                    }
                    catch (OverflowException)
                    {
                        PrintError("Результат слишком велик для вычисления!");
                    }
                }

                repeat = AskYesNo("\nВыполнить ещё одно вычисление? (д/н): ");   // задача 28
            }
            while (repeat);

            Console.WriteLine("\nПрограмма завершена. До свидания!");
        }

        static void PrintHeader()
        {
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("     КОМПЛЕКСНЫЙ КАЛЬКУЛЯТОР");
            Console.WriteLine("================================");
        }

        // задача 27
        static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("ВЫБЕРИТЕ ОПЕРАЦИЮ:");
            Console.WriteLine();
            Console.WriteLine(" 1. Сложение");
            Console.WriteLine(" 2. Вычитание");
            Console.WriteLine(" 3. Умножение");
            Console.WriteLine(" 4. Деление");
            Console.WriteLine(" 5. Модуль");
            Console.WriteLine(" 6. Сопряженное число");
            Console.WriteLine(" 7. Аргумент");
            Console.WriteLine(" 8. Квадрат");
            Console.WriteLine(" 9. Степень");
            Console.WriteLine("10. Противоположное число");
            Console.WriteLine("11. Проверка равенства");
            Console.WriteLine("12. История операций");
            Console.WriteLine(" 0. Выход");
            Console.WriteLine();
        }

        static void ExecuteOperation(int choice)
        {
            bool isBinary = choice >= 1 && choice <= 4 || choice == 11;

            Console.WriteLine("\nПервое число:");
            ComplexNumber z1 = ReadComplex();

            ComplexNumber z2 = null;
            if (isBinary)
            {
                Console.WriteLine("\nВторое число:");
                z2 = ReadComplex();
            }

            Console.WriteLine();
            string record;

            switch (choice)
            {
                case 1:
                    record = $"({z1}) + ({z2}) = {z1 + z2}";
                    break;
                case 2:
                    record = $"({z1}) - ({z2}) = {z1 - z2}";
                    break;
                case 3:
                    record = $"({z1}) * ({z2}) = {z1 * z2}";
                    break;
                case 4:
                    record = $"({z1}) / ({z2}) = {z1 / z2}";
                    break;
                case 5:
                    record = $"|{z1}| = {Fmt(z1.GetModule())}";
                    break;
                case 6:
                    record = $"conj({z1}) = {z1.GetConjugate()}";
                    break;
                case 7:
                    double arg = z1.GetArgument();
                    double deg = arg * 180.0 / Math.PI;
                    record = $"arg({z1}) = {Fmt(arg)} рад ({Fmt(deg)}°)";
                    break;
                case 8:
                    record = $"({z1})^2 = {z1.Square()}";
                    break;
                case 9:
                    int n = ReadInt("Введите целую степень n: ", -100, 100);
                    record = $"({z1})^{n} = {z1.Power(n)}";
                    break;
                case 10:
                    record = $"-({z1}) = {z1.Negate()}";
                    break;
                case 11:
                    string eq = z1 == z2 ? "числа равны (==)" : "числа не равны (!=)";
                    record = $"({z1}) и ({z2}): {eq}";
                    break;
                default:
                    return;
            }

            Console.WriteLine("Результат:");
            Console.WriteLine(record);
            history.Add(record);
        }

        static void ShowHistory()
        {
            Console.WriteLine("\n===== ИСТОРИЯ ОПЕРАЦИЙ =====");
            if (history.Count == 0)
            {
                Console.WriteLine("История пуста.");
                return;
            }

            for (int i = 0; i < history.Count; i++)
                Console.WriteLine($"{i + 1}. {history[i]}");
        }

        // задачи 25 и 26
        static ComplexNumber ReadComplex()
        {
            double re = ReadDouble("Real = ");
            double im = ReadDouble("Imaginary = ");
            return new ComplexNumber(re, im);
        }

        // ===== Блок 5. Ввод и проверка (задача 30) =====
        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                    throw new InvalidOperationException("Ввод прерван.");

                input = input.Trim().Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && !double.IsNaN(value) && !double.IsInfinity(value))
                {
                    return value;
                }

                PrintError("Некорректный ввод. Введите число (например: 3, -2.5).");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                    throw new InvalidOperationException("Ввод прерван.");

                if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
                    return value;

                PrintError($"Введите целое число от {min} до {max}.");
            }
        }

        static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "н").Trim().ToLower();

                if (input == "д" || input == "да" || input == "y" || input == "yes")
                    return true;
                if (input == "н" || input == "нет" || input == "n" || input == "no")
                    return false;

                PrintError("Введите «д» (да) или «н» (нет).");
            }
        }

        static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: " + message);
            Console.ResetColor();
        }

        static string Fmt(double value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}