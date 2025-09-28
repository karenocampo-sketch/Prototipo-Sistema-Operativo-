using System; // Importa funciones basicas de C#
using System.Collections.Generic; // Importa funciones para listas y arrays

namespace PrototipoOS.FileSystem // Crea espacio de nombre para FileSystem
{
    // FileSystem es como un archivero gigante
    // Guarda y organiza todos los archivos del sistema
    public class FileSystem // Declara la clase FileSystem
    {
        private List<string> archivos = new List<string>(); // Lista que guarda nombres de archivos
        private List<string> carpetas = new List<string>(); // Lista que guarda nombres de carpetas

        // Constructor - crea las carpetas basicas del sistema
        public FileSystem() // Funcion especial que se ejecuta cuando se crea el objeto
        {
            // Crea carpetas basicas cuando se inicia
            carpetas.Add("Sistema"); // Agrega carpeta Sistema a la lista
            carpetas.Add("Usuarios"); // Agrega carpeta Usuarios a la lista
            carpetas.Add("Programas"); // Agrega carpeta Programas a la lista
        }

        // Crea un nuevo archivo
        public void CrearArchivo(string nombreArchivo) // Funcion que recibe el nombre del archivo
        {
            if (!archivos.Contains(nombreArchivo)) // Verifica si el archivo NO existe
            {
                archivos.Add(nombreArchivo); // Agrega el archivo a la lista
                Console.WriteLine("Archivo creado: " + nombreArchivo); // Confirma que se creo
            }
            else // Si el archivo ya existe
            {
                Console.WriteLine("El archivo ya existe: " + nombreArchivo); // Muestra mensaje de error
            }
        }

        // Borra un archivo
        public void BorrarArchivo(string nombreArchivo) // Funcion que recibe el nombre del archivo a borrar
        {
            if (archivos.Contains(nombreArchivo)) // Verifica si el archivo existe
            {
                archivos.Remove(nombreArchivo); // Quita el archivo de la lista
                Console.WriteLine("Archivo borrado: " + nombreArchivo); // Confirma que se borro
            }
            else // Si el archivo no existe
            {
                Console.WriteLine("No se encontro el archivo: " + nombreArchivo); // Muestra mensaje de error
            }
        }

        // Crea una nueva carpeta
        public void CrearCarpeta(string nombreCarpeta) // Funcion que recibe el nombre de la carpeta
        {
            if (!carpetas.Contains(nombreCarpeta)) // Verifica si la carpeta NO existe
            {
                carpetas.Add(nombreCarpeta); // Agrega la carpeta a la lista
                Console.WriteLine("Carpeta creada: " + nombreCarpeta); // Confirma que se creo
            }
            else // Si la carpeta ya existe
            {
                Console.WriteLine("La carpeta ya existe: " + nombreCarpeta); // Muestra mensaje de error
            }
        }

        // Muestra todos los archivos y carpetas
        public void MostrarTodo() // Funcion para mostrar todo el contenido
        {
            Console.WriteLine("--- ARCHIVOS Y CARPETAS ---"); // Titulo del listado
            
            Console.WriteLine("Carpetas:"); // Subtitulo para carpetas
            if (carpetas.Count == 0) // Si no hay carpetas
            {
                Console.WriteLine("  (No hay carpetas)"); // Muestra mensaje
            }
            else // Si hay carpetas
            {
                foreach (string carpeta in carpetas) // Recorre cada carpeta en la lista
                {
                    Console.WriteLine("  [CARPETA] " + carpeta); // Muestra el nombre de la carpeta
                }
            }

            Console.WriteLine("Archivos:"); // Subtitulo para archivos
            if (archivos.Count == 0) // Si no hay archivos
            {
                Console.WriteLine("  (No hay archivos)"); // Muestra mensaje
            }
            else // Si hay archivos
            {
                foreach (string archivo in archivos) // Recorre cada archivo en la lista
                {
                    Console.WriteLine("  [ARCHIVO] " + archivo); // Muestra el nombre del archivo
                }
            }
        }

        // Busca un archivo por nombre
        public bool BuscarArchivo(string nombreArchivo) // Funcion que devuelve verdadero o falso
        {
            return archivos.Contains(nombreArchivo); // Devuelve si el archivo existe en la lista
        }
    }
}
