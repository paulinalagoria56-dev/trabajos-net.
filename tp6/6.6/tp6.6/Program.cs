namespace tp6._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // Enunciado: 6. Crear un procedimiento ConvertirAMorse que reciba una cadena y muestre su equivalente en código Morse.
            // Ejemplo: Texto: "SOS" su equivalente en código Morse: "... --- ..."

            static void Main()
            {
                Console.Write("Ingrese el texto a convertir a Morse: ");
                string textoUsuario = Console.ReadLine();

                Console.Write("Equivalente en código Morse: ");
                ConvertirAMorse(textoUsuario);
                Console.WriteLine(); // Salto de línea final
            }

            
            static void ConvertirAMorse(string cadena)
            {
                string texto = cadena.ToUpper();

                for (int i = 0; i < texto.Length; i++)
                {
                    char c = texto[i];

                    switch (c)
                    {
                        case 'A': Console.Write(".- "); break;
                        case 'B': Console.Write("-... "); break;
                        case 'C': Console.Write("-.-. "); break;
                        case 'D': Console.Write("-.. "); break;
                        case 'E': Console.Write(". "); break;
                        case 'F': Console.Write("..-. "); break;
                        case 'G': Console.Write("--. "); break;
                        case 'H': Console.Write(".... "); break;
                        case 'I': Console.Write(".. "); break;
                        case 'J': Console.Write(".--- "); break;
                        case 'K': Console.Write("-.- "); break;
                        case 'L': Console.Write(".-.. "); break;
                        case 'M': Console.Write("-- "); break;
                        case 'N': Console.Write("-. "); break;
                        case 'O': Console.Write("--- "); break;
                        case 'P': Console.Write(".--. "); break;
                        case 'Q': Console.Write("--.-"); break;
                        case 'R': Console.Write(".-. "); break;
                        case 'S': Console.Write("... "); break;
                        case 'T': Console.Write("- "); break;
                        case 'U': Console.Write("..- "); break;
                        case 'V': Console.Write("...- "); break;
                        case 'W': Console.Write(".-- "); break;
                        case 'X': Console.Write("-..- "); break;
                        case 'Y': Console.Write("-.-- "); break;
                        case 'Z': Console.Write("--.. "); break;

                        case '1': Console.Write(".---- "); break;
                        case '2': Console.Write("..--- "); break;
                        case '3': Console.Write("...-- "); break;
                        case '4': Console.Write("....- "); break;
                        case '5': Console.Write("..... "); break;
                        case '6': Console.Write("-.... "); break;
                        case '7': Console.Write("--... "); break;
                        case '8': Console.Write("---.. "); break;
                        case '9': Console.Write("----. "); break;
                        case '0': Console.Write("----- "); break;

                        case ' ': Console.Write("   "); break;
                        default: break;
                    }
                }
            }
        }
    }
}

