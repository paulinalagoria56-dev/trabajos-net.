namespace tp5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Escriba un programa que solicite al usuario un número N y calcule la suma de todos
            // los números desde 1 hasta N.
            
            Console.Write("Ingrese un número entero: ");
            int n = int.Parse(Console.ReadLine());

            int suma = 0;

            for (int i = 1; i <= n; i++)
            {
                suma += i;
            }

            Console.WriteLine($"\nLa suma de todos los números desde 1 hasta {n} es: {suma}")
        }
    }
}
