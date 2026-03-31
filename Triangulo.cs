using Geometria;
using System;
using System.Collections.Generic;
using System.Text;

namespace POO
{
    internal class Triangulo : Forma_Geometrica
    {
        public double A;
        public double B;

        public void calcularRetangulo(double A, double B)
        {
            double resultado = (B * A) / 2;
            Console.WriteLine("A área do Triangulo é: " + resultado);
        }
    }
}