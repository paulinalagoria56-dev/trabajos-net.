namespace tp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radio, π, perimetro;
            π= 3.14159;
            Console.WriteLine("ingrese el radio de su circulo");
            radio = double.Parse(Console.ReadLine());
            perimetro = 2 * π * radio;
            Console.WriteLine($"Su perimetro es:{perimetro}");

        }
    }
}
