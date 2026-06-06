namespace tp3._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Enunciado: 3. Escribe un programa en C# que simule una calculadora. El programa solicitará al usuario
            // dos números y la operación a realizar

            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la operación a realizar (+, -, *, /, %): ");
            string operacion = Console.ReadLine();

            switch (operacion)
            {
                case "+":
                    Console.WriteLine($"Resultado: {num1} + {num2} = {num1 + num2}");
                    break;
                case "-":
                    Console.WriteLine($"Resultado: {num1} - {num2} = {num1 - num2}");
                    break;
                case "*":
                    Console.WriteLine($"Resultado: {num1} * {num2} = {num1 * num2}");
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Resultado: {num1} / {num2} = {num1 / num2}");
                    }
                    else
                    {
                        Console.WriteLine("Error: No se puede dividir por cero.");
                    }
                    break;
                case "%":
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Resultado del resto: {num1} % {num2} = {num1 % num2}");
                    }
                    else
                    {
                        Console.WriteLine("Error: No se puede calcular el módulo por cero.");
                    }
                    break;
                default:
                    Console.WriteLine("Error: Operación no válida.");
                    break;
            }
        }
    }
}
