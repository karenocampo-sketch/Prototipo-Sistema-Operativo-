using System; // Importa funciones basicas de C#

namespace PrototipoOS.MemoryManager // Crea espacio de nombre para MemoryManager
{
    // MemoryManager es como el administrador de un hotel
    // Controla cuanta memoria esta disponible y cuanta se esta usando
    public class MemoryManager // Declara la clase MemoryManager
    {
        private int memoriaTotal = 1024; // Variable que guarda total de memoria (1024 MB)
        private int memoriaUsada = 0; // Variable que guarda cuanta memoria se esta usando

        // Reserva memoria para un programa
        public bool ReservarMemoria(int cantidadMemoria, string nombrePrograma) // Funcion que recibe cuanta memoria necesita
        {
            // Revisa si hay suficiente memoria libre
            if (memoriaUsada + cantidadMemoria <= memoriaTotal) // Verifica si alcanza la memoria
            {
                memoriaUsada += cantidadMemoria; // Suma la memoria usada al total usado
                Console.WriteLine("Memoria reservada para " + nombrePrograma + ": " + cantidadMemoria + " MB"); // Confirma la reserva
                return true; // Devuelve verdadero porque si se pudo reservar
            }
            else // Si no hay suficiente memoria
            {
                Console.WriteLine("No hay suficiente memoria para " + nombrePrograma); // Muestra error
                return false; // Devuelve falso porque no se pudo reservar
            }
        }

        // Libera memoria cuando un programa termina
        public void LiberarMemoria(int cantidadMemoria, string nombrePrograma) // Funcion para devolver memoria
        {
            if (cantidadMemoria <= memoriaUsada) // Verifica que no trate de liberar mas de lo que se uso
            {
                memoriaUsada -= cantidadMemoria; // Resta la memoria del total usado
                Console.WriteLine("Memoria liberada de " + nombrePrograma + ": " + cantidadMemoria + " MB"); // Confirma la liberacion
            }
            else // Si trata de liberar mas memoria de la que se uso
            {
                Console.WriteLine("Error: tratando de liberar mas memoria de la que se uso"); // Muestra error
            }
        }

        // Muestra el estado actual de la memoria
        public void MostrarEstadoMemoria() // Funcion para mostrar informacion de memoria
        {
            int memoriaLibre = memoriaTotal - memoriaUsada; // Calcula cuanta memoria esta libre
            
            Console.WriteLine("--- ESTADO DE LA MEMORIA ---"); // Titulo del reporte
            Console.WriteLine("Memoria total: " + memoriaTotal + " MB"); // Muestra memoria total
            Console.WriteLine("Memoria usada: " + memoriaUsada + " MB"); // Muestra memoria usada
            Console.WriteLine("Memoria libre: " + memoriaLibre + " MB"); // Muestra memoria libre
            
            // Calcula el porcentaje de uso
            double porcentajeUso = (double)memoriaUsada / memoriaTotal * 100; // Calcula el porcentaje
            Console.WriteLine("Porcentaje de uso: " + porcentajeUso.ToString("0.0") + "%"); // Muestra porcentaje
        }

        // Pregunta cuanta memoria libre hay
        public int ObtenerMemoriaLibre() // Funcion que devuelve un numero
        {
            return memoriaTotal - memoriaUsada; // Calcula y devuelve memoria libre
        }
    }
}
