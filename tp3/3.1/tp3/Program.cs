namespace tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Enunciado: 1. Crea un programa que permita al usuario elegir mediante un menú numérico (1-4) qué
            // conversión desea realizar

            Console.WriteLine("--- MENÚ DE CONVERSIONES ---");
            Console.WriteLine("1. Centímetros a Pulgadas");
            Console.WriteLine("2. Kilómetros a Millas");
            Console.WriteLine("3. Kilogramos a Libras");
            Console.WriteLine("4. Celsius a Fahrenheit");
            Console.Write("Elija una opción (1-4): ");
            int opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese la cantidad en centímetros: ");
                    double cm = Convert.ToDouble(Console.ReadLine());
                    double pulgadas = cm / 2.54;
                    Console.WriteLine($"{cm} cm equivalen a {pulgadas:N2} pulgadas.");
                    break;

                case 2:
                    Console.Write("Ingrese la cantidad en kilómetros: ");
                    double km = Convert.ToDouble(Console.ReadLine());
                    double millas = km * 0.621371;
                    Console.WriteLine($"{km} km equivalen a {millas:N2} millas.");
                    break;

                case 3:
                    Console.Write("Ingrese la cantidad en kilogramos: ");
                    double kg = Convert.ToDouble(Console.ReadLine());
                    double libras = kg * 2.2046;
                    Console.WriteLine($"{kg} kg equivalen a {libras:N2} libras.");
                    break;

                case 4:
                    Console.Write("Ingrese la temperatura en grados Celsius: ");
                    double celsius = Convert.ToDouble(Console.ReadLine());
                    double fahrenheit = (celsius * 1.8) + 32;
                    Console.WriteLine($"{celsius}°C equivalen a {fahrenheit:N2}°F.");
                    break;

                default:
                    Console.WriteLine("Error: Opción no válida. Debe elegir un número del 1 al 4.");
                    break;
                
            }
        }
    }
}
