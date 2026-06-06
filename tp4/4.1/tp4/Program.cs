namespace tp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribe un programa que solicite al usuario ingresar su edad y valide si esta en el rango de 1 a 120 años
            //Si la edad no es valida, el programa continuara pidiendola hasta que se ingrese un valor correcto

            int edad;
            do {
                Console.WriteLine("Ingrese su edad (1-120): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out edad) && edad >= 1 && edad <= 120)
                {
                    Console.WriteLine($"Edad ingresada: {edad}");
                    break; // Salir del bucle si la edad es válida
                }
                else
                {
                    Console.WriteLine("Edad no válida. Por favor, intente nuevamente.");
                }
            } while (true);
        }
    }
}
