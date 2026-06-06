namespace tp6._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            // Enunciado: 5. Crea un programa que tenga una función llamada Convertir que reciba dos valores, el primero es el valor
            // a convertir y el segundo la unidad a la que quiere convertir. Las opciones deben ser: (1) Kilómetros a millas, (2) Celsius a Fahrenheit, (3) Kilogramos a libras.

            static void Main()
            {
                Console.WriteLine("Opciones de conversión:");
                Console.WriteLine("1 - Kilómetros a millas");
                Console.WriteLine("2 - Celsius a Fahrenheit");
                Console.WriteLine("3 - Kilogramos a libras");
                Console.Write("Seleccione una opción: ");
                int tipoConversion = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el valor numérico a convertir: ");
                double valorIngresado = double.Parse(Console.ReadLine());

                double resultado = Convertir(valorIngresado, tipoConversion);

                if (resultado != -1)
                {
                    Console.WriteLine($"Resultado de la conversión: {resultado:F2}");
                }
            }

            static double Convertir(double valor, int unidadDestino)
            {
                switch (unidadDestino)
                {
                    case 1: 
                        return valor * 0.621371;
                    case 2: 
                        return (valor * 1.8) + 32;
                    case 3: 
                        return valor * 2.20462;
                    default:
                        Console.WriteLine("[Error] Opción de unidad no válida.");
                        return -1;
                }
            }
        }
    }
}
