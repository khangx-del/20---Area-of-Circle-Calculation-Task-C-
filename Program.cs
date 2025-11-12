using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20___Area_of_Circle_Calculation_Task_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Circle c = new Circle(1.5);
           Console.WriteLine($"Area of the circle is {c.CalculateArea()}");
        }

    }
        
    class Circle
    {
        public double Radius;       
        public Circle(double radius)
        {
            Radius = radius;
        }
        public double CalculateArea()
        {
            return Math.PI * Radius * Radius;           
        } 
        
        
           
        
    }  
}
