using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр11_2_кощеев
{
    class Triangle
    {
        //координаты вершин треугольника
        private double X1, Y1;
        private double X2, Y2;
        private double X3, Y3;
        public Triangle()//констркуктор по умолчанию
        {
        }
        public Triangle(double x1, double y1, double x2, double y2, double x3, double y3)//конструктор с параметрами
        {
            X1 = x1;Y1 = y1;X2 = x2;Y2 = y2;X3 = x3;Y3 = y3;
        }
        public double Side(double x1, double y1, double x2, double y2)//длина стороны
        {
            return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y2) * (y2 - y1));
        }
        public double Perimetr()//периметр
        {
            double a = Side(X1, Y1, X2, Y2);
            double b = Side(X2, Y2, X3, Y3);
            double c = Side(X3, Y3, X1, Y1);
            return a + b + c;
        }
        public double Area()//площадь
        {
            double a = Side(X1, Y1, X2, Y2);
            double b = Side(X2, Y2, X3, Y3);
            double c = Side(X3, Y3, X1, Y1);
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
        public string MedianPoint()//точка пересечния медиан
        {
            double x = (X1 + X2 + X3) / 3;
            double y = (Y1 + Y2 + Y3) / 3;
            return $"({x:F2}; {y:F2})";
        }
        public string GetInfo()//информация о треугольнике
        {
            return $"треугольник: A({X1},{Y1}),B({X2},{Y2}),C({X3},{Y3})";
        }
    }
}
