using System; // Importa las funciones basicas de C#

namespace PrototipoOS.Kernel // Crea un espacio de nombre para el Kernel
{
    // El Kernel es como el jefe de una empresa
    // Controla todo lo que pasa en el sistema operativo
    public class Kernel // Declara la clase Kernel que puede usar cualquiera
    {
        private bool sistemaEncendido = false; // Variable que guarda si el sistema esta encendido o apagado

        // Esta funcion enciende todo el sistema
        public void EncenderSistema() // Funcion publica que cualquiera puede llamar
        {
            Console.WriteLine("=== ENCENDIENDO SISTEMA OPERATIVO ==="); // Muestra mensaje en pantalla
            Console.WriteLine("1. Iniciando memoria..."); // Simula que se esta iniciando la memoria
            Console.WriteLine("2. Preparando archivos..."); // Simula que se preparan los archivos
            Console.WriteLine("3. Cargando programas del sistema..."); // Simula carga de programas
            Console.WriteLine("4. Listo para usar!"); // Informa que ya esta listo
            
            sistemaEncendido = true; // Cambia la variable a verdadero porque ya esta encendido
        }

        // Esta funcion apaga el sistema
        public void ApagarSistema() // Funcion publica para apagar
        {
            Console.WriteLine("=== APAGANDO SISTEMA ==="); // Muestra mensaje de apagado
            Console.WriteLine("Cerrando todos los programas..."); // Simula cerrar programas
            Console.WriteLine("Sistema apagado correctamente"); // Confirma que se apago bien
            
            sistemaEncendido = false; // Cambia la variable a falso porque ya esta apagado
        }

        // Pregunta si el sistema esta encendido
        public bool EstaEncendido() // Funcion que devuelve verdadero o falso
        {
            return sistemaEncendido; // Devuelve el valor de la variable
        }

        // Muestra informacion del sistema
        public void MostrarInfoSistema() // Funcion que muestra datos del sistema
        {
            Console.WriteLine("--- INFO DEL SISTEMA ---"); // Titulo de la informacion
            Console.WriteLine("Estado: " + (sistemaEncendido ? "ENCENDIDO" : "APAGADO")); // Muestra si esta encendido o apagado
            Console.WriteLine("Version: Prototipo 1.0"); // Muestra la version del sistema
            Console.WriteLine("Desarrollado en: C#"); // Muestra en que lenguaje esta hecho
        }
    }
}
