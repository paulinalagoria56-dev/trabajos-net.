namespace tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double pesoargentino, dolar;

            Console.WriteLine("Ingrese la cantidad de pesos Argentino");
            pesoargentino = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el precio actual del dolar");
            dolar = double.Parse(Console.ReadLine());
            double resultado = pesoargentino /dolar;
            Console.WriteLine($"La cantidad de dola que tiene es:u$s {resultado}");







        }
    }
}
