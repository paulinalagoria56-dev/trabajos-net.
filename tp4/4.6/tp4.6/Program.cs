namespace tp4._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear un según el siguiente diagrama de flujo


            Console.Write("Ingrese el valor límite (positivo): ");
            int limite = Convert.ToInt32(Console.ReadLine());

           
            int suma = 0;
            int numero = 0;

          
            while (suma < limite)
            {
                Console.Write("Ingrese un número para sumar: ");
                numero = Convert.ToInt32(Console.ReadLine());

              
                suma = suma + numero;
            }

            
            Console.WriteLine($"\nBucle terminado. La suma total es: {suma}");
            Console.WriteLine("Fin del programa.");
        }
    }
}
