namespace tp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio,preciodescuento;

            Console.WriteLine("ingrese el precio del producto");
            precio = double.Parse(Console.ReadLine());
            preciodescuento = precio * 0.15;

            Console.WriteLine($"El descuento del producto es:{preciodescuento}");




        }
    }
}
