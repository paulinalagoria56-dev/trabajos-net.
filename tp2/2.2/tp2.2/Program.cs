namespace tp2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 2 - Realizar un programa que permita introducir un
            // valor (X) y determinar si el mismo es PAR ó IMPAR.

            Console.Write("Ingrese el valor de X: ");
            int x = Convert.ToInt32(Console.ReadLine());

            if (x % 2 == 0)
            {
                Console.WriteLine($"El número {x} es PAR.");
            }
            else
            {
                Console.WriteLine($"El número {x} es IMPAR.");
            }
            
        }
    }
}
