namespace tp3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 2. El programa debe solicitar una letra que represente el tipo de vehículo:
            // M (Motocicleta), A (Auto), C (Camión) u O (Ómnibus)...

            Console.Write("Ingrese el tipo de vehículo [M: Moto, A: Auto, C: Camión, O: Ómnibus]: ");
            
            string entrada = Console.ReadLine().ToUpper();

            switch (entrada)
            {
                case "M":
                    Console.WriteLine("Vehículo: Motocicleta. Costo del peaje: $500,00");
                    break;
                case "A":
                    Console.WriteLine("Vehículo: Auto. Costo del peaje: $1000,00");
                    break;
                case "C":
                    Console.WriteLine("Vehículo: Camión. Costo del peaje: $2500,00");
                    break;
                case "O":
                    Console.WriteLine("Vehículo: Ómnibus. Costo del peaje: $2000,00");
                    break;
                default:
                    Console.WriteLine("Error: Tipo de vehículo no reconocido.");
                    break;
            }
        }
    }
}
