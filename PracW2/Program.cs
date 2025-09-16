using System;

namespace PracW2
{
    class TSquare
    {
        private double side;

        // Конструктор без параметрів
        public TSquare()
        {
            side = 0;
        }

        // Конструктор з параметрами
        public TSquare(double s)
        {
            side = s;
        }

        // Конструктор копіювання
        public TSquare(TSquare other)
        {
            side = other.side;
        }

        // Введення даних
        public void Input()
        {
            Console.Write("Введіть довжину сторони квадрата: ");
            side = double.Parse(Console.ReadLine());
        }

        // Виведення даних
        public void Output()
        {
            Console.WriteLine($"Сторона квадрата = {side}");
        }

        // Площа
        public double Area()
        {
            return side * side;
        }

        // Периметр
        public double Perimeter()
        {
            return 4 * side;
        }

        // Порівняння з іншим квадратом
        public bool IsEqual(TSquare other)
        {
            return side == other.side;
        }

        // Оператор +
        public static TSquare operator +(TSquare a, TSquare b)
        {
            return new TSquare(a.side + b.side);
        }

        // Оператор -
        public static TSquare operator -(TSquare a, TSquare b)
        {
            return new TSquare(a.side - b.side);
        }

        // Оператор *
        public static TSquare operator *(TSquare a, double k)
        {
            return new TSquare(a.side * k);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            TSquare q1 = new TSquare();
            q1.Input();

            TSquare q2 = new TSquare();
            q2.Input();

            Console.WriteLine("\nДані квадратів:");
            q1.Output();
            q2.Output();

            Console.WriteLine($"\nПлоща q1 = {q1.Area()}, Периметр q1 = {q1.Perimeter()}");
            Console.WriteLine($"Площа q2 = {q2.Area()}, Периметр q2 = {q2.Perimeter()}");

            Console.WriteLine($"\nq1 і q2 рівні? {q1.IsEqual(q2)}");

            // Перевантаження операторів
            TSquare q3 = q1 + q2;
            TSquare q4 = q1 - q2;
            TSquare q5 = q1 * 2;

            Console.WriteLine("\nРезультати операцій:");
            Console.Write("q1 + q2: "); q3.Output();
            Console.Write("q1 - q2: "); q4.Output();
            Console.Write("q1 * 2: "); q5.Output();

            Console.ReadKey();
        }
    }
}
