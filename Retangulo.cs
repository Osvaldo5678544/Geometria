using Geometria;
using System;
using System;
using System.Collections.Generic;
using System.Text;

namespace POO
{
    internal class Retangulo : Forma_Geometrica
    {
        public double A;
        public double B;

        public void calcularRetangulo(double A, double B)
        {
            double resultado = (B * A);
            Console.WriteLine("A área do Retangulo é: " + resultado);
        }
    }
}