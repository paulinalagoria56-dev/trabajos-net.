using System.Numerics;

namespace tp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n3, n4, n5;
            int sumar, dividir;

            Console.WriteLine("Ingrese su primera nota de examen");
            n1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su segunda nota de examen");
            n2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su tercer nota de examen");
            n3 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su cuarta nota de examen");
            n4 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su quinta nota de examen");
            n5 = int.Parse(Console.ReadLine());
            sumar = n1 + n2 + n4 + n5;
            dividir = sumar / 5;

            Console.WriteLine($"Su nota final es:{dividir}");



        }
    }
 }
