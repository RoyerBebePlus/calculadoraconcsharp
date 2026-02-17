using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadora1
{
    internal class Calculadora
    {
        private double num1;
        private double num2;

        public double Num1 { get => num1; set => num1 = value; }
        public double Num2 { get => num2; set => num2 = value; }
        public double sumar(double num1, double num2)
        {
            this.num1= num1;
            this.num2 = num2;
            return num1+ num2;
        }
        public double restar(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
            return num1 - num2;
        }
        public double multiplicar(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
            return num1 * num2;
        }
        public double dividir(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
            return num1 / num2;
        }
    }
}
