using System;

namespace TriangleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Triangle triangle = new Triangle(3, 4);
            triangle.Print();
            triangle.Print();

            Triangle triangleDef = new Triangle();
            triangleDef.Print();
            triangleDef.Leg1 = 6;
            triangleDef.Leg2 = 8;
            triangleDef.Print();

            Console.ReadKey();
        }
    }

    class Triangle
    {
        private double leg1;
        public double Leg1
        {
            private get
            {
                return leg1;
            }
            set
            {
                if (value <= 0) Console.WriteLine("Ошибка!");
                else leg1 = value;
            }
        }

        private double leg2;
        public double Leg2
        {
            private get
            {
                return leg2;
            }
            set
            {
                if (value <= 0) Console.WriteLine("Ошибка!");
                else leg2 = value;
            }
        }

        public Triangle(double _leg1, double _leg2)
        {
            this.Leg1 = _leg1;
            this.Leg2 = _leg2;
        }

        public Triangle()
        {
            leg1 = 1;
            leg2 = 1;
        }

        private double Hypotenuse()
        {
            return Math.Sqrt(leg1 * leg1 + leg2 * leg2);
        }

        public void Print()
        {
            Console.WriteLine("Первый катет: " + Leg1);
            Console.WriteLine("Второй катет: " + Leg2);
            Console.WriteLine("Гипотенуза: " + Hypotenuse());
            Console.WriteLine();
        }
    }
}