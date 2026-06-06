namespace _4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Crea un programa que solicite al usuario des numeros (inicio y fin) y muestre todos los numeros 
            //primos  dentro de ese rango. Validar que el numero de inicio sea menor al de fin.

            Console.Write("Ingrese el número de INICIO: ");
            int inicio = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese el número de FIN: ");
            int fin = Convert.ToInt32(Console.ReadLine());

            
            while (inicio >= fin)
            {
                Console.WriteLine("\nError: El número de inicio debe ser MENOR que el de fin.");
                Console.Write("Ingrese nuevamente el número de INICIO: ");
                inicio = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ingrese nuevamente el número de FIN: ");
                fin = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine($"\n--- Números primos entre {inicio} y {fin} ---");

            
            for (int num = inicio; num <= fin; num++)
            {
                if (num < 2) continue; 

                bool esPrimo = true;

                
                for (int i = 2; i * i <= num; i++)
                {
                    if (num % i == 0)
                    {
                        esPrimo = false;
                        break; 
                    }
                }

                if (esPrimo)
                {
                    Console.Write(num + " ");
                }
            }
            
        Console.Write("Ingrese el número de inicio ");
            int inicio = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese el número de fin ");
            int fin =  Convert.ToInt32(Console.ReadLine());

            while (inicio >= fin)
            {
                Console.WriteLine("\nError: El número de inicio debe ser menor que el de fin.");
                Console.Write("Ingrese nuevamente el número de inicio ");
                inicio = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ingrese nuevamente el número de fin ");
                fin = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine($"\n--- Números primos entre {inicio} y {fin} ---");

            
            for (int num = inicio; num <= fin; num++)
            {
                if (num < 2) continue; 

                bool esPrimo = true;

                
                for (int i = 2; i * i <= num; i++)
                {
                    if (num % i == 0)
                    {
                        esPrimo = false;
                        break; 
                    }
                }

                if (esPrimo)
                {
                    Console.Write(num + " ");
                }
            }
            Console.WriteLine();

    }   }
}
