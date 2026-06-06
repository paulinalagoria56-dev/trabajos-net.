namespace tp3._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 7. Escribe un programa para calcular la suma de los primeros N números naturales, donde N
            // es un número entero ingresado por el usuario

            Console.Write("Ingrese el valor de N (hasta dónde querés sumar): ");
            int n = Convert.ToInt32(Console.ReadLine());

            int suma = 0;
            
            for (int i = 1; i <= n; i++)
            {
                suma = suma + i; 
            }

            Console.WriteLine($"\nLa suma de los números desde 1 hasta {n} es: {suma}");
        }
    }
    
}
