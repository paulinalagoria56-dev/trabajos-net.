namespace tp6._3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
            // Crear una función llamada Login, que reciba un nombre de usuario y contraseña. La función debe devolver true si
            // el usuario es "admin" y la contraseña es "1234", y permitir hasta 3 intentos antes de bloquear el acceso.
            // Mostrar en el programa principal si el acceso fue concedido o denegado.

            static void Main()
            {
                int intentosMaximos = 3;
                bool accesoConcedido = false;

                for (int i = 1; i <= intentosMaximos; i++)
                {
                    Console.WriteLine($"Intento {i} de {intentosMaximos}");
                    Console.Write("Usuario: ");
                    string usuarioInput = Console.ReadLine();

                    Console.Write("Contraseña: ");
                    string contraseniaInput = Console.ReadLine();

                    if (Login(usuarioInput, contraseniaInput))
                    {
                        accesoConcedido = true;
                        break; 
                    }
                    else
                    {
                        Console.WriteLine("Usuario o contraseña incorrectos.");
                    }
                }

                if (accesoConcedido)
                {
                    Console.WriteLine(" ACCESO CONCEDIDO");
                }
                else
                {
                    Console.WriteLine("ACCESO DENEGADO (Cuenta bloqueada) ");
                }
            }

            static bool Login(string usuario, string contrasenia)
            {
                return usuario == "admin" && contrasenia == "1234";
            }
        }
    }
}


