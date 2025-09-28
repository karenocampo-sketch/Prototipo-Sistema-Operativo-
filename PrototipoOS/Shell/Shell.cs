using System; // Importa funciones basicas de C#
using PrototipoOS.Kernel; // Importa el Kernel del sistema
using PrototipoOS.ProcessManager; // Importa el gestor de procesos
using PrototipoOS.MemoryManager; // Importa el gestor de memoria
using PrototipoOS.FileSystem; // Importa el sistema de archivos

namespace PrototipoOS.Shell // Crea espacio de nombre para Shell
{
    // Shell es como la ventanilla de un banco
    // Recibe los comandos del usuario y los procesa
    public class Shell // Declara la clase Shell
    {
        private Kernel.Kernel kernel; // Variable para conectar con el kernel
        private ProcessManager.ProcessManager processManager; // Variable para manejar procesos
        private MemoryManager.MemoryManager memoryManager; // Variable para manejar memoria
        private FileSystem.FileSystem fileSystem; // Variable para manejar archivos

        // Constructor - conecta con todos los componentes del sistema
        public Shell() // Funcion especial que se ejecuta cuando se crea el Shell
        {
            kernel = new Kernel.Kernel(); // Crea un nuevo objeto Kernel
            processManager = new ProcessManager.ProcessManager(); // Crea un nuevo gestor de procesos
            memoryManager = new MemoryManager.MemoryManager(); // Crea un nuevo gestor de memoria
            fileSystem = new FileSystem.FileSystem(); // Crea un nuevo sistema de archivos
        }

        // Inicia la interfaz de comandos
        public void IniciarShell() // Funcion publica para iniciar el shell
        {
            Console.WriteLine("==============================="); // Muestra linea decorativa
            Console.WriteLine("    PROTOTIPO SISTEMA OPERATIVO"); // Muestra titulo del sistema
            Console.WriteLine("    Escribe 'ayuda' para ver comandos"); // Instruye al usuario
            Console.WriteLine("==============================="); // Muestra linea decorativa

            // Enciende el sistema automaticamente
            kernel.EncenderSistema(); // Llama la funcion para encender el sistema
            Console.WriteLine(); // Agrega linea en blanco

            // Loop principal - escucha comandos del usuario
            while (kernel.EstaEncendido()) // Repite mientras el sistema este encendido
            {
                Console.Write("PrototipoOS > "); // Muestra el prompt para escribir comandos
                string comando = Console.ReadLine(); // Lee lo que escribe el usuario

                if (!string.IsNullOrEmpty(comando)) // Si el usuario escribio algo
                {
                    ProcesarComando(comando.ToLower()); // Procesa el comando en minusculas
                }
            }
        }

        // Procesa los comandos que escribe el usuario
        private void ProcesarComando(string comando) // Funcion privada que recibe el comando
        {
            string[] partes = comando.Split(' '); // Separa el comando en palabras
            string comandoPrincipal = partes[0]; // Toma la primera palabra como comando

            switch (comandoPrincipal) // Verifica que comando es y ejecuta la accion correspondiente
            {
                case "ayuda": // Si el usuario escribio "ayuda"
                    MostrarAyuda(); // Llama la funcion para mostrar ayuda
                    break; // Sale del switch

                case "info": // Si el usuario escribio "info"
                    kernel.MostrarInfoSistema(); // Muestra informacion del sistema
                    break; // Sale del switch

                case "memoria": // Si el usuario escribio "memoria"
                    memoryManager.MostrarEstadoMemoria(); // Muestra estado de la memoria
                    break; // Sale del switch

                case "programas": // Si el usuario escribio "programas"
                    processManager.MostrarProgramas(); // Muestra lista de programas corriendo
                    break; // Sale del switch

                case "archivos": // Si el usuario escribio "archivos"
                    fileSystem.MostrarTodo(); // Muestra archivos y carpetas
                    break; // Sale del switch

                case "ejecutar": // Si el usuario escribio "ejecutar"
                    if (partes.Length > 1) // Verifica si escribio el nombre del programa
                    {
                        string nombrePrograma = partes[1]; // Toma la segunda palabra como nombre
                        // Reserva memoria para el programa
                        if (memoryManager.ReservarMemoria(64, nombrePrograma)) // Reserva 64MB de memoria
                        {
                            processManager.IniciarPrograma(nombrePrograma); // Inicia el programa
                        }
                    }
                    else // Si no escribio el nombre del programa
                    {
                        Console.WriteLine("Uso: ejecutar [nombre_programa]"); // Muestra como usar el comando
                    }
                    break; // Sale del switch

                case "crear": // Si el usuario escribio "crear"
                    if (partes.Length > 1) // Verifica si escribio el nombre del archivo
                    {
                        string nombreArchivo = partes[1]; // Toma la segunda palabra como nombre
                        fileSystem.CrearArchivo(nombreArchivo); // Crea el archivo
                    }
                    else // Si no escribio el nombre del archivo
                    {
                        Console.WriteLine("Uso: crear [nombre_archivo]"); // Muestra como usar el comando
                    }
                    break; // Sale del switch

                case "carpeta": // Si el usuario escribio "carpeta"
                    if (partes.Length > 1) // Verifica si escribio el nombre de la carpeta
                    {
                        string nombreCarpeta = partes[1]; // Toma la segunda palabra como nombre
                        fileSystem.CrearCarpeta(nombreCarpeta); // Crea la carpeta
                    }
                    else // Si no escribio el nombre de la carpeta
                    {
                        Console.WriteLine("Uso: carpeta [nombre_carpeta]"); // Muestra como usar el comando
                    }
                    break; // Sale del switch

                case "apagar": // Si el usuario escribio "apagar"
                    kernel.ApagarSistema(); // Apaga el sistema
                    break; // Sale del switch

                default: // Si escribio algo que no reconoce
                    Console.WriteLine("Comando no reconocido. Escribe 'ayuda' para ver la lista de comandos."); // Muestra error
                    break; // Sale del switch
            }

            Console.WriteLine(); // Linea en blanco para separar
        }

        // Muestra la lista de comandos disponibles
        private void MostrarAyuda() // Funcion privada para mostrar ayuda
        {
            Console.WriteLine("=== COMANDOS DISPONIBLES ==="); // Titulo de la ayuda
            Console.WriteLine("ayuda           - Muestra esta lista"); // Descripcion del comando ayuda
            Console.WriteLine("info            - Informacion del sistema"); // Descripcion del comando info
            Console.WriteLine("memoria         - Estado de la memoria"); // Descripcion del comando memoria
            Console.WriteLine("programas       - Programas corriendo"); // Descripcion del comando programas
            Console.WriteLine("archivos        - Ver archivos y carpetas"); // Descripcion del comando archivos
            Console.WriteLine("ejecutar [name] - Ejecuta un programa"); // Descripcion del comando ejecutar
            Console.WriteLine("crear [name]    - Crea un archivo"); // Descripcion del comando crear
            Console.WriteLine("carpeta [name]  - Crea una carpeta"); // Descripcion del comando carpeta
            Console.WriteLine("apagar          - Apaga el sistema"); // Descripcion del comando apagar
        }
    }
}
