namespace tp5._3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Escriba un programa que muestre los números del 100 al 0, pero con un decremento
            // de 5 en 5 (100, 95, 90...). Además, el programa no debe mostrar los números que sean múltiplos
            // de 3.
           

            for (int i = 100; i >= 0; i -= 5)
            {
                if (i % 3 == 0)
                {
                    continue;
                }

                Console.WriteLine(i);
            }
        }
    }
}
