namespace tp4._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Desarrolla un programa para registrar productos en un inventario.
            // El usuario ingresará: Nombre, Precio, Cantidad... Finaliza cuando el nombre del producto esté
            // vacío.

            double valorTotalInventario = 0;

            while (true)
            {
                Console.Write("Ingrese el nombre del producto (o presione enter vacío para salir): ");
                string nombre = Console.ReadLine();

                
                if (nombre == "")
                {
                    break;
                }

                double precio;
                
                do
                {
                    Console.Write($"Ingrese el precio de '{nombre}' (mayor a 0): ");
                    precio = Convert.ToDouble(Console.ReadLine());
                    if (precio <= 0) Console.WriteLine("Error: El precio debe ser mayor a 0.");
                } while (precio <= 0);

                int cantidad;
                // Validar que la cantidad sea mayor o igual a 0
                do
                {
                    Console.Write($"Ingrese la cantidad de '{nombre}' (0 o más): ");
                    cantidad = Convert.ToInt32(Console.ReadLine());
                    if (cantidad < 0) Console.WriteLine("Error: La cantidad no puede ser negativa.");
                } while (cantidad < 0);

                
                double valorTotalProducto = precio * cantidad;
                valorTotalInventario += valorTotalProducto; 

                Console.WriteLine($"Valor total de {nombre}: ${valorTotalProducto:N2}\n");
            }

            Console.WriteLine($"\n--- INVENTARIO FINALIZADO ---");
            Console.WriteLine($"Valor total acumulado en el inventario: ${valorTotalInventario:N2}");
        }
    }
}
