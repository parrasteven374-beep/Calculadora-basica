using System;

namespace Clases.operaciones
{
    class Program
    {
        static void Main()
        {
            Calcular calcula = new Calcular();

            
            int resultado1 = calcula.Calculadora(5, 4);
            Console.WriteLine("Multiplicacion de dos enteros: " + resultado1);

            
            int resultado2 = calcula.Calcularadora(2, 3, 4);
            Console.WriteLine("Multiplicacion de tres enteros: " + resultado2);

            
            double resultado3 = calcula.Calculadora(10.5, 2.5);
            Console.WriteLine("Division de decimales: " + resultado3);

            
            double resultado4 = calcula.Calculadora(2, 3);
            Console.WriteLine("Potencia: " + resultado4);
        }
    }
}

























