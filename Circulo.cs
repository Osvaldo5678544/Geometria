using Geometria;
using System;
using System.Collections.Generic;
using System.Text;

namespace POO
{
    internal class Circulo : Forma_Geometrica
    {
        public double raio;

        public void calcularArea(double raio)
        {
            double resultado = 3.14 * (raio * raio);
            Console.WriteLine("A área do Circulo é: " + resultado);
        }
    }
}