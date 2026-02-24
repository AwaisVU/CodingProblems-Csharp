using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class Area
    {
        internal void CalculateArea()
        {
            Console.WriteLine("Enter the shape");
            string shape = (Console.ReadLine()).Trim().ToLower();
            switch (shape) {
                case "circle":
                    {
                        double radius = ReadDouble("Enter the radius");
                        double area = Math.PI * radius*radius;
                        Console.WriteLine($"The are is {area}");
                        break;
                    }
                case "triangle":
                    {
                        double _base = ReadDouble("enter base measurement");
                        double height = ReadDouble("enter hight");
                        double area = 0.5*_base*height;
                        Console.WriteLine($"the area of triangle is {area}");
                        break;
                    }
            }
        }

        private double ReadDouble(string message)
        {
            double value;
            Console.WriteLine(message);
            
            while (!double.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Invalid value. Enter valid number");
            }
            return value;
        }
    }
}
