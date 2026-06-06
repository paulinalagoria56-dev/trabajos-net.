namespace tp3._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 5. Escribe un programa en C# que solicite al usuario ingresar 15 caracteres. Al terminar el
            // ingreso de caracteres debe mostrar por pantalla la cantidad de vocales (a, e, i, o, u) ingresadas
            // y la cantidad de caracteres que no sean vocales.

        int vocales = 0;
        int noVocales = 0;

        Console.WriteLine("Vas a ingresar 15 caracteres, uno por uno.");

        for (int i = 1; i <= 15; i++)
        {
            Console.Write($"Ingrese el carácter {i}: ");
           
            char car = Convert.ToChar(Console.ReadLine().ToLower());

            
            if (car == 'a' || car == 'e' || car == 'i' || car == 'o' || car == 'u')
            {
                vocales++; 
            }
            else
            {
                noVocales++; 
            }
        }

        
        Console.WriteLine($"\n--- RESULTADOS ---");
        Console.WriteLine($"Cantidad de vocales ingresadas: {vocales}");
        Console.WriteLine($"Cantidad de caracteres que NO son vocales: {noVocales}");
    }
        }
    
}
