using System; // Importa funciones basicas de C#
using System.Collections.Generic; // Importa funciones para listas y arrays

namespace PrototipoOS.ProcessManager // Crea espacio de nombre para ProcessManager
{
    // ProcessManager es como un supervisor de empleados
    // Controla que programas estan corriendo
    public class ProcessManager // Declara la clase ProcessManager
    {
        private List<string> programasCorriendo = new List<string>(); // Lista que guarda nombres de programas corriendo
        private int siguienteID = 1; // Numero para asignar ID a cada programa

        // Inicia un nuevo programa
        public void IniciarPrograma(string nombrePrograma) // Funcion que recibe el nombre del programa
        {
            string programaConID = siguienteID + ". " + nombrePrograma; // Crea texto con ID y nombre
            programasCorriendo.Add(programaConID); // Agrega el programa a la lista
            
            Console.WriteLine("Programa iniciado: " + nombrePrograma); // Muestra que se inicio el programa
            Console.WriteLine("ID del programa: " + siguienteID); // Muestra el ID asignado
            
            siguienteID++; // Aumenta el numero para el siguiente programa
        }

        // Para un programa que esta corriendo
        public void PararPrograma(int idPrograma) // Funcion que recibe el ID del programa a parar
        {
            if (idPrograma > 0 && idPrograma < siguienteID) // Verifica que el ID sea valido
            {
                // Busca el programa en la lista
                for (int i = 0; i < programasCorriendo.Count; i++) // Recorre toda la lista
                {
                    if (programasCorriendo[i].StartsWith(idPrograma + ".")) // Busca el programa con ese ID
                    {
                        string nombre = programasCorriendo[i]; // Guarda el nombre del programa
                        programasCorriendo.RemoveAt(i); // Quita el programa de la lista
                        Console.WriteLine("Programa parado: " + nombre); // Confirma que se paro
                        return; // Sale de la funcion
                    }
                }
                Console.WriteLine("No se encontro programa con ID: " + idPrograma); // Si no lo encuentra
            }
            else
            {
                Console.WriteLine("ID de programa no valido"); // Si el ID no es valido
            }
        }

        // Muestra todos los programas que estan corriendo
        public void MostrarProgramas() // Funcion para mostrar la lista
        {
            Console.WriteLine("--- PROGRAMAS CORRIENDO ---"); // Titulo de la lista
            
            if (programasCorriendo.Count == 0) // Si no hay programas corriendo
            {
                Console.WriteLine("No hay programas corriendo"); // Muestra mensaje
            }
            else // Si hay programas corriendo
            {
                foreach (string programa in programasCorriendo) // Recorre cada programa en la lista
                {
                    Console.WriteLine("- " + programa); // Muestra el nombre del programa
                }
            }
        }

        // Cuenta cuantos programas estan corriendo
        public int ContarProgramas() // Funcion que devuelve un numero
        {
            return programasCorriendo.Count; // Devuelve cuantos elementos tiene la lista
        }
    }
}
