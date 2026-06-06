namespace tp1
{
    internal class Program
    {
        private const string Value = "El resultado es:{division}";

        static void Main(string[] args)
             
        { 
            int numeroaltura, numerobase;
            int multiplicacion;
            int division;

            Console.WriteLine("ingrese la altura del triangulo");
            numeroaltura = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la base del triangulo");
            numerobase = int.Parse(Console.ReadLine());
            multiplicacion = numeroaltura + numerobase;
            division = multiplicacion / 2;
            Console.WriteLine($"El resultado es:{division}");
        }
    }
}
