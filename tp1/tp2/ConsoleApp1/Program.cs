namespace tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numerolargo;
             int numeroancho;
              int numeroalto;
            int multiplicacion;

            Console.WriteLine("ingrese el alto de la caja");
            numeroalto = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el ancho de la caja");
            numeroancho = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el largo de la caja");
            numerolargo = int.Parse(Console.ReadLine());
            multiplicacion = numeroalto * numeroancho * numerolargo;
            
            Console.WriteLine($"el resultado es {multiplicacion}");





        }
    }
}
