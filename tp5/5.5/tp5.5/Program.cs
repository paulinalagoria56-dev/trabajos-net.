namespace tp5._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  El programa debe permitir ingresar números enteros hasta que el usuario ingrese 0.
            // Al finalizar, mostrar la cantidad de números positivos ingresados.
            // Utilizar una estructura while.

            int contadorPositivos = 0;
            Console.Write("Ingrese un número entero (0 para salir): ");
            int numero = int.Parse(Console.ReadLine());

            while (numero != 0)
            {
                if (numero > 0)
                {
                    contadorPositivos++;
                }

                Console.Write("Ingrese otro número entero (0 para salir): ");
                numero = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"\nCantidad de números positivos ingresados: {contadorPositivos}");
        }
    }
    
}
