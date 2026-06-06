namespace tp6._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // Genera una función que calcule el IVA de un producto. La función reside dos parámetros uno el precio del producto y
            // el segundo parámetro el tipo de IVA (21% General, 10.5% reducida, 27% aumentada). La función deberá retornar el precio
            // + IVA.

            static void Main()
            {
                Console.Write("Ingrese el precio base del producto: ");
                double precioBase = double.Parse(Console.ReadLine());

                Console.WriteLine("\nSeleccione el tipo de IVA:");
                Console.WriteLine("1 - General (21%)");
                Console.WriteLine("2 - Reducida (10.5%)");
                Console.WriteLine("3 - Aumentada (27%)");
                Console.Write("Opción: ");
                int opcionIva = int.Parse(Console.ReadLine());

                double precioFinal = CalcularPrecioConIva(precioBase, opcionIva);

                if (precioFinal > 0)
                {
                    Console.WriteLine($"El precio final con el IVA aplicado es: ${precioFinal:F2}");
                }
            }

            static double CalcularPrecioConIva(double precio, int tipoIva)
            {
                double porcentaje = 0;

                switch (tipoIva)
                {
                    case 1:
                        porcentaje = 0.21;
                        break;
                    case 2:
                        porcentaje = 0.105;
                        break;
                    case 3:
                        porcentaje = 0.27;
                        break;
                    default:
                        Console.WriteLine("[Error] Tipo de IVA no válido.");
                        return -1;
                }

                return precio + (precio * porcentaje);
            }
        }
    }
}
