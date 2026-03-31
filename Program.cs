using Geometria;
using POO;

//Forma_Geometrica forma = new forma_Geometrica();

//forma.cor = "Azul";
//forma.VisualizarCor(forma.cor);

Circulo objcirculo = new Circulo();
Console.WriteLine("Qual a Cor do Circulo?");
objcirculo.cor = Console.ReadLine();
Console.WriteLine("Qual o Raio do Circulo?");
objcirculo.raio = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O Circulo e da cor: " + objcirculo.cor);
objcirculo.calcularArea(objcirculo.raio);


Retangulo objretangulo = new Retangulo();
Console.WriteLine("Qual a Cor do Retangulo?");
objretangulo.cor = Console.ReadLine();
Console.WriteLine("Qual a Altura do Retangulo?");
objretangulo.A = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual a Base do Retangulo?");
objretangulo.B = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O Retangulo e da cor: " + objretangulo.cor);
objretangulo.calcularRetangulo(objretangulo.A, objretangulo.B);


Triangulo objtriangulo = new Triangulo();
Console.WriteLine("Qual a Cor do Triangulo?");
objtriangulo.cor = Console.ReadLine();
Console.WriteLine("Qual a Altura do Triangulo?");
objtriangulo.A = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual a Base do Triangulo?");
objtriangulo.B = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O Triangulo e da cor: " + objtriangulo.cor);
objtriangulo.calcularRetangulo(objtriangulo.A, objtriangulo.B);