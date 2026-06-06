namespace tp4._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // El programa genera un número aleatorio entre 1 y 50. El usuario debe adivinarlo,
            // pero ahora: da pistas ("frío", "tibio" o "caliente"). Limita a 5 intentos máximo.

            Random random = new Random();
            int numeroSecreto = random.Next(1, 51); // Genera de 1 a 50
            int intentosMaximos = 5;
            int intentoActual = 0;
            bool adivino = false;

            Console.WriteLine("¡Adivina el número secreto!");
            Console.WriteLine("Pensé un número entre 1 y 50. Tenés 5 intentos para adivinarlo.\n");

            while (intentoActual < intentosMaximos && !adivino)
            {
                intentoActual++;
                Console.Write($"Intento {intentoActual}/{intentosMaximos} - Ingresá tu número: ");
                int numeroUsuario = Convert.ToInt32(Console.ReadLine());

                if (numeroUsuario == numeroSecreto)
                {
                    Console.WriteLine($"\n¡Felicitaciones! Adivinaste el número en el intento {intentoActual}.");
                    adivino = true;
                }
                else
                {

                    int distancia = Math.Abs(numeroSecreto - numeroUsuario);


                    if (distancia <= 3)
                    {
                        Console.WriteLine("-> ¡CALIENTE! Estás muuuuy cerca.");
                    }
                    else if (distancia <= 8)
                    {
                        Console.WriteLine("-> TIBIO. Te estás acercando.");
                    }
                    else
                    {
                        Console.WriteLine("-> FRÍO. Estás bastante lejos.");
                    }
                    Console.WriteLine();
                }
            }

            if (!adivino)
            {
                Console.WriteLine($"\n¡Perdiste! Te quedaste sin intentos. El número secreto era el {numeroSecreto}.");
            }
        }

    }
}
