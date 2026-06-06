namespace tp3._6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Enunciado: 6. Crea un programa que solicite al usuario ingresar 12 números enteros. Al finalizar el
            // ingreso, el programa debe informar cuántos de los números ingresados eran pares y cuántos eran impares.

            int pares = 0;
            int impares = 0;

            Console.WriteLine("Vas a ingresar 12 números enteros.");

            for (int i = 1; i <= 12; i++)
            {
                Console.Write($"Ingrese el número {i}: ");
                int numero = Convert.ToInt32(Console.ReadLine());

                
                if (numero % 2 == 0)
                {
                    pares++;
                }
                else
                {
                    impares++;
                }
            }

            Console.WriteLine($"\n--- TOTALES ---");
            Console.WriteLine($"Cantidad de números PARES: {pares}");
            Console.WriteLine($"Cantidad de números IMPARES: {impares}");
        }
    }
    
}
