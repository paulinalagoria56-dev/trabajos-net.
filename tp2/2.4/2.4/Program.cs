namespace _2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 4 - Realizar un programa que permita ingresar la edad de una persona y determine si es niño (0 a 12 años),
            // adolescente (13 a 17 años), adulto (18 a 64 años), adulto mayor (más de 64 años).

            Console.Write("Ingrese la edad de la persona: ");
            int edad = Convert.ToInt32(Console.ReadLine());

            if (edad >= 0 && edad <= 12)
            {
                Console.WriteLine("La persona es un: NIÑO.");
            }
            else if (edad >= 13 && edad <= 17)
            {
                Console.WriteLine("La persona es un: ADOLESCENTE.");
            }
            else if (edad >= 18 && edad <= 64)
            {
                Console.WriteLine("La persona es un: ADULTO.");
            }
            else if (edad > 64)
            {
                Console.WriteLine("La persona es un: ADULTO MAYOR.");
            }
            else
            {
                Console.WriteLine("Edad inválida (no puede ser un número negativo).");
            }
        }
    }
}
