namespace tp3._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 4. Escribir un programa que calcule el cuadrado de los 9 primeros números naturales e
            // imprima por pantalla el número seguido de su cuadrado.

            Console.WriteLine("--- CUADRADOS DE LOS PRIMEROS 9 NÚMEROS NATURALES ---");

            for (int i = 1; i <= 9; i++)
            {
                int cuadrado = i * i;
                Console.WriteLine($"{i} elevado al cuadrado es igual a {cuadrado}");
            }
        }
    }
}
