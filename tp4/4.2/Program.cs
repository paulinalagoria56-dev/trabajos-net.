using System.Timers;

namespace tp4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Desarrolla un programa que pida al usuario al usuario ingresar numero entero positivos.El programa debe sumar
            //todos los digitos de cada numero ingresaddo y mostrar el resultado. La ejecucion terminara cuando se ingrese
           // El numero 0.
           
            int numero = -1;
            while (numero != 0)
            {
                Console.WriteLine("Ingrese un numero entero positivo (0 para terminar): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out numero) && numero >= 0)
                {
                    if (numero == 0)
                    {
                        Console.WriteLine("Programa terminado.");
                        break;
                    }
                    int sumarDigitos = sumarDigitos(numero);
                    Console.WriteLine($"La suma de los dígitos de {numero} es: {sumarDigitos}");
                }
                else
                {
                    Console.WriteLine("Número no válido. Por favor, intente nuevamente.");
                }
            }


        }
    }
}
