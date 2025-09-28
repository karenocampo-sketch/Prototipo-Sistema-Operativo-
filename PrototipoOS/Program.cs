using System; // Importa funciones basicas de C#
using PrototipoOS.Shell; // Importa el Shell del sistema

namespace PrototipoOS // Crea espacio de nombre principal
{
    // Programa principal - es el que se ejecuta cuando inicias el sistema
    class Program // Declara la clase Program
    {
        static void Main(string[] args) // Funcion principal que se ejecuta primero
        {
            try // Intenta ejecutar el codigo sin errores
            {
                // Crea el shell (interfaz de comandos)
                Shell.Shell miShell = new Shell.Shell(); // Crea un nuevo objeto Shell
                
                // Inicia el sistema operativo
                miShell.IniciarShell(); // Llama la funcion para iniciar el shell
                
                // Cuando el usuario apaga el sistema, llega aqui
                Console.WriteLine("Presiona cualquier tecla para salir..."); // Mensaje final
                Console.ReadKey(); // Espera que el usuario presione una tecla
            }
            catch (Exception error) // Si algo sale mal
            {
                Console.WriteLine("Error en el sistema: " + error.Message); // Muestra que error paso
                Console.WriteLine("Presiona cualquier tecla para salir..."); // Mensaje de salida
                Console.ReadKey(); // Espera que el usuario presione una tecla
            }
        }
    }
}
