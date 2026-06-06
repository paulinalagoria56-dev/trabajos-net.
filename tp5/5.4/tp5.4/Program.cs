namespace tp5._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Realice un programa que recorra los números del 1 al 100. Debe mostrar por
            // pantalla solo aquellos números que sean pares y al mismo tiempo sean múltiplos de 7.

            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0 && i % 7 == 0)
                {
                    Console.WriteLine(i);

                }
            }
        }
}   }
