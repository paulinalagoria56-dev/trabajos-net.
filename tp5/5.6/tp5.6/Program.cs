namespace tp5._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Escriba un programa que permita ingresar números hasta que el usuario ingrese 0.
            // El programa debe mostrar cuál fue el número mayor ingresado.

            int numero;
            int mayor = int.MinValue;
            bool ingresoDatos = false;

            do
            {
                Console.Write("Ingrese un número (0 para terminar): ");
                numero = int.Parse(Console.ReadLine());

                if (numero != 0)
                {
                    ingresoDatos = true;
                    if (numero > mayor)
                    {
                        mayor = numero;
                    }
                }

            } while (numero != 0);

            if (ingresoDatos)
            {
                Console.WriteLine($"\nEl mayor número ingresado fue: {mayor}");
            }
            else
            {
                Console.WriteLine("\nNo se ingresaron números válidos antes del 0.");
            }
        }
    }
}