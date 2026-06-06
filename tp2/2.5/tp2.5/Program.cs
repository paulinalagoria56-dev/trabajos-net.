namespace tp2._5
{
    internal class Program
    {
        static void Main(string[] args);
        
        

             class Ejercicio5 
             {

            static void Main(string)
               {
                // Enunciado: 5 - Una plataforma de venta de pasajes (terrestres) desea realizar una
                // aplicación web... El programa debe solicitar que se ingrese: cantidad de pasajes,
                // importe pasaje (precio unitario).

                Console.Write("Ingrese la cantidad de pasajes: ");
                int cantidad = Convert.ToInt32(Console.ReadLine());

                Console.Write("Ingrese el precio unitario del pasaje: ");
                double precioUnitario = Convert.ToDouble(Console.ReadLine());

                
                double subtotal = cantidad * precioUnitario;
                double descuento = 0;

                
                if (cantidad > 3 && subtotal > 500000)
                {
                   
                    descuento = subtotal * 0.15;
                    Console.WriteLine("¡Se aplicó un 15% de descuento!");
                }
                else if (cantidad > 3 && subtotal > 250000)
                {
                    
                    descuento = subtotal * 0.11;
                    Console.WriteLine("¡Se aplicó un 11% de descuento!");
                }

                // Descuento
                double totalFinal = subtotal - descuento;

                // Detalles
                Console.WriteLine($"\n--- DETALLE DE COMPRA ---");
                Console.WriteLine($"Subtotal: ${subtotal:N2}");
                Console.WriteLine($"Descuento: -${descuento:N2}");
                Console.WriteLine($"Total a pagar: ${totalFinal:N2}");
             }
            }
    }
}
