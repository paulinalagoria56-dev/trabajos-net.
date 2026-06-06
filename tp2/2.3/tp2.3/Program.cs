namespace tp2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Un comercio que vende bolsas de alimentos para mascotas trabaja y 
            //únicamente con tres grandes marcas de alimentos para perros lo que le permite
            //trabajar con descuentos muy interesantes para sus clientes. Las marcas con las que trabaja son:
            //Catálogo de Alimentos... Realice un programa que permita ingresar el
            //código del producto y la cantidad de bolsas a comprar y que solo determine el importe total a pagar
            Console.Write("Ingrese el código del producto (1, 2 o 3): ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese la cantidad de bolsas a comprar: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            double precioUnitario = 0;

   
            if (codigo == 1) 
            {
                if (cantidad >= 5 && cantidad <= 10)
                {
                    precioUnitario = 36000;
                }
                else if (cantidad >= 11)
                {
                    precioUnitario = 34000;
                }
                else
                {
                    precioUnitario = 38000; 
                }
            }
            else if (codigo == 2) 
            {
                if (cantidad >= 5 && cantidad <= 10)
                {
                    precioUnitario = 29000;
                }
                else if (cantidad >= 11)
                {
                    precioUnitario = 27000;
                }
                else
                {
                    precioUnitario = 31000;
                }
            }
            else if (codigo == 3) 
            {
                if (cantidad >= 5 && cantidad <= 10)
                {
                    precioUnitario = 44000;
                }
                else if (cantidad >= 11)
                {
                    precioUnitario = 42000;
                }
                else
                {
                    precioUnitario = 46000;
                }
            }
            else
            {
               
                Console.WriteLine("Código de producto inválido.");
                return;
            }

           
            double totalAPagar = precioUnitario * cantidad;

          
            Console.WriteLine($"\nEl importe total a pagar es: ${totalAPagar:N2}");
        }
    }
    
}
