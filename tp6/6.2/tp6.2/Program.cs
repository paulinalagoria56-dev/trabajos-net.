namespace tp6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // Crear una función EsPalindromo que reciba una cadena y devuelva true si es un
            // palíndromo (se lee igual al derecho y al revés, ignorando mayúsculas y espacios).

            static void Main()
            {
                Console.Write("Ingrese una palabra o frase ");
                string texto = Console.ReadLine();

                if (EsPalindromo(texto))
                {
                    Console.WriteLine("Es un palíndromo");
                }
                else
                {
                    Console.WriteLine("No es un palíndromo.");
                }
            }

            static bool EsPalindromo(string cadena)
            {
                
                string cadenaLimpia = cadena.Replace(" ", "").ToLower();

                int izquierda = 0;
                int derecha = cadenaLimpia.Length - 1;

                while (izquierda < derecha)
                {
                    if (cadenaLimpia[izquierda] != cadenaLimpia[derecha])
                    {
                        return false;
                    }
                    izquierda++;
                    derecha--;
                }
                return true;
            }
        }
    }
}
