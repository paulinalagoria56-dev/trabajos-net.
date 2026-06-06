namespace tp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double horas, minutos, segundos;
            Console.WriteLine("ingrese la cantidad de horas");
            horas = double.Parse(Console.ReadLine());

             minutos = horas * 60;
            segundos = minutos * 60;
            Console.WriteLine($"horas equivalentes a:{horas}");
            Console.WriteLine($"minuto equivalente a: {minutos}");
            Console.WriteLine($"segundos equivalentes a: {segundos}");


        }
    }
}
