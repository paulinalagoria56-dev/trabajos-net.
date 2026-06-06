
namespace tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Enunciado: 1 - Ingrese un número y determine si es positivo o negativo usando una estructura
            // condicional if/else y también resuelva el mismo problema utilizando un operador ternario.


            Console.Write("Ingrese un número: ");
            double numero = Convert.ToDouble(Console.ReadLine());


            if (numero >= 0)
            {
                Console.WriteLine("Resultado con if/else: El número es POSITIVO.");
            }

            else
            {
                Console.WriteLine("Resultado con if/else: El número es NEGATIVO.");

            }

            //Usando operador ternario
            
            string resultadoTernario = (numero >= 0) ? "POSITIVO" : "NEGATIVO";
            Console.WriteLine($"Resultado con operador ternario: El número es {resultadoTernario}.");
        }

    }

}
            


    
