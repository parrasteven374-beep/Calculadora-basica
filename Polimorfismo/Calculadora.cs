using System;
using System.ComponentModel.Design;

namespace Clases.operaciones
{
    public class Calcular
    {
        public int Calculadora(int a, int b)
        {
            return a * b;
        }

        public int Calcularadora(int a, int b, int c)
        {
            return a * b * c;
        }

        public double Calculadora(double a, double b)
        {
            if (b == 0) ;
            {
                Console.WriteLine("Error: No se puede dividir por cero.");
            };
            
            return a / b;
        }
        
        public double Calculadora(double numero, int potencia)
        {
            return Math.Pow(numero, potencia);
        }
    }
}