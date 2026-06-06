namespace tp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double distancia, tiempo, velocida;
            Console.WriteLine("ingresa la distancia recorrida en km");
            distancia = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el tiempo que hizo");
            tiempo = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la velocidad");
            velocida = double.Parse(Console.ReadLine());
             double velocidad = distancia / tiempo;
            Console.WriteLine($"la velocidad promedio es:{velocidad}km/h");





        }
    }
}
