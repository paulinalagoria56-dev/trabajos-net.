namespace tp6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //  Crear una función CalcularPotencia que reciba dos números enteros
            // (base y exponente) y devuelva el resultado de elevar la base al exponente.

            static void Main()
            {
                Console.Write("Ingrese la base: ");
                int baseNum = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el exponente: ");
                int exponenteNum = int.Parse(Console.ReadLine());

                long resultado = CalcularPotencia(baseNum, exponenteNum);
                Console.WriteLine($"\nResultado de {baseNum} elevado a la {exponenteNum}: {resultado}");
            }

            static long CalcularPotencia(int baseP, int exponenteP)
            {
                long resultado = 1;
                for (int i = 0; i < exponenteP; i++)
                {
                    resultado *= baseP;
                }
                return resultado;
            }
        }
    }
}
 
